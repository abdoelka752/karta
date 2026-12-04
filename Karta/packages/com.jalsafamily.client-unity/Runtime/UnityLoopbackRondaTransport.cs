using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine.Networking;
namespace Jalsa.Client.Unity
{
    // Construct, Tick and Dispose on the owning Unity main thread. Enqueue operations from any thread.
    // Tick owns every UnityWebRequest call, including abort; cancellation callbacks never touch Unity APIs.
    public sealed class UnityLoopbackRondaTransport : IRondaTransport, IDisposable
    {
        private sealed class Work {
            internal string Match;internal PlayIntent Intent;internal CancellationToken Cancellation;
            internal readonly TaskCompletionSource<TransportReply> Completion=new TaskCompletionSource<TransportReply>(TaskCreationOptions.RunContinuationsAsynchronously);
            internal UnityWebRequest Request;internal BoundedDownload Download;internal long Started;
        }
        private sealed class BoundedDownload : DownloadHandlerScript {
            private readonly byte[] body=new byte[LocalProtocol.MaximumBytes];private int length;
            internal bool Exceeded;
            internal BoundedDownload():base(new byte[2048]){}
            protected override void ReceiveContentLengthHeader(ulong size){if(size>LocalProtocol.MaximumBytes)Exceeded=true;}
            protected override bool ReceiveData(byte[] data,int count){if(Exceeded||count<0||count>body.Length-length){Exceeded=true;return false;}if(count>0){Buffer.BlockCopy(data,0,body,length,count);length+=count;}return true;}
            internal byte[] Bytes(){var value=new byte[length];Buffer.BlockCopy(body,0,value,0,length);return value;}
        }
        private readonly object gate=new object();private readonly Queue<Work> queued=new Queue<Work>();private readonly List<Work> active=new List<Work>();
        private readonly Uri endpoint;private readonly string selector;private readonly int thread=Thread.CurrentThread.ManagedThreadId;private readonly double timeout;
        private bool disposed;private const int MaximumOperations=4;
        public UnityLoopbackRondaTransport(Uri endpoint,string syntheticSelector,double timeoutSeconds=8) {
            if(endpoint==null||!endpoint.IsAbsoluteUri||endpoint.Scheme!="http"||endpoint.Host!="127.0.0.1"||endpoint.AbsolutePath!="/"||endpoint.Query.Length!=0||endpoint.Fragment.Length!=0||endpoint.UserInfo.Length!=0||string.IsNullOrEmpty(syntheticSelector)||syntheticSelector.Length>128||syntheticSelector.Any(c=>!(c>='A'&&c<='Z'||c>='a'&&c<='z'||c>='0'&&c<='9'||c=='-'||c=='_'))||double.IsNaN(timeoutSeconds)||timeoutSeconds<0.1||timeoutSeconds>30)
                throw new ArgumentException("Explicit loopback test endpoint/session and bounded timeout required.");
            this.endpoint=endpoint;selector=syntheticSelector;timeout=timeoutSeconds;
        }
        public Task<TransportReply> ReadAsync(string matchId,CancellationToken cancellation=default){if(!PlayIntent.ValidId(matchId))throw new ArgumentException("Invalid match ID.");return Enqueue(matchId,null,cancellation);}
        public Task<TransportReply> PlayAsync(PlayIntent intent,CancellationToken cancellation=default){if(intent==null)throw new ArgumentNullException(nameof(intent));return Enqueue(intent.MatchId,intent,cancellation);}
        private Task<TransportReply> Enqueue(string match,PlayIntent intent,CancellationToken cancellation) {
            lock(gate){
                if(disposed||cancellation.IsCancellationRequested)return Task.FromResult(Canceled());
                if(queued.Count+active.Count>=MaximumOperations)return Task.FromResult(new TransportReply(TransportKind.Unavailable,error:"local_transport_busy"));
                var work=new Work{Match=match,Intent=intent,Cancellation=cancellation};queued.Enqueue(work);return work.Completion.Task;
            }
        }
        public void Tick() {
            Owner();lock(gate){
                if(disposed)return;
                while(queued.Count>0){var w=queued.Dequeue();if(w.Cancellation.IsCancellationRequested){w.Completion.TrySetResult(Canceled());continue;}
                    try {
                        w.Download=new BoundedDownload();w.Request=new UnityWebRequest(new Uri(endpoint,"v1/matches/"+w.Match+(w.Intent==null?"":"/commands/play")),w.Intent==null?"GET":"POST");
                        w.Request.downloadHandler=w.Download;w.Request.redirectLimit=0;w.Request.timeout=(int)Math.Ceiling(timeout);w.Request.useHttpContinue=false;
                        w.Request.SetRequestHeader("Authorization","Bearer "+selector);w.Request.SetRequestHeader("Accept","application/json");
                        if(w.Intent!=null){w.Request.uploadHandler=new UploadHandlerRaw(LocalProtocol.Encode(w.Intent));w.Request.SetRequestHeader("Content-Type","application/json; charset=utf-8");}
                        w.Started=Stopwatch.GetTimestamp();w.Request.SendWebRequest();active.Add(w);
                    } catch(Exception){Finish(w,new TransportReply(TransportKind.Unavailable,error:"request_setup_failed"));}
                }
                for(int i=active.Count-1;i>=0;i--){var w=active[i];TransportReply reply=null;
                    if(w.Cancellation.IsCancellationRequested){w.Request.Abort();reply=Canceled();}
                    else if((Stopwatch.GetTimestamp()-w.Started)/(double)Stopwatch.Frequency>=timeout){w.Request.Abort();reply=new TransportReply(TransportKind.Unavailable,error:"timeout_unknown_outcome");}
                    else if(w.Download.Exceeded){w.Request.Abort();reply=LocalProtocol.Invalid();}
                    else if(w.Request.isDone){
                        if(w.Request.result==UnityWebRequest.Result.ConnectionError)reply=new TransportReply(TransportKind.Unavailable,error:"connection_unknown_outcome");
                        else if(w.Request.result==UnityWebRequest.Result.DataProcessingError)reply=LocalProtocol.Invalid();
                        else reply=LocalProtocol.Decode(w.Request.responseCode,w.Request.GetResponseHeader("Content-Type"),w.Download.Bytes(),w.Match,w.Intent,w.Request.GetResponseHeader("Retry-After"));
                    }
                    if(reply!=null){active.RemoveAt(i);Finish(w,reply);}
                }
            }
        }
        private static TransportReply Canceled()=>new TransportReply(TransportKind.Canceled,error:"canceled_unknown_outcome");
        private static void Finish(Work work,TransportReply reply){work.Request?.Dispose();if(work.Request==null)work.Download?.Dispose();work.Completion.TrySetResult(reply);}
        private void Owner(){if(Thread.CurrentThread.ManagedThreadId!=thread)throw new InvalidOperationException("Pump/dispose on the owning Unity main thread.");}
        public void Dispose(){Owner();lock(gate){if(disposed)return;disposed=true;while(queued.Count>0)queued.Dequeue().Completion.TrySetResult(Canceled());foreach(var w in active){w.Request.Abort();Finish(w,Canceled());}active.Clear();}}
    }
}
