using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;
namespace Jalsa.Client.Unity.Editor
{
    // Explicit engineering probe, never runs at startup. Synthetic fixtures only; no UI/scene edits.
    public static class LocalTransportProbe
    {
        [Serializable] private sealed class Config {public string api=null;public string fixture=null;public string output=null;}
        [Serializable] private sealed class Result {public string status;public string scope="Actual Unity editor requests to loopback API and named synthetic fault fixture; no player/AOT/device/auth claim";public int passed;public int failed;public string[] checks;}
        private static readonly List<UnityLoopbackRondaTransport> pumps=new List<UnityLoopbackRondaTransport>();
        private static readonly List<string> checks=new List<string>();private static int passed,failed;private static Task running;private static Config config;
        [MenuItem("Jalsa Family/Engineering/Run explicit local client probe")]
        public static void Run() {
            if(running!=null)return;
            string input=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../.tools/unity-client-probe.request.json"));
            if(!File.Exists(input))throw new InvalidOperationException("Explicit local probe config required.");
            config=JsonUtility.FromJson<Config>(File.ReadAllText(input));File.Delete(input);
            var allowed=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../.tools/unity-client-runs"))+Path.DirectorySeparatorChar;
            if(!Path.GetFullPath(config.output).StartsWith(allowed,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Probe output must remain under ignored project .tools/unity-client-runs.");
            EditorApplication.update+=Tick;running=Execute();
        }
        private static void Tick(){foreach(var pump in pumps.ToArray())pump.Tick();EditorApplication.QueuePlayerLoopUpdate();}
        private static UnityLoopbackRondaTransport Transport(string endpoint,string selector="demo-b",double timeout=8){var t=new UnityLoopbackRondaTransport(new Uri(endpoint),selector,timeout);pumps.Add(t);return t;}
        private sealed class ProbeFailure:Exception {internal ProbeFailure(string reason):base(reason){}}
        private static void Check(bool okay){if(!okay)throw new InvalidOperationException("assertion_failed");}
        private static async Task Test(string name,Func<Task> test){try{await test();passed++;checks.Add("PASS "+name);}catch(Exception e){failed++;checks.Add("FAIL "+name+" ("+e.GetType().Name+")"+(e is ProbeFailure?" "+e.Message:""));}}
        private static Task Done()=>Task.CompletedTask;
        private static async Task Execute() {
            try {
                await Task.Delay(1200);
                var b=Transport(config.api);var observer=Transport(config.api,"demo-observer");RondaSnapshot initial=null;
                await Test("loopback-only endpoint and bounded synthetic selector",()=>{try{new UnityLoopbackRondaTransport(new Uri("https://example.invalid/"),"demo-b");throw new Exception();}catch(ArgumentException){}try{new UnityLoopbackRondaTransport(new Uri(config.api),"bad\r\nheader");throw new Exception();}catch(ArgumentException){}return Done();});
                await Test("real API player and observer private-hand isolation",async()=>{var playerReply=await b.ReadAsync("demo-match");if(playerReply.Kind!=TransportKind.Snapshot)throw new ProbeFailure("player_"+playerReply.Kind+"_"+playerReply.ErrorCode);initial=playerReply.Snapshot;var observerReply=await observer.ReadAsync("demo-match");if(observerReply.Kind!=TransportKind.Snapshot)throw new ProbeFailure("observer_"+observerReply.Kind+"_"+observerReply.ErrorCode);var other=observerReply.Snapshot;Check(initial!=null&&initial.Revision==0&&initial.OwnHand.Count==3&&other!=null&&other.OwnHand.Count==0);});
                if(initial==null)throw new ProbeFailure("initial_view_required");
                await Test("real commit lost response retains pending and exact retry acknowledges once",async()=>{
                    var proxy=Transport(config.fixture);var session=new RondaClientSession("probe-B","demo-match",initial.RulesetVersion,proxy);
                    Check((await session.RefreshAsync()).Result==ClientResult.Refreshed);
                    Check((await session.PlayAsync(session.State.Snapshot.OwnHand[0])).Result==ClientResult.RetryPending);
                    var pending=session.State.Pending;Check(pending!=null&&session.State.Snapshot==null);
                    Check((await session.RetryPendingAsync()).Result==ClientResult.Applied&&session.State.Pending==null);
                    Check((await session.RefreshAsync()).Result==ClientResult.Refreshed&&session.State.Snapshot.Revision==1);
                    session.Close();
                });
                await Test("native worker enqueue is pumped on Unity thread",async()=>{var reply=await Task.Run(()=>b.ReadAsync("demo-match"));Check(reply.Kind==TransportKind.Snapshot&&reply.Snapshot.Revision==1);});
                await Test("actual out-of-turn rejection stays definitive",async()=>{var view=(await b.ReadAsync("demo-match")).Snapshot;var reply=await b.PlayAsync(new PlayIntent("demo-match","native-wrong-turn",view.RulesetVersion,view.Revision,view.OwnHand[0]));Check(reply.Kind==TransportKind.Rejected&&reply.ErrorCode=="wrong_turn");});
                await Test("second actor native play and fresh revision",async()=>{var a=Transport(config.api,"demo-a");var view=(await a.ReadAsync("demo-match")).Snapshot;Check((await a.PlayAsync(new PlayIntent("demo-match","native-A",view.RulesetVersion,view.Revision,view.OwnHand[0]))).Kind==TransportKind.Applied);Check((await b.ReadAsync("demo-match")).Snapshot.Revision==2);});
                await Test("Close suppresses late native private snapshot",async()=>{var session=new RondaClientSession("closed","demo-match",initial.RulesetVersion,b);var pending=session.RefreshAsync();session.Close();Check((await pending).Result==ClientResult.Closed&&session.State.Snapshot==null);});
                await Test("cancellation before pump has no private view",async()=>{using var c=new CancellationTokenSource();c.Cancel();Check((await b.ReadAsync("demo-match",c.Token)).Kind==TransportKind.Canceled);});
                var fixture=Transport(config.fixture);
                await Test("streamed body cap rejects oversized response",async()=>{Check((await fixture.ReadAsync("oversize")).Kind==TransportKind.InvalidResponse);});
                await Test("total deadline covers delayed response body",async()=>{var slow=Transport(config.fixture,timeout:0.25);Check((await slow.ReadAsync("slow")).Kind==TransportKind.Unavailable);});
                await Test("cancellation during body consumption",async()=>{using var cancel=new CancellationTokenSource();var task=fixture.ReadAsync("slow",cancel.Token);await Task.Delay(80);cancel.Cancel();Check((await task).Kind==TransportKind.Canceled);});
                await Test("dispose aborts queued and active work without stale publication",async()=>{var t=Transport(config.fixture);var session=new RondaClientSession("dispose","slow",initial.RulesetVersion,t);var task=session.RefreshAsync();t.Tick();session.Close();t.Dispose();Check((await task).Result==ClientResult.Closed&&session.State.Snapshot==null);});
                await Test("native redirect refuses credential forwarding",async()=>{var reply=await fixture.ReadAsync("redirect");Check(reply.Kind==TransportKind.InvalidResponse||reply.Kind==TransportKind.Unavailable);});
                await Test("Retry-After retained without automatic resend",async()=>{var reply=await fixture.ReadAsync("limited");Check(reply.Kind==TransportKind.Retryable&&reply.RetryAfter==TimeSpan.FromSeconds(2));});
                await Test("unknown session clears access",async()=>{var t=Transport(config.api,"unknown");var s=new RondaClientSession("unknown","demo-match",initial.RulesetVersion,t);Check((await s.RefreshAsync()).Result==ClientResult.AccessLost&&s.State.Snapshot==null);});
                await Test("strict JSON rejects extensions duplicate fields and unknown schema",()=>{
                    var intent=new PlayIntent("demo-match","decode",initial.RulesetVersion,0,0);
                    foreach(string text in new[]{"{'protocolVersion':1,'status':'applied','revision':1}","{protocolVersion:1,status:'applied',revision:1}","{\"protocolVersion\":1,\"status\":\"applied\",\"revision\":1,}","{\"protocolVersion\":1,\"status\":\"applied\",\"revision\":01}","{\"protocolVersion\":1,\"status\":\"applied\",\"revision\":0x1}","{\"protocolVersion\":1,\"status\":\"applied\",\"revision\":1/*x*/}","{\"protocolVersion\":1,\"status\":\"applied\",\"revision\":1,\"revision\":1}","{\"protocolVersion\":1,\"status\":\"applied\",\"revision\":1,\"extra\":0}"})
                        Check(LocalProtocol.Decode(200,"application/json",Encoding.UTF8.GetBytes(text),"demo-match",intent,null).Kind==TransportKind.InvalidResponse);
                    return Done();});
                await Test("codec rejects coercion malformed UTF8 and invalid cooldown",()=>{
                    var intent=new PlayIntent("demo-match","decode2",initial.RulesetVersion,0,0);
                    foreach(string revision in new[]{"1.0","1e0","\"1\"","null","true","9223372036854775808"})Check(LocalProtocol.Decode(200,"application/json",Encoding.UTF8.GetBytes("{\"protocolVersion\":1,\"status\":\"applied\",\"revision\":"+revision+"}"),"demo-match",intent,null).Kind==TransportKind.InvalidResponse);
                    Check(LocalProtocol.Decode(200,"application/json",new byte[]{255},"demo-match",null,null).Kind==TransportKind.InvalidResponse);
                    Check(LocalProtocol.Decode(429,"application/json",Encoding.UTF8.GetBytes("{\"error\":\"rate_limited\"}"),"demo-match",null,"999999").Kind==TransportKind.InvalidResponse);return Done();});
            } catch(Exception e){failed++;checks.Add("FAIL probe_setup ("+e.GetType().Name+")");}
            finally {
                EditorApplication.update-=Tick;foreach(var t in pumps)t.Dispose();pumps.Clear();
                var result=new Result{status=failed==0?"PASS":"FAIL",passed=passed,failed=failed,checks=checks.ToArray()};
                Directory.CreateDirectory(Path.GetDirectoryName(config.output));File.WriteAllText(config.output,JsonUtility.ToJson(result,true));
                Debug.Log("JALSA_NATIVE_CLIENT_"+result.status+": "+passed+" passed, "+failed+" failed; no private payload logged.");
                if(Application.isBatchMode)EditorApplication.Exit(failed==0?0:1);
            }
        }
    }
}
