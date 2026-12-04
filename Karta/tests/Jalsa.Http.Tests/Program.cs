using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Jalsa.Application.Matches;
using Jalsa.Infrastructure.Sqlite;
using Jalsa.LocalApi;
using Jalsa.Rules.Ronda;
using Microsoft.AspNetCore.Builder;

internal static class Program
{
    private static int passed,failed;private static string folder;
    private sealed class Access:IMatchAccessPolicy
    {public string Denied;public bool CanAccess(string match,string actor)=>match=="demo-match"&&actor!=Denied&&new[]{"A","B","observer"}.Contains(actor);}
    private sealed class FaultStore:IRondaMatchStore
    {
        public SqliteRondaMatchStore Inner;public bool Fail,After;
        public StoredRondaMatch Load(string id)=>Inner.Load(id);
        public bool TryCommit(int generation,StoredRondaMatch next){if(Fail){Fail=false;if(After)Inner.TryCommit(generation,next);throw new IOException("PRIVATE simulated storage detail");}return Inner.TryCommit(generation,next);}
    }
    private sealed class Running:IAsyncDisposable
    {
        public WebApplication App;public HttpClient Client;public SqliteRondaMatchStore Store;public Access Policy;public string Database;
        public async ValueTask DisposeAsync(){Client.Dispose();await App.StopAsync();await App.DisposeAsync();}
    }
    private static LocalTestSessions Sessions()=>new(new Dictionary<string,string>{{"test-a","A"},{"test-b","B"},{"test-b2","B"},{"test-observer","observer"},{"test-outsider","outsider"}});
    private static async Task<Running> Start(string path=null,int limit=120,FaultStore fault=null)
    {
        path??=Path.Combine(folder,Guid.NewGuid().ToString("N")+".db");var store=new SqliteRondaMatchStore(path);store.TryCreate(LocalDemoFixture.Create());
        var policy=new Access();if(fault!=null)fault.Inner=store;
        var app=LocalApiHost.Build(new LocalApiOptions{EnableLocalTestMode=true,Port=0,RequestsPerMinute=limit},(IRondaMatchStore)fault??store,policy,Sessions());
        await app.StartAsync();var url=app.Urls.Single();Check(new Uri(url).Host=="127.0.0.1");
        return new Running{App=app,Client=new HttpClient(new HttpClientHandler{UseProxy=false,AllowAutoRedirect=false}){BaseAddress=new Uri(url),Timeout=TimeSpan.FromSeconds(10)},Store=store,Policy=policy,Database=path};
    }
    private static void Check(bool value){if(!value)throw new Exception("assertion failed");}
    private static void Throws<T>(Action action)where T:Exception{try{action();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
    private static async Task Test(string name,Func<Task> body){try{await body();passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine("FAIL "+name+": "+e.GetType().Name+" "+e.Message);}}
    private static async Task<HttpResponseMessage> Send(Running f,HttpMethod method,string path="/v1/matches/demo-match",string session="test-b",HttpContent content=null,Action<HttpRequestMessage> change=null)
    {using var request=new HttpRequestMessage(method,path){Content=content};if(session!=null)request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",session);change?.Invoke(request);return await f.Client.SendAsync(request);}
    private static async Task<JsonElement> Json(HttpResponseMessage response){using var doc=JsonDocument.Parse(await response.Content.ReadAsStringAsync());return doc.RootElement.Clone();}
    private static string Command(int card,string id="move-1",long revision=0,string match="demo-match",int protocol=1,string rules=null)=>JsonSerializer.Serialize(new{protocolVersion=protocol,matchId=match,commandId=id,rulesetVersion=rules??RondaRules.Version,expectedRevision=revision,cardId=card});
    private static StringContent Body(string json)=>new(json,Encoding.UTF8,"application/json");
    private static Task<HttpResponseMessage> Play(Running f,string json,string session="test-b")=>Send(f,HttpMethod.Post,"/v1/matches/demo-match/commands/play",session,Body(json));
    private static async Task<int> Card(Running f,string session="test-b"){using var r=await Send(f,HttpMethod.Get,session:session);Check(r.StatusCode==HttpStatusCode.OK);return (await Json(r)).GetProperty("ownHand")[0].GetInt32();}
    private static async Task Error(HttpResponseMessage response,int status,string code){using(response){Check((int)response.StatusCode==status);var json=await Json(response);Check(json.EnumerateObject().Count()==1&&json.GetProperty("error").GetString()==code);Check(response.Headers.CacheControl?.NoStore==true);}}
    private sealed class Chunked:HttpContent
    {
        private readonly byte[] data;public Chunked(byte[] value){data=value;Headers.ContentType=new MediaTypeHeaderValue("application/json");}
        protected override bool TryComputeLength(out long length){length=0;return false;}
        protected override async Task SerializeToStreamAsync(Stream stream,TransportContext context){for(int i=0;i<data.Length;i+=256)await stream.WriteAsync(data.AsMemory(i,Math.Min(256,data.Length-i)));}
    }
    private static async Task<int> Main()
    {
        folder=Path.Combine(Environment.GetEnvironmentVariable("DOTNET_CLI_HOME")??throw new Exception("Use tooling/dotnet.ps1"),"http-specs",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);
        await Test("HTTP host requires explicit local-test mode",()=>{var s=new SqliteRondaMatchStore(Path.Combine(folder,"startup.db"));Throws<InvalidOperationException>(()=>LocalApiHost.Build(new LocalApiOptions(),s,new Access(),Sessions()));Throws<ArgumentOutOfRangeException>(()=>LocalApiHost.Build(new LocalApiOptions{EnableLocalTestMode=true,Port=-1},s,new Access(),Sessions()));return Task.CompletedTask;});
        await Test("HTTP explicit loopback overrides inherited public URL configuration",async()=>{var old=Environment.GetEnvironmentVariable("ASPNETCORE_URLS");try{Environment.SetEnvironmentVariable("ASPNETCORE_URLS","http://0.0.0.0:59999");await using var f=await Start();Check(f.App.Urls.Count==1&&f.App.Urls.Single().StartsWith("http://127.0.0.1:"));using var r=await Send(f,HttpMethod.Get,"/v1/health",null);Check((await Json(r)).GetProperty("mode").GetString()=="local-test-only");}finally{Environment.SetEnvironmentVariable("ASPNETCORE_URLS",old);}});
        await Test("HTTP executable refuses implicit mode and serves explicit local demo",async()=>{
            Process Spawn(params string[] arguments){var info=new ProcessStartInfo(Environment.ProcessPath){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};info.ArgumentList.Add(typeof(LocalApiHost).Assembly.Location);foreach(var arg in arguments)info.ArgumentList.Add(arg);return Process.Start(info);}
            using(var refused=Spawn()){await refused.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10));Check(refused.ExitCode==2);}
            using var child=Spawn("--local-test-only","--database",Path.Combine(folder,"cli.db"),"--port","0","--seed-demo");
            try{string ready=await child.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(15));Check(ready.StartsWith("LOCAL TEST ONLY: http://127.0.0.1:"));using var client=new HttpClient(new HttpClientHandler{UseProxy=false}){BaseAddress=new Uri(ready.Substring("LOCAL TEST ONLY: ".Length)),Timeout=TimeSpan.FromSeconds(10)};using var request=new HttpRequestMessage(HttpMethod.Get,"/v1/matches/demo-match");request.Headers.Authorization=new AuthenticationHeaderValue("Bearer","demo-observer");using var reply=await client.SendAsync(request);Check((int)reply.StatusCode==200&&(await Json(reply)).GetProperty("ownHand").GetArrayLength()==0);}
            finally{if(!child.HasExited)child.Kill(true);await child.WaitForExitAsync();}
        });
        await Test("HTTP missing and unknown sessions rejected without private details",async()=>{await using var f=await Start();await Error(await Send(f,HttpMethod.Get,session:null),401,"test_session_required");await Error(await Send(f,HttpMethod.Get,session:"unknown"),401,"test_session_required");Check(f.Store.Load("demo-match").Generation==0);});
        await Test("HTTP player and observer snapshots use an explicit privacy allowlist",async()=>{await using var f=await Start();using var a=await Send(f,HttpMethod.Get,session:"test-a");using var b=await Send(f,HttpMethod.Get);using var o=await Send(f,HttpMethod.Get,session:"test-observer");var av=await Json(a);var bv=await Json(b);var ov=await Json(o);var expected=new[]{"protocolVersion","matchId","rulesetVersion","revision","turnSeat","dealerSeat","dealNumber","deckCount","roundComplete","winnerTeam","table","ownHand","handCounts","capturedCounts","scores","announcements","pendingHitCount","pendingHitSeat","pendingHitCards"};Check(bv.EnumerateObject().Select(p=>p.Name).OrderBy(x=>x).SequenceEqual(expected.OrderBy(x=>x)));Check(av.GetProperty("ownHand").GetArrayLength()==3&&bv.GetProperty("ownHand").GetArrayLength()==3&&ov.GetProperty("ownHand").GetArrayLength()==0);Check(!av.GetProperty("ownHand").EnumerateArray().Select(x=>x.GetInt32()).Intersect(bv.GetProperty("ownHand").EnumerateArray().Select(x=>x.GetInt32())).Any());Check(a.Headers.CacheControl.NoStore&&a.Headers.GetValues("X-Content-Type-Options").Single()=="nosniff");});
        await Test("HTTP unknown and denied matches share a generic response",async()=>{await using var f=await Start();await Error(await Send(f,HttpMethod.Get,"/v1/matches/missing"),404,"not_found");await Error(await Send(f,HttpMethod.Get,session:"test-outsider"),404,"not_found");});
        await Test("HTTP accepted command survives host restart and identical retry",async()=>{string path;string command;await using(var f=await Start()){path=f.Database;command=Command(await Card(f));using var r=await Play(f,command);Check((int)r.StatusCode==200&&(await Json(r)).GetProperty("revision").GetInt64()==1);}await using(var f=await Start(path)){using var retry=await Play(f,command);Check((int)retry.StatusCode==200&&(await Json(retry)).GetProperty("revision").GetInt64()==1&&f.Store.Load("demo-match").Generation==1);}});
        await Test("HTTP same command after later move returns original revision",async()=>{await using var f=await Start();var command=Command(await Card(f));using var first=await Play(f,command);using var second=await Play(f,Command(await Card(f,"test-a"),"later",1),"test-a");Check((int)second.StatusCode==200);using var retry=await Play(f,command);Check((await Json(retry)).GetProperty("revision").GetInt64()==1&&f.Store.Load("demo-match").Generation==2);});
        await Test("HTTP conflicting and stale requests return stable409codes",async()=>{await using var f=await Start();var card=await Card(f);using var first=await Play(f,Command(card));await Error(await Play(f,Command((card+1)%40)),409,"command_conflict");await Error(await Play(f,Command(await Card(f,"test-a"),"stale",0),"test-a"),409,"stale_revision");Check(f.Store.Load("demo-match").Generation==1);});
        await Test("HTTP turn ownership and observer commands remain server governed",async()=>{await using var f=await Start();await Error(await Play(f,Command(await Card(f,"test-a")),"test-a"),409,"wrong_turn");await Error(await Play(f,Command(await Card(f,"test-a"))),409,"card_not_owned");await Error(await Play(f,Command(await Card(f)),"test-observer"),403,"not_seated");Check(f.Store.Load("demo-match").Generation==0);});
        await Test("HTTP client actor header cannot change resolved synthetic identity",async()=>{await using var f=await Start();using var r=await Send(f,HttpMethod.Get,session:"test-observer",change:q=>q.Headers.Add("X-Actor-Id","B"));Check((await Json(r)).GetProperty("ownHand").GetArrayLength()==0);});
        await Test("HTTP authority fields and duplicate JSON properties rejected",async()=>{await using var f=await Start();var valid=Command(await Card(f));foreach(var suffix in new[]{",\"actorId\":\"A\"}",",\"seat\":0}",",\"deck\":[]}",",\"cardId\":0}"})await Error(await Play(f,valid[..^1]+suffix),400,"invalid_command");Check(f.Store.Load("demo-match").Generation==0);});
        await Test("HTTP required fields types bounds and protocol are explicit",async()=>{await using var f=await Start();await Error(await Play(f,"{}"),400,"invalid_command");await Error(await Play(f,Command(-1)),400,"invalid_command");await Error(await Play(f,Command(0,protocol:2)),400,"unsupported_protocol");await Error(await Play(f,Command(0,match:"other")),400,"match_mismatch");await Error(await Play(f,Command(0,rules:"future")),409,"unsupported_ruleset");var good=Command(await Card(f));await Error(await Play(f,good.Replace("\"expectedRevision\":0","\"expectedRevision\":9223372036854775808")),400,"invalid_command");Check(f.Store.Load("demo-match").Generation==0);});
        await Test("HTTP malformed deep and invalid UTF8JSON reject safely",async()=>{await using var f=await Start();await Error(await Play(f,"{"),400,"invalid_json");await Error(await Play(f,"{\"x\":[[[[[0]]]]]}"),400,"invalid_json");var bytes=Encoding.UTF8.GetBytes(Command(await Card(f)));int index=Array.IndexOf(bytes,(byte)'d');bytes[index]=255;var content=new ByteArrayContent(bytes);content.Headers.ContentType=new MediaTypeHeaderValue("application/json");await Error(await Send(f,HttpMethod.Post,"/v1/matches/demo-match/commands/play",content:content),400,"invalid_json");});
        await Test("HTTP content type charset and compression require plain UTF8JSON",async()=>{await using var f=await Start();await Error(await Send(f,HttpMethod.Post,"/v1/matches/demo-match/commands/play",content:new StringContent("{}")),415,"json_utf8_required");var bad=Body("{}");bad.Headers.ContentType.CharSet="iso-8859-1";await Error(await Send(f,HttpMethod.Post,"/v1/matches/demo-match/commands/play",content:bad),415,"json_utf8_required");var compressed=Body("{}");compressed.Headers.ContentEncoding.Add("gzip");await Error(await Send(f,HttpMethod.Post,"/v1/matches/demo-match/commands/play",content:compressed),415,"json_utf8_required");});
        await Test("HTTP content-length and chunked oversized bodies are bounded",async()=>{await using var f=await Start();var data=Encoding.UTF8.GetBytes(new string(' ',5000));var known=new ByteArrayContent(data);known.Headers.ContentType=new MediaTypeHeaderValue("application/json");var r=await Send(f,HttpMethod.Post,"/v1/matches/demo-match/commands/play",content:known);Check((int)r.StatusCode==413);r.Dispose();var chunked=await Send(f,HttpMethod.Post,"/v1/matches/demo-match/commands/play",content:new Chunked(data));Check((int)chunked.StatusCode==413);chunked.Dispose();Check(f.Store.Load("demo-match").Generation==0);});
        await Test("HTTP browser origins and untrusted Host are rejected",async()=>{await using var f=await Start();await Error(await Send(f,HttpMethod.Get,change:q=>q.Headers.Add("Origin","https://untrusted.invalid")),403,"browser_origin_not_allowed");await Error(await Send(f,HttpMethod.Get,change:q=>q.Headers.Host="untrusted.invalid"),400,"invalid_host");});
        await Test("HTTP rate budget is per actor with no queued work",async()=>{await using var f=await Start(limit:2);using var a=await Send(f,HttpMethod.Get);using var b=await Send(f,HttpMethod.Get);var limited=await Send(f,HttpMethod.Get,session:"test-b2");Check(limited.Headers.RetryAfter!=null);await Error(limited,429,"rate_limited");using var other=await Send(f,HttpMethod.Get,session:"test-a");Check((int)other.StatusCode==200);});
        await Test("HTTP concurrent duplicate commands commit one result",async()=>{await using var f=await Start();var body=Command(await Card(f));var responses=await Task.WhenAll(Enumerable.Range(0,8).Select(_=>Play(f,body)));foreach(var r in responses){using(r){Check((int)r.StatusCode==200&&(await Json(r)).GetProperty("revision").GetInt64()==1);}}Check(f.Store.Load("demo-match").Generation==1);});
        await Test("HTTP current revocation blocks reads and accepted-command retries",async()=>{await using var f=await Start();var command=Command(await Card(f));using var result=await Play(f,command);f.Policy.Denied="B";await Error(await Send(f,HttpMethod.Get),404,"not_found");await Error(await Play(f,command),404,"not_found");});
        await Test("HTTP storage exceptions hide details and same-command retry is safe",async()=>{foreach(bool after in new[]{false,true}){var fault=new FaultStore{Fail=true,After=after};await using var f=await Start(fault:fault);var command=Command(await Card(f));var fail=await Play(f,command);Check(fail.Headers.RetryAfter!=null);await Error(fail,503,"storage_unavailable");using var retry=await Play(f,command);Check((int)retry.StatusCode==200&&(await Json(retry)).GetProperty("revision").GetInt64()==1&&f.Store.Load("demo-match").Generation==1);}});
        await Test("HTTP unknown routes and wrong methods return bounded errors",async()=>{await using var f=await Start();await Error(await Send(f,HttpMethod.Get,"/not-a-route"),404,"not_found");await Error(await Send(f,HttpMethod.Delete),405,"method_not_allowed");});
        Console.WriteLine("RESULT "+JsonSerializer.Serialize(new{status=failed==0?"PASS":"FAIL",passed,failed,scope="Actual loopback Kestrel HTTP+SQLite synthetic sessions only; no production auth/TLS/WAN/Android proof"}));return failed==0?0:1;
    }
}
