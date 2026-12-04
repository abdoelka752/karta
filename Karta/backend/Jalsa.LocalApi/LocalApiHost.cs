using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.RateLimiting;
using System.Threading.Tasks;
using Jalsa.Application.Matches;
using Jalsa.Rules.Ronda;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Data.Sqlite;

namespace Jalsa.LocalApi
{
    public sealed class LocalApiOptions
    {
        public bool EnableLocalTestMode {get;init;}
        public int Port {get;init;}=5088;
        public int RequestsPerMinute {get;init;}=120;
    }
    // Explicit synthetic sessions, not authentication, secure bearer issuance or production middleware.
    public sealed class LocalTestSessions
    {
        private readonly Dictionary<string,string> sessions=new(StringComparer.Ordinal);
        public LocalTestSessions(IReadOnlyDictionary<string,string> values)
        {
            if(values==null||values.Count==0||values.Count>16)throw new ArgumentException("Bounded synthetic sessions required.");
            foreach(var pair in values){if(string.IsNullOrWhiteSpace(pair.Key)||pair.Key.Length>128||pair.Key.Any(char.IsWhiteSpace)||string.IsNullOrWhiteSpace(pair.Value)||pair.Value.Length>128)throw new ArgumentException("Invalid synthetic session.");sessions.Add(pair.Key,pair.Value);}
        }
        internal bool TryResolve(HttpRequest request,out string actor)
        {
            actor=null;var header=request.Headers.Authorization;
            if(header.Count!=1)return false;
            string value=header[0];
            return value!=null&&value.StartsWith("Bearer ",StringComparison.Ordinal)&&value.Length<=135&&sessions.TryGetValue(value.Substring(7),out actor);
        }
    }
    public static class LocalApiHost
    {
        public const int MaxBodyBytes=4096;
        private const string ActorKey="Jalsa.LocalTestActor";
        public static WebApplication Build(LocalApiOptions options,IRondaMatchStore store,IMatchAccessPolicy access,LocalTestSessions sessions)
        {
            ArgumentNullException.ThrowIfNull(options);ArgumentNullException.ThrowIfNull(store);ArgumentNullException.ThrowIfNull(access);ArgumentNullException.ThrowIfNull(sessions);
            if(!options.EnableLocalTestMode)throw new InvalidOperationException("Explicit local-test mode required. Production hosting is not supported.");
            if(options.Port<0||options.Port>65535||options.RequestsPerMinute<1||options.RequestsPerMinute>256)throw new ArgumentOutOfRangeException(nameof(options));
            var builder=WebApplication.CreateSlimBuilder(new WebApplicationOptions{EnvironmentName="LocalTest",ApplicationName=typeof(LocalApiHost).Assembly.FullName,Args=Array.Empty<string>()});
            // Refuse inherited URL/Kestrel configuration, proxies, permissive CORS or public addresses.
            builder.Configuration.Sources.Clear();builder.Configuration.AddInMemoryCollection();builder.Logging.ClearProviders();
            builder.WebHost.PreferHostingUrls(false);
            builder.WebHost.ConfigureKestrel(k=>{
                k.AddServerHeader=false;k.Listen(IPAddress.Loopback,options.Port,l=>l.Protocols=HttpProtocols.Http1);
                // Application stops at4097bytes; a slightly larger transport cap permits a clean413/drain.
                k.Limits.MaxRequestBodySize=MaxBodyBytes*2;k.Limits.MaxRequestLineSize=2048;k.Limits.MaxRequestHeadersTotalSize=8192;k.Limits.MaxRequestHeaderCount=24;
                k.Limits.MaxConcurrentConnections=16;k.Limits.RequestHeadersTimeout=TimeSpan.FromSeconds(10);k.Limits.KeepAliveTimeout=TimeSpan.FromSeconds(20);
            });
            builder.Services.AddRateLimiter(o=>{
                o.GlobalLimiter=PartitionedRateLimiter.Create<HttpContext,string>(ctx=>RateLimitPartition.GetFixedWindowLimiter(
                    (string)(ctx.Items[ActorKey]??"health"),_=>new FixedWindowRateLimiterOptions{PermitLimit=options.RequestsPerMinute,Window=TimeSpan.FromMinutes(1),QueueLimit=0,AutoReplenishment=true}));
                o.OnRejected=async (context,token)=>{context.HttpContext.Response.Headers.RetryAfter="60";await Error(context.HttpContext,429,"rate_limited");};
            });
            var app=builder.Build();
            app.Use(async (context,next)=>{
                context.Response.Headers.CacheControl="no-store";context.Response.Headers.XContentTypeOptions="nosniff";
                try {
                    if(context.Connection.RemoteIpAddress==null||!IPAddress.IsLoopback(context.Connection.RemoteIpAddress)||context.Request.Host.Host!="127.0.0.1") {await Error(context,400,"invalid_host");return;}
                    if(context.Request.Headers.ContainsKey("Origin")){await Error(context,403,"browser_origin_not_allowed");return;}
                    if(context.Request.Path!="/v1/health"){
                        if(!sessions.TryResolve(context.Request,out var actor)){await Error(context,401,"test_session_required");return;}
                        context.Items[ActorKey]=actor;
                    }
                    await next(context);
                    if(!context.Response.HasStarted&&context.Response.StatusCode>=400)await Error(context,context.Response.StatusCode,context.Response.StatusCode==405?"method_not_allowed":"not_found");
                }
                catch(OperationCanceledException)when(context.RequestAborted.IsCancellationRequested){}
                catch(Microsoft.AspNetCore.Http.BadHttpRequestException e){if(!context.Response.HasStarted)await Error(context,e.StatusCode==413?413:400,"invalid_request");}
                catch(SqliteException){if(!context.Response.HasStarted){context.Response.Headers.RetryAfter="1";await Error(context,503,"storage_unavailable");}}
                catch(IOException){if(!context.Response.HasStarted){context.Response.Headers.RetryAfter="1";await Error(context,503,"storage_unavailable");}}
                catch(Exception){if(!context.Response.HasStarted)await Error(context,500,"internal_error");}
            });
            app.UseRateLimiter();
            app.MapGet("/v1/health",()=>Results.Json(new{mode="local-test-only",protocolVersion=1}));
            app.MapGet("/v1/matches/{matchId}",async (HttpContext context,string matchId)=>{
                if(!ValidId(matchId)){await Error(context,400,"invalid_match_id");return;}
                var match=new RecoverableRondaMatch(matchId,store,access);
                if(!match.TryRead((string)context.Items[ActorKey],out var v)){await Error(context,404,"not_found");return;}
                await context.Response.WriteAsJsonAsync(new{protocolVersion=1,matchId,rulesetVersion=v.RulesetVersion,revision=v.Revision,
                    turnSeat=v.TurnSeat,dealerSeat=v.DealerSeat,dealNumber=v.DealNumber,deckCount=v.DeckCount,roundComplete=v.RoundComplete,winnerTeam=v.WinnerTeam,
                    table=v.Table.Select(c=>c.Id).ToArray(),ownHand=v.OwnHand.Select(c=>c.Id).ToArray(),handCounts=v.HandCounts,capturedCounts=v.CapturedCounts,scores=v.Scores,
                    announcements=v.Announcements.Select(a=>a.ToString()).ToArray(),pendingHitCount=v.PendingHitCount,pendingHitSeat=v.PendingHitSeat,pendingHitCards=v.PendingHitCards.Select(c=>c.Id).ToArray()});
            });
            app.MapPost("/v1/matches/{matchId}/commands/play",async (HttpContext context,string matchId)=>{
                if(!ValidId(matchId)){await Error(context,400,"invalid_match_id");return;}
                if(context.Request.Headers.ContainsKey("Content-Encoding")||!MediaTypeHeaderValue.TryParse(context.Request.ContentType,out var contentType)||!string.Equals(contentType.MediaType,"application/json",StringComparison.OrdinalIgnoreCase)||
                    (contentType.CharSet!=null&&!string.Equals(contentType.CharSet.Trim('"'),"utf-8",StringComparison.OrdinalIgnoreCase))){await Error(context,415,"json_utf8_required");return;}
                if(context.Request.ContentLength>MaxBodyBytes){await Error(context,413,"body_too_large");return;}
                var buffer=new byte[MaxBodyBytes+1];int length=0;
                while(length<buffer.Length){int read=await context.Request.Body.ReadAsync(buffer.AsMemory(length),context.RequestAborted);if(read==0)break;length+=read;}
                if(length>MaxBodyBytes){await Error(context,413,"body_too_large");return;}
                PlayCardRequest request;
                try{request=Parse(buffer.AsMemory(0,length));}catch(JsonException){await Error(context,400,"invalid_json");return;}catch(InvalidOperationException){await Error(context,400,"invalid_json");return;}
                if(request==null){await Error(context,400,"invalid_command");return;}
                var result=new RecoverableRondaMatch(matchId,store,access).Play((string)context.Items[ActorKey],request);
                if(result.Status==StoredCommandStatus.Unavailable){await Error(context,404,"not_found");return;}
                if(result.Status==StoredCommandStatus.RetryLater){context.Response.Headers.RetryAfter="1";await Error(context,503,"retry_same_command");return;}
                if(result.Status==StoredCommandStatus.Committed){await context.Response.WriteAsJsonAsync(new{protocolVersion=1,status="applied",revision=result.Command.Revision});return;}
                var outcome=result.Command;
                if(outcome.Status==CommandStatus.NotSeated){await Error(context,403,"not_seated");return;}
                if(outcome.Status==CommandStatus.Forbidden){await Error(context,404,"not_found");return;}
                if(outcome.Status==CommandStatus.RulesRejected){await Error(context,outcome.RuleRejection==PlayRejection.InvalidCommand?400:409,RuleCode(outcome.RuleRejection));return;}
                await Error(context,400,outcome.Status switch{CommandStatus.WrongMatch=>"match_mismatch",CommandStatus.WrongProtocol=>"unsupported_protocol",_=>"invalid_command"});
            });
            return app;
        }
        private static string RuleCode(PlayRejection? rejection)=>rejection switch{
            PlayRejection.RequestConflict=>"command_conflict",PlayRejection.StaleRevision=>"stale_revision",PlayRejection.WrongRuleset=>"unsupported_ruleset",
            PlayRejection.RoundClosed=>"round_closed",PlayRejection.WrongTurn=>"wrong_turn",PlayRejection.CardNotOwned=>"card_not_owned",_=>"invalid_command"};
        private static bool ValidId(string id)=>id.Length>0&&id.Length<=64&&id.All(c=>char.IsAsciiLetterOrDigit(c)||c=='-'||c=='_');
        private static PlayCardRequest Parse(ReadOnlyMemory<byte> bytes)
        {
            using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=4});var root=document.RootElement;
            if(root.ValueKind!=JsonValueKind.Object)return null;
            var names=new HashSet<string>(StringComparer.Ordinal);var allowed=new[]{"protocolVersion","matchId","commandId","rulesetVersion","expectedRevision","cardId"};
            foreach(var property in root.EnumerateObject())if(!names.Add(property.Name)||!allowed.Contains(property.Name))return null;
            if(names.Count!=6)return null;
            var p=root.GetProperty("protocolVersion");var m=root.GetProperty("matchId");var c=root.GetProperty("commandId");var r=root.GetProperty("rulesetVersion");var e=root.GetProperty("expectedRevision");var card=root.GetProperty("cardId");
            if(p.ValueKind!=JsonValueKind.Number||!p.TryGetInt32(out var protocol)||e.ValueKind!=JsonValueKind.Number||!e.TryGetInt64(out var revision)||card.ValueKind!=JsonValueKind.Number||!card.TryGetInt32(out var id)||m.ValueKind!=JsonValueKind.String||c.ValueKind!=JsonValueKind.String||r.ValueKind!=JsonValueKind.String)return null;
            return new PlayCardRequest(protocol,m.GetString(),c.GetString(),r.GetString(),revision,id);
        }
        private static Task Error(HttpContext context,int status,string error){context.Response.StatusCode=status;return context.Response.WriteAsJsonAsync(new{error});}
    }
}
