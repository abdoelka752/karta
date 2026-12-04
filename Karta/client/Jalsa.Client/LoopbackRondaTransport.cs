using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
[assembly:InternalsVisibleTo("Jalsa.Client.Tests")]
namespace Jalsa.Client
{
    // Synthetic local sessions only. Reuse one instance; no automatic retry or credential forwarding.
    public sealed class LoopbackRondaTransport:IRondaTransport,IDisposable
    {
        private readonly HttpClient client;private readonly Uri server;private readonly string selector;
        private static readonly JsonSerializerOptions json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=8};
        public LoopbackRondaTransport(Uri server,string syntheticSelector):this(server,syntheticSelector,new SocketsHttpHandler{UseProxy=false,AllowAutoRedirect=false,ConnectTimeout=TimeSpan.FromSeconds(3),PooledConnectionLifetime=TimeSpan.FromMinutes(5)},TimeSpan.FromSeconds(8)){}
        internal LoopbackRondaTransport(Uri server,string syntheticSelector,HttpMessageHandler handler,TimeSpan timeout)
        {
            if(server==null||!server.IsAbsoluteUri||server.Scheme!="http"||server.Host!="127.0.0.1"||server.AbsolutePath!="/"||server.Query.Length>0||server.Fragment.Length>0||server.UserInfo.Length>0||string.IsNullOrWhiteSpace(syntheticSelector)||syntheticSelector.Length>128||syntheticSelector.Any(char.IsWhiteSpace))throw new ArgumentException("Explicit loopback test endpoint/session required.");
            this.server=server;selector=syntheticSelector;client=new HttpClient(handler,true){Timeout=timeout};
        }
        public Task<TransportReply> ReadAsync(string matchId,CancellationToken cancellation=default)
        {if(!PlayIntent.ValidId(matchId))throw new ArgumentException("Invalid match ID.");return SendAsync(matchId,null,cancellation);}
        public Task<TransportReply> PlayAsync(PlayIntent intent,CancellationToken cancellation=default)
        {ArgumentNullException.ThrowIfNull(intent);return SendAsync(intent.MatchId,intent,cancellation);}
        private async Task<TransportReply> SendAsync(string matchId,PlayIntent intent,CancellationToken cancellation)
        {
            try{
                using var request=new HttpRequestMessage(intent==null?HttpMethod.Get:HttpMethod.Post,new Uri(server,"v1/matches/"+matchId+(intent==null?"":"/commands/play")));
                request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",selector);
                if(intent!=null)request.Content=new StringContent(JsonSerializer.Serialize(intent,json),Encoding.UTF8,"application/json");
                using var response=await client.SendAsync(request,HttpCompletionOption.ResponseHeadersRead,cancellation).ConfigureAwait(false);
                // HttpClient.Timeout ends at headers with ResponseHeadersRead: bound the body separately.
                using var bodyDeadline=CancellationTokenSource.CreateLinkedTokenSource(cancellation);bodyDeadline.CancelAfter(client.Timeout);
                if(response.Content.Headers.ContentLength>16384)return Invalid();
                using var stream=await response.Content.ReadAsStreamAsync(bodyDeadline.Token).ConfigureAwait(false);
                var bytes=new byte[16385];int length=0;
                while(length<bytes.Length){int n=await stream.ReadAsync(bytes.AsMemory(length),bodyDeadline.Token).ConfigureAwait(false);if(n==0)break;length+=n;}
                if(length>16384||!string.Equals(response.Content.Headers.ContentType?.MediaType,"application/json",StringComparison.OrdinalIgnoreCase))return Invalid();
                using var document=JsonDocument.Parse(bytes.AsMemory(0,length),new JsonDocumentOptions{MaxDepth=8});var root=document.RootElement;
                if(response.StatusCode==HttpStatusCode.OK){
                    if(intent==null){
                        var required=typeof(SnapshotWire).GetProperties().Select(p=>JsonNamingPolicy.CamelCase.ConvertName(p.Name)).ToArray();
                        if(!Exact(root,required))return Invalid();
                        var wire=root.Deserialize<SnapshotWire>(json);var snapshot=new RondaSnapshot(wire);
                        return snapshot.MatchId==matchId?new TransportReply(TransportKind.Snapshot,snapshot):Invalid();
                    }
                    if(!Exact(root,new[]{"protocolVersion","status","revision"})||root.GetProperty("protocolVersion").GetInt32()!=1||root.GetProperty("status").GetString()!="applied")return Invalid();
                    long revision=root.GetProperty("revision").GetInt64();
                    return revision==intent.ExpectedRevision+1&&revision<=36?new TransportReply(TransportKind.Applied,revision:revision):Invalid();
                }
                if(!Exact(root,new[]{"error"})||root.GetProperty("error").ValueKind!=JsonValueKind.String)return Invalid();
                string error=root.GetProperty("error").GetString();int status=(int)response.StatusCode;
                if((status==401&&error=="test_session_required")||(status==404&&error=="not_found"))return new TransportReply(TransportKind.AccessLost,error:error);
                if((status==429&&error=="rate_limited")||(status==503&&(error=="storage_unavailable"||error=="retry_same_command"))||(status==500&&error=="internal_error"))
                {
                    var retry=response.Headers.RetryAfter?.Delta;
                    if(!retry.HasValue&&response.Headers.RetryAfter?.Date is DateTimeOffset date)retry=date-DateTimeOffset.UtcNow;
                    if(retry<TimeSpan.Zero)retry=TimeSpan.Zero;if(retry>TimeSpan.FromDays(1))return Invalid();
                    return new TransportReply(TransportKind.Retryable,error:error,retry:retry);
                }
                bool rejected=status switch{
                    400=>new[]{"invalid_command","invalid_json","invalid_request","invalid_match_id","match_mismatch","unsupported_protocol","invalid_host"}.Contains(error),
                    403=>error=="not_seated"||error=="browser_origin_not_allowed",
                    409=>new[]{"command_conflict","stale_revision","unsupported_ruleset","round_closed","wrong_turn","card_not_owned"}.Contains(error),
                    413=>error=="body_too_large"||error=="invalid_request",415=>error=="json_utf8_required",_=>false};
                return rejected?new TransportReply(TransportKind.Rejected,error:error):Invalid();
            }
            catch(OperationCanceledException){return new TransportReply(cancellation.IsCancellationRequested?TransportKind.Canceled:TransportKind.Unavailable,error:cancellation.IsCancellationRequested?"canceled_unknown_outcome":"timeout_unknown_outcome");}
            catch(HttpRequestException){return new TransportReply(TransportKind.Unavailable,error:"connection_unknown_outcome");}
            catch(IOException){return new TransportReply(TransportKind.Unavailable,error:"connection_unknown_outcome");}
            catch(JsonException){return Invalid();}catch(ArgumentException){return Invalid();}catch(InvalidOperationException){return Invalid();}catch(FormatException){return Invalid();}
        }
        private static bool Exact(JsonElement root,IEnumerable<string> required)
        {if(root.ValueKind!=JsonValueKind.Object)return false;var names=new HashSet<string>(StringComparer.Ordinal);foreach(var property in root.EnumerateObject())if(!names.Add(property.Name))return false;return names.SetEquals(required);}
        private static TransportReply Invalid()=>new(TransportKind.InvalidResponse,error:"invalid_response");
        public void Dispose()=>client.Dispose();
    }
}
