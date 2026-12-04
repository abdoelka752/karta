using System;
using System.Threading;
using System.Threading.Tasks;
namespace Jalsa.Client
{
    public enum ClientPhase { NeedsSnapshot, Ready, Pending, AccessLost, Closed }
    public enum ClientResult { Refreshed, Applied, Rejected, RetryPending, Unavailable, InvalidResponse, AccessLost, Closed, Busy, SnapshotRequired, PendingExists, NoPending, RetryDeferred, Canceled, InvalidCard }
    public sealed class ClientStep
    {
        public ClientResult Result {get;}public string ErrorCode {get;}public long? Revision {get;}
        internal ClientStep(ClientResult result,string error=null,long? revision=null){Result=result;ErrorCode=error;Revision=revision;}
    }
    public sealed class ClientState
    {
        public ClientPhase Phase {get;}public bool IsBusy {get;}public RondaSnapshot Snapshot {get;}public PlayIntent Pending {get;}public DateTimeOffset? RetryNotBefore {get;}
        internal ClientState(ClientPhase phase,bool busy,RondaSnapshot snapshot,PlayIntent pending,DateTimeOffset? retry){Phase=phase;IsBusy=busy;Snapshot=snapshot;Pending=pending;RetryNotBefore=retry;}
    }
    // One immutable session/room context. No request queue, background replay or optimistic game mutation.
    public sealed class RondaClientSession
    {
        private enum Operation { Refresh, Play, Retry }
        private readonly object gate=new();private readonly IRondaTransport transport;private readonly string match,rules;private readonly IClientClock clock;
        private RondaSnapshot snapshot;private PlayIntent pending;private bool busy,closed,accessLost;private long epoch,lastRevision;private DateTimeOffset? retryAt;private TimeSpan? retryDelay;private long retryStarted;
        public string ScopeId {get;} // Non-secret context label, never a bearer selector.
        public RondaClientSession(string scopeId,string matchId,string supportedRuleset,IRondaTransport transport,IClientClock clock=null)
        {
            if(string.IsNullOrWhiteSpace(scopeId)||scopeId.Length>128||!PlayIntent.ValidId(matchId)||string.IsNullOrWhiteSpace(supportedRuleset)||supportedRuleset.Length>64)throw new ArgumentException("Invalid client context.");
            ScopeId=scopeId;match=matchId;rules=supportedRuleset;this.transport=transport??throw new ArgumentNullException(nameof(transport));this.clock=clock??MonotonicClientClock.Instance;
        }
        public ClientState State {get{lock(gate)return new(closed?ClientPhase.Closed:accessLost?ClientPhase.AccessLost:pending!=null?ClientPhase.Pending:snapshot!=null?ClientPhase.Ready:ClientPhase.NeedsSnapshot,busy,snapshot,pending,retryAt);}}
        public Task<ClientStep> RefreshAsync(CancellationToken cancellation=default)=>Run(Operation.Refresh,0,cancellation);
        public Task<ClientStep> PlayAsync(int card,CancellationToken cancellation=default)=>Run(Operation.Play,card,cancellation);
        public Task<ClientStep> RetryPendingAsync(CancellationToken cancellation=default)=>Run(Operation.Retry,0,cancellation);
        public void Close(){lock(gate){closed=true;epoch++;snapshot=null;pending=null;retryAt=null;retryDelay=null;}}
        private async Task<ClientStep> Run(Operation operation,int card,CancellationToken cancellation)
        {
            long version;PlayIntent command;
            lock(gate){
                if(closed)return new(ClientResult.Closed);if(accessLost)return new(ClientResult.AccessLost);if(busy)return new(ClientResult.Busy);
                if(cancellation.IsCancellationRequested)return new(ClientResult.Canceled);
                if(retryDelay.HasValue&&clock.GetElapsedTime(retryStarted)<retryDelay.Value)return new(ClientResult.RetryDeferred);
                retryDelay=null;retryAt=null;
                if(operation==Operation.Play){
                    if(pending!=null)return new(ClientResult.PendingExists);if(snapshot==null)return new(ClientResult.SnapshotRequired);
                    if(snapshot.RoundComplete||snapshot.WinnerTeam>=0||!snapshot.OwnHand.Contains(card))return new(ClientResult.InvalidCard);
                    pending=new PlayIntent(match,Guid.NewGuid().ToString("N"),rules,snapshot.Revision,card);
                }
                if(operation==Operation.Retry&&pending==null)return new(ClientResult.NoPending);
                command=operation==Operation.Refresh?null:pending;version=epoch;busy=true;snapshot=null;
            }
            TransportReply reply;
            try{reply=command==null?await transport.ReadAsync(match,cancellation).ConfigureAwait(false):await transport.PlayAsync(command,cancellation).ConfigureAwait(false);}
            catch(OperationCanceledException){reply=new(TransportKind.Canceled,error:"canceled_unknown_outcome");}
            catch(Exception){reply=new(TransportKind.Unavailable,error:"transport_unknown_outcome");}
            lock(gate){
                busy=false;if(closed||epoch!=version)return new(ClientResult.Closed);
                if(reply==null)return new(ClientResult.InvalidResponse,"invalid_response");
                if(reply.Kind==TransportKind.AccessLost){accessLost=true;snapshot=null;pending=null;retryAt=null;retryDelay=null;return new(ClientResult.AccessLost,reply.ErrorCode);}
                if(reply.Kind==TransportKind.Snapshot&&operation==Operation.Refresh){
                    if(reply.Snapshot==null||reply.Snapshot.MatchId!=match||reply.Snapshot.RulesetVersion!=rules||reply.Snapshot.Revision<lastRevision)return new(ClientResult.InvalidResponse,"snapshot_version_mismatch");
                    snapshot=reply.Snapshot;lastRevision=snapshot.Revision;retryAt=null;retryDelay=null;return new(ClientResult.Refreshed,revision:snapshot.Revision);
                }
                if(reply.Kind==TransportKind.Applied&&command!=null&&reply.Revision==command.ExpectedRevision+1){
                    lastRevision=Math.Max(lastRevision,reply.Revision.Value);pending=null;retryAt=null;retryDelay=null;return new(ClientResult.Applied,revision:reply.Revision);
                }
                if(reply.Kind==TransportKind.Rejected){if(command!=null)pending=null;retryAt=null;retryDelay=null;return new(ClientResult.Rejected,reply.ErrorCode);}
                if(reply.Kind==TransportKind.Retryable){if(reply.RetryAfter.HasValue){retryDelay=reply.RetryAfter.Value;retryStarted=clock.GetTimestamp();retryAt=clock.GetUtcNow()+reply.RetryAfter.Value;}return new(pending!=null?ClientResult.RetryPending:ClientResult.Unavailable,reply.ErrorCode);}
                if(reply.Kind==TransportKind.Canceled)return new(ClientResult.Canceled,reply.ErrorCode);
                if(reply.Kind==TransportKind.Unavailable)return new(pending!=null?ClientResult.RetryPending:ClientResult.Unavailable,reply.ErrorCode);
                return new(ClientResult.InvalidResponse,reply.ErrorCode??"unexpected_reply");
            }
        }
    }
}
