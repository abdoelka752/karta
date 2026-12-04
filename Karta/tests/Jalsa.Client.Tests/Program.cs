using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Jalsa.Client;
using Jalsa.Infrastructure.Sqlite;
using Jalsa.LocalApi;
using Jalsa.Application.Matches;
using Jalsa.Rules.Ronda;
using Microsoft.AspNetCore.Builder;

internal static class Program
{
    private static int passed,failed;private static string directory;
    private sealed class Access:IMatchAccessPolicy
    {public string Denied;public bool CanAccess(string match,string actor)=>match=="demo-match"&&actor!=Denied&&new[]{"A","B","observer"}.Contains(actor);}
    private sealed class Server:IAsyncDisposable
    {public WebApplication App;public SqliteRondaMatchStore Store;public Access Policy;public Uri Address;public string Path;public async ValueTask DisposeAsync(){await App.StopAsync();await App.DisposeAsync();}}
    private static async Task<Server> Start(string path=null,int rate=120,int port=0)
    {
        path??=System.IO.Path.Combine(directory,Guid.NewGuid().ToString("N")+".db");var store=new SqliteRondaMatchStore(path);store.TryCreate(LocalDemoFixture.Create());var policy=new Access();
        var app=LocalApiHost.Build(new LocalApiOptions{EnableLocalTestMode=true,Port=port,RequestsPerMinute=rate},store,policy,LocalDemoFixture.Sessions());await app.StartAsync();
        return new Server{App=app,Store=store,Policy=policy,Address=new Uri(app.Urls.Single()),Path=path};
    }
    private sealed class FaultHandler:DelegatingHandler
    {
        public readonly List<string> Bodies=new();public bool Drop,Malformed,SlowBody;public Action AfterPlay;
        public TaskCompletionSource Entered,Release;
        public FaultHandler(){InnerHandler=new SocketsHttpHandler{UseProxy=false,AllowAutoRedirect=false};}
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellation)
        {
            bool play=request.Method==HttpMethod.Post;if(play)Bodies.Add(await request.Content.ReadAsStringAsync(cancellation));
            var response=await base.SendAsync(request,cancellation);
            if(!play)return response;
            await response.Content.ReadAsByteArrayAsync(cancellation);
            if(Entered!=null){Entered.TrySetResult();await Release.Task.WaitAsync(cancellation);}
            AfterPlay?.Invoke();cancellation.ThrowIfCancellationRequested();
            if(Drop){Drop=false;response.Dispose();throw new HttpRequestException("synthetic lost response");}
            if(Malformed){Malformed=false;response.Dispose();return Json("{\"protocolVersion\":1,\"status\":\"applied\",\"revision\":999}");}
            if(SlowBody){SlowBody=false;response.Dispose();var result=new HttpResponseMessage(HttpStatusCode.OK){Content=new StreamContent(new SlowStream())};result.Content.Headers.ContentType=new("application/json");return result;}
            return response;
        }
    }
    private sealed class SlowStream:Stream
    {
        public override bool CanRead=>true;public override bool CanSeek=>false;public override bool CanWrite=>false;public override long Length=>throw new NotSupportedException();public override long Position{get=>0;set=>throw new NotSupportedException();}
        public override async ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken token=default){await Task.Delay(Timeout.Infinite,token);return 0;}
        public override int Read(byte[] buffer,int offset,int count)=>throw new NotSupportedException();public override void Flush(){}public override long Seek(long offset,SeekOrigin origin)=>throw new NotSupportedException();public override void SetLength(long value)=>throw new NotSupportedException();public override void Write(byte[] buffer,int offset,int count)=>throw new NotSupportedException();
    }
    private sealed class ReplyHandler:HttpMessageHandler
    {
        public Func<HttpRequestMessage,HttpResponseMessage> Reply;public int Calls;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellation){Calls++;return Task.FromResult(Reply(request));}
    }
    private sealed class Clock:IClientClock
    {
        private long ticks;public TimeSpan WallOffset;public long GetTimestamp()=>ticks;public DateTimeOffset GetUtcNow()=>new DateTimeOffset(2030,1,1,0,0,0,TimeSpan.Zero)+TimeSpan.FromTicks(ticks)+WallOffset;
        public TimeSpan GetElapsedTime(long startTimestamp)=>TimeSpan.FromTicks(ticks-startTimestamp);
        public void Advance(TimeSpan time){ticks+=time.Ticks;}
    }
    private sealed class ScriptTransport:IRondaTransport
    {
        public RondaSnapshot Snapshot;public int Sends;public PlayIntent Last;public TaskCompletionSource<TransportReply> ReadGate;public Func<PlayIntent,TransportReply> Play;
        public Task<TransportReply> ReadAsync(string match,CancellationToken token=default)=>ReadGate?.Task??Task.FromResult(new TransportReply(TransportKind.Snapshot,Snapshot));
        public Task<TransportReply> PlayAsync(PlayIntent intent,CancellationToken token=default){Sends++;Last=intent;return Task.FromResult(Play(intent));}
    }
    private static HttpResponseMessage Json(string text)=>new(HttpStatusCode.OK){Content=new StringContent(text,Encoding.UTF8,"application/json")};
    private static RondaClientSession Session(IRondaTransport transport,IClientClock clock=null)=>new("local-B","demo-match",RondaRules.Version,transport,clock);
    private static void Check(bool value){if(!value)throw new Exception("assertion failed");}
    private static void Throws<T>(Action body)where T:Exception{try{body();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
    private static async Task Test(string name,Func<Task> body){try{await body();passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine("FAIL "+name+": "+e.GetType().Name+" "+e.Message);}}
    private static int Card(RondaClientSession c)=>c.State.Snapshot.OwnHand[0];
    private static async Task<int> Main()
    {
        directory=System.IO.Path.Combine(Environment.GetEnvironmentVariable("DOTNET_CLI_HOME")??throw new Exception("Use tooling/dotnet.ps1"),"client-specs",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(directory);
        await Test("portable core targets netstandard2.1 without Unity server or serializer references",()=>{
            var core=typeof(RondaClientSession).Assembly;
            Check(core.GetName().Name=="Jalsa.Client.Core");
            var target=core.GetCustomAttributes(typeof(System.Runtime.Versioning.TargetFrameworkAttribute),false).Cast<System.Runtime.Versioning.TargetFrameworkAttribute>().Single();
            Check(target.FrameworkName==".NETStandard,Version=v2.1"&&core.GetReferencedAssemblies().All(a=>a.Name=="netstandard"));
            Throws<ArgumentException>(()=>new PlayIntent("?","id","v1",0,0));
            Throws<ArgumentException>(()=>new PlayIntent("room","??","v1",0,0));
            var clock=MonotonicClientClock.Instance;var stamp=clock.GetTimestamp();
            Check(clock.GetElapsedTime(stamp)>=TimeSpan.Zero&&clock.GetUtcNow().Offset==TimeSpan.Zero);
            return Task.CompletedTask;
        });
        await Test("portable cooldown ignores forward and backward wall clock jumps",async()=>{
            await using var server=await Start();using var http=new LoopbackRondaTransport(server.Address,"demo-b");
            var source=(await http.ReadAsync("demo-match")).Snapshot;
            var clock=new Clock();var transport=new ScriptTransport{Snapshot=source,Play=_=>new TransportReply(TransportKind.Retryable,error:"rate_limited",retry:TimeSpan.FromSeconds(10))};
            var session=Session(transport,clock);await session.RefreshAsync();await session.PlayAsync(Card(session));var pending=session.State.Pending;
            clock.WallOffset=TimeSpan.FromDays(300);Check((await session.RetryPendingAsync()).Result==ClientResult.RetryDeferred&&transport.Sends==1);
            clock.WallOffset=-TimeSpan.FromDays(300);clock.Advance(TimeSpan.FromSeconds(10));
            await session.RetryPendingAsync();Check(transport.Sends==2&&ReferenceEquals(pending,session.State.Pending)&&ReferenceEquals(pending,transport.Last));
        });
        await Test("client is transport-only and rejects public endpoint/invalid intents",()=>{Throws<ArgumentException>(()=>new LoopbackRondaTransport(new Uri("http://example.invalid/"),"demo-b"));Throws<ArgumentException>(()=>new PlayIntent("x","bad id",RondaRules.Version,0,0));Throws<ArgumentException>(()=>new PlayIntent("x","id",RondaRules.Version,0,40));return Task.CompletedTask;});
        await Test("client reads immutable typed own-hand snapshot over real HTTP",async()=>{await using var s=await Start();using var t=new LoopbackRondaTransport(s.Address,"demo-b");var c=Session(t);Check((await c.RefreshAsync()).Result==ClientResult.Refreshed&&c.State.Phase==ClientPhase.Ready&&c.State.Snapshot.OwnHand.Count==3);Throws<NotSupportedException>(()=>((IList<int>)c.State.Snapshot.OwnHand)[0]=39);});
        await Test("client requires current snapshot and own card before creating intent",async()=>{await using var s=await Start();using var t=new LoopbackRondaTransport(s.Address,"demo-b");var c=Session(t);Check((await c.PlayAsync(0)).Result==ClientResult.SnapshotRequired);await c.RefreshAsync();Check((await c.PlayAsync(39)).Result==ClientResult.InvalidCard&&c.State.Pending==null&&s.Store.Load("demo-match").Generation==0);});
        await Test("client accepted command clears intent and requires fresh server view",async()=>{await using var s=await Start();using var t=new LoopbackRondaTransport(s.Address,"demo-b");var c=Session(t);await c.RefreshAsync();var r=await c.PlayAsync(Card(c));Check(r.Result==ClientResult.Applied&&r.Revision==1&&c.State.Pending==null&&c.State.Snapshot==null&&c.State.Phase==ClientPhase.NeedsSnapshot);Check((await c.PlayAsync(0)).Result==ClientResult.SnapshotRequired);await c.RefreshAsync();Check(c.State.Snapshot.Revision==1&&c.State.Snapshot.OwnHand.Count==2);});
        await Test("client lost committed response retains exact payload with no automatic retry",async()=>{await using var s=await Start();var handler=new FaultHandler{Drop=true};using var t=new LoopbackRondaTransport(s.Address,"demo-b",handler,TimeSpan.FromSeconds(8));var c=Session(t);await c.RefreshAsync();Check((await c.PlayAsync(Card(c))).Result==ClientResult.RetryPending);var intent=c.State.Pending;Check(intent!=null&&handler.Bodies.Count==1&&s.Store.Load("demo-match").Generation==1);Check((await c.PlayAsync(39)).Result==ClientResult.PendingExists&&ReferenceEquals(intent,c.State.Pending));var r=await c.RetryPendingAsync();Check(r.Result==ClientResult.Applied&&r.Revision==1&&handler.Bodies.Count==2&&handler.Bodies[0]==handler.Bodies[1]&&s.Store.Load("demo-match").Generation==1);});
        await Test("client reconnect snapshot never infers which command committed",async()=>{await using var s=await Start();var h=new FaultHandler{Drop=true};using var t=new LoopbackRondaTransport(s.Address,"demo-b",h,TimeSpan.FromSeconds(8));var c=Session(t);await c.RefreshAsync();await c.PlayAsync(Card(c));var intent=c.State.Pending;using var opponent=new LoopbackRondaTransport(s.Address,"demo-a");var a=(await opponent.ReadAsync("demo-match")).Snapshot;Check((await opponent.PlayAsync(new PlayIntent("demo-match","opponent-later",RondaRules.Version,1,a.OwnHand[0]))).Kind==TransportKind.Applied);await c.RefreshAsync();Check(c.State.Snapshot.Revision==2&&ReferenceEquals(c.State.Pending,intent)&&c.State.Phase==ClientPhase.Pending);Check((await c.RetryPendingAsync()).Revision==1&&h.Bodies[0]==h.Bodies[1]);await c.RefreshAsync();Check(c.State.Snapshot.Revision==2);});
        await Test("client pending request survives server host restart without changing ID",async()=>{var first=await Start();string path=first.Path;var h=new FaultHandler{Drop=true};using var t=new LoopbackRondaTransport(first.Address,"demo-b",h,TimeSpan.FromSeconds(8));var c=Session(t);await c.RefreshAsync();await c.PlayAsync(Card(c));var pending=c.State.Pending;await first.DisposeAsync();await using var second=await Start(path,port:first.Address.Port);var result=await c.RetryPendingAsync();Check(result.Result==ClientResult.Applied&&result.Revision==1&&second.Store.Load("demo-match").Generation==1&&h.Bodies[0]==h.Bodies[1]&&c.State.Pending==null);c.Close();});
        await Test("client cancellation before send creates no pending command",async()=>{await using var s=await Start();using var t=new LoopbackRondaTransport(s.Address,"demo-b");var c=Session(t);await c.RefreshAsync();using var canceled=new CancellationTokenSource();canceled.Cancel();Check((await c.PlayAsync(Card(c),canceled.Token)).Result==ClientResult.Canceled&&c.State.Pending==null&&s.Store.Load("demo-match").Generation==0);});
        await Test("client cancellation after commit remains unknown until identical retry",async()=>{await using var s=await Start();using var cancel=new CancellationTokenSource();var h=new FaultHandler{AfterPlay=()=>cancel.Cancel()};using var t=new LoopbackRondaTransport(s.Address,"demo-b",h,TimeSpan.FromSeconds(8));var c=Session(t);await c.RefreshAsync();Check((await c.PlayAsync(Card(c),cancel.Token)).Result==ClientResult.Canceled&&c.State.Pending!=null&&s.Store.Load("demo-match").Generation==1);h.AfterPlay=null;Check((await c.RetryPendingAsync()).Result==ClientResult.Applied&&h.Bodies[0]==h.Bodies[1]);});
        await Test("client double input is not queued or assigned another ID",async()=>{await using var s=await Start();var h=new FaultHandler{Entered=new(TaskCreationOptions.RunContinuationsAsynchronously),Release=new(TaskCreationOptions.RunContinuationsAsynchronously)};using var t=new LoopbackRondaTransport(s.Address,"demo-b",h,TimeSpan.FromSeconds(8));var c=Session(t);await c.RefreshAsync();int card=Card(c);var first=c.PlayAsync(card);await h.Entered.Task.WaitAsync(TimeSpan.FromSeconds(5));var pending=c.State.Pending;Check((await c.PlayAsync(card)).Result==ClientResult.Busy&&(await c.RefreshAsync()).Result==ClientResult.Busy&&ReferenceEquals(pending,c.State.Pending));h.Release.SetResult();Check((await first).Result==ClientResult.Applied&&h.Bodies.Count==1);});
        await Test("client close during POST discards late completion without undoing server move",async()=>{await using var s=await Start();var h=new FaultHandler();using var t=new LoopbackRondaTransport(s.Address,"demo-b",h,TimeSpan.FromSeconds(8));var c=Session(t);h.AfterPlay=c.Close;await c.RefreshAsync();Check((await c.PlayAsync(Card(c))).Result==ClientResult.Closed&&c.State.Phase==ClientPhase.Closed&&c.State.Snapshot==null&&c.State.Pending==null&&s.Store.Load("demo-match").Generation==1);Check((await c.RefreshAsync()).Result==ClientResult.Closed);});
        await Test("client close suppresses late private snapshot on account/room switch",async()=>{await using var s=await Start();using var t=new LoopbackRondaTransport(s.Address,"demo-b");var snapshot=(await t.ReadAsync("demo-match")).Snapshot;var fake=new ScriptTransport{ReadGate=new(TaskCreationOptions.RunContinuationsAsynchronously)};var c=Session(fake);var request=c.RefreshAsync();c.Close();fake.ReadGate.SetResult(new TransportReply(TransportKind.Snapshot,snapshot));Check((await request).Result==ClientResult.Closed&&c.State.Snapshot==null);using var o=new LoopbackRondaTransport(s.Address,"demo-observer");var next=new RondaClientSession("observer","demo-match",RondaRules.Version,o);await next.RefreshAsync();Check(next.State.Snapshot.OwnHand.Count==0&&next.State.Pending==null);});
        await Test("client malformed success after real commit keeps pending instead of acknowledging",async()=>{await using var s=await Start();var h=new FaultHandler{Malformed=true};using var t=new LoopbackRondaTransport(s.Address,"demo-b",h,TimeSpan.FromSeconds(8));var c=Session(t);await c.RefreshAsync();Check((await c.PlayAsync(Card(c))).Result==ClientResult.InvalidResponse&&c.State.Pending!=null&&s.Store.Load("demo-match").Generation==1);Check((await c.RetryPendingAsync()).Result==ClientResult.Applied&&h.Bodies[0]==h.Bodies[1]);});
        await Test("client body timeout includes post-header response consumption",async()=>{await using var s=await Start();var h=new FaultHandler{SlowBody=true};using var t=new LoopbackRondaTransport(s.Address,"demo-b",h,TimeSpan.FromSeconds(1));var c=Session(t);await c.RefreshAsync();Check((await c.PlayAsync(Card(c))).Result==ClientResult.RetryPending&&c.State.Pending!=null&&s.Store.Load("demo-match").Generation==1);Check((await c.RetryPendingAsync()).Result==ClientResult.Applied);});
        await Test("client actual429keeps pending and honors RetryAfter without another request",async()=>{await using var s=await Start(rate:1);var h=new FaultHandler();using var t=new LoopbackRondaTransport(s.Address,"demo-b",h,TimeSpan.FromSeconds(8));var c=Session(t);await c.RefreshAsync();Check((await c.PlayAsync(Card(c))).Result==ClientResult.RetryPending&&c.State.RetryNotBefore.HasValue&&h.Bodies.Count==1&&s.Store.Load("demo-match").Generation==0);Check((await c.RetryPendingAsync()).Result==ClientResult.RetryDeferred&&h.Bodies.Count==1);});
        await Test("client monotonic cooldown expires with exact pending intent",async()=>{await using var s=await Start();using var t=new LoopbackRondaTransport(s.Address,"demo-b");var snap=(await t.ReadAsync("demo-match")).Snapshot;var clock=new Clock();var fake=new ScriptTransport{Snapshot=snap};fake.Play=q=>fake.Sends==1?new TransportReply(TransportKind.Retryable,retry:TimeSpan.FromSeconds(60)):new TransportReply(TransportKind.Applied,revision:q.ExpectedRevision+1);var c=Session(fake,clock);await c.RefreshAsync();await c.PlayAsync(Card(c));var pending=c.State.Pending;Check((await c.RetryPendingAsync()).Result==ClientResult.RetryDeferred&&fake.Sends==1);clock.Advance(TimeSpan.FromSeconds(61));Check((await c.RetryPendingAsync()).Result==ClientResult.Applied&&ReferenceEquals(pending,fake.Last)&&fake.Sends==2);});
        await Test("client definitive rule rejection clears intent and requires refresh",async()=>{await using var s=await Start();using var t=new LoopbackRondaTransport(s.Address,"demo-a");var c=new RondaClientSession("local-A","demo-match",RondaRules.Version,t);await c.RefreshAsync();var r=await c.PlayAsync(Card(c));Check(r.Result==ClientResult.Rejected&&r.ErrorCode=="wrong_turn"&&c.State.Pending==null&&c.State.Snapshot==null&&s.Store.Load("demo-match").Generation==0);Check((await c.RetryPendingAsync()).Result==ClientResult.NoPending);});
        await Test("client access loss clears private state and disables later operations",async()=>{await using var s=await Start();using var t=new LoopbackRondaTransport(s.Address,"demo-b");var c=Session(t);await c.RefreshAsync();s.Policy.Denied="B";Check((await c.PlayAsync(Card(c))).Result==ClientResult.AccessLost&&c.State.Phase==ClientPhase.AccessLost&&c.State.Snapshot==null&&c.State.Pending==null);Check((await c.RefreshAsync()).Result==ClientResult.AccessLost);});
        await Test("client unknown session never obtains a snapshot",async()=>{await using var s=await Start();using var t=new LoopbackRondaTransport(s.Address,"unknown");var c=Session(t);Check((await c.RefreshAsync()).Result==ClientResult.AccessLost&&c.State.Snapshot==null);});
        await Test("client rejects wrong scope/protocol/schema/duplicate/oversized snapshots",async()=>{await using var s=await Start();using var raw=new HttpClient();raw.DefaultRequestHeaders.Add("Authorization","Bearer demo-b");var text=await raw.GetStringAsync(new Uri(s.Address,"v1/matches/demo-match"));foreach(var invalid in new[]{text.Replace("demo-match","wrong-match"),text.Replace("\"protocolVersion\":1","\"protocolVersion\":2"),text[..^1]+",\"actors\":[]}",text[..^1]+",\"revision\":0}",new string(' ',17000)}){var h=new ReplyHandler{Reply=_=>Json(invalid)};using var t=new LoopbackRondaTransport(s.Address,"demo-b",h,TimeSpan.FromSeconds(2));Check((await t.ReadAsync("demo-match")).Kind==TransportKind.InvalidResponse);}});
        await Test("client snapshot revision never moves backwards and unknown rules stay disabled",async()=>{await using var s=await Start();using var t=new LoopbackRondaTransport(s.Address,"demo-b");var initial=(await t.ReadAsync("demo-match")).Snapshot;var fake=new ScriptTransport{Snapshot=initial,Play=q=>new TransportReply(TransportKind.Applied,revision:1)};var c=Session(fake);await c.RefreshAsync();await c.PlayAsync(Card(c));Check((await c.RefreshAsync()).Result==ClientResult.InvalidResponse&&c.State.Snapshot==null);var unsupported=new RondaClientSession("scope","demo-match","unsupported",fake);Check((await unsupported.RefreshAsync()).Result==ClientResult.InvalidResponse&&unsupported.State.Snapshot==null);});
        await Test("client rejects redirects without following or forwarding synthetic selector",async()=>{var h=new ReplyHandler{Reply=_=>{var r=new HttpResponseMessage(HttpStatusCode.Redirect){Content=new StringContent("")};r.Headers.Location=new Uri("http://example.invalid/");return r;}};using var t=new LoopbackRondaTransport(new Uri("http://127.0.0.1:1/"),"demo-b",h,TimeSpan.FromSeconds(2));Check((await t.ReadAsync("demo-match")).Kind==TransportKind.InvalidResponse&&h.Calls==1);});
        await Test("client typed snapshots support a complete two-actor round",async()=>{await using var s=await Start();using var a=new LoopbackRondaTransport(s.Address,"demo-a");using var b=new LoopbackRondaTransport(s.Address,"demo-b");using var o=new LoopbackRondaTransport(s.Address,"demo-observer");var clients=new[]{new RondaClientSession("A","demo-match",RondaRules.Version,a),Session(b)};int moves=0;while(true){var publicView=await o.ReadAsync("demo-match");Check(publicView.Kind==TransportKind.Snapshot&&publicView.Snapshot.OwnHand.Count==0);if(publicView.Snapshot.RoundComplete||publicView.Snapshot.WinnerTeam>=0)break;var c=clients[publicView.Snapshot.TurnSeat];Check((await c.RefreshAsync()).Result==ClientResult.Refreshed);Check((await c.PlayAsync(Card(c))).Result==ClientResult.Applied&&++moves<=36);}Check(moves==36&&s.Store.Load("demo-match").Generation==36);});
        Console.WriteLine("RESULT "+JsonSerializer.Serialize(new{status=failed==0?"PASS":"FAIL",passed,failed,scope="Portable netstandard2.1 core with .NET10transport over actual loopback Kestrel/SQLite plus explicit injected response/clock faults; not Unity/AOT/auth/WAN/client-process persistence proof"}));return failed==0?0:1;
    }
}
