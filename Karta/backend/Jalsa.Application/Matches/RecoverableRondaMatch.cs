using System;
using System.Collections.Generic;
using System.Linq;
using Jalsa.Rules.Cards;
using Jalsa.Rules.Ronda;

namespace Jalsa.Application.Matches
{
    // Server-only persistence records. Never serialize these to a client or diagnostic log.
    public sealed class RecordedPlay
    {
        public string ActorId { get; }
        public PlayCardRequest Request { get; }
        public long Revision { get; }
        public RecordedPlay(string actorId, PlayCardRequest request, long revision)
        { ActorId=actorId; Request=request??throw new ArgumentNullException(nameof(request)); Revision=revision; }
    }

    // Public invalidation only: no actor, hand, deck or command payload. Delivery is at least once.
    public sealed class MatchChanged
    {
        public string MatchId { get; }
        public long Revision { get; }
        public string EventId => MatchId+":"+Revision;
        internal MatchChanged(string matchId,long revision){MatchId=matchId;Revision=revision;}
    }

    public sealed class StoredRondaMatch
    {
        public const int SchemaVersion=1;
        public int FormatVersion { get; }
        public string MatchId { get; }
        public string RulesetVersion { get; }
        public int DealerSeat { get; }
        public IReadOnlyList<SpanishCard> PreparedDeck { get; }
        public IReadOnlyList<string> Actors { get; }
        public IReadOnlyList<RecordedPlay> Plays { get; }
        public int Generation => Plays.Count;
        public IReadOnlyList<MatchChanged> Outbox { get; }

        // Inputs are trusted server configuration / validated database data, never request JSON.
        public StoredRondaMatch(string matchId,string rulesetVersion,int dealerSeat,
            IEnumerable<SpanishCard> preparedDeck,IEnumerable<string> actors,IEnumerable<RecordedPlay> plays,int formatVersion=SchemaVersion)
        {
            FormatVersion=formatVersion;MatchId=matchId;RulesetVersion=rulesetVersion;DealerSeat=dealerSeat;
            PreparedDeck=Array.AsReadOnly((preparedDeck??throw new ArgumentNullException(nameof(preparedDeck))).ToArray());
            Actors=Array.AsReadOnly((actors??throw new ArgumentNullException(nameof(actors))).ToArray());
            var history=(plays??throw new ArgumentNullException(nameof(plays))).Take(37).ToArray();
            if(history.Length>36||history.Any(p=>p==null))throw new ArgumentException("Invalid finite-round history.",nameof(plays));
            Plays=Array.AsReadOnly(history);
            Outbox=Array.AsReadOnly(history.Select(p=>new MatchChanged(matchId,p.Revision)).ToArray());
        }

        internal StoredRondaMatch Append(string actor,PlayCardRequest request,long revision) =>
            new StoredRondaMatch(MatchId,RulesetVersion,DealerSeat,PreparedDeck,Actors,
                Plays.Concat(new[]{new RecordedPlay(actor,request,revision)}));

        // Validate private persistence input without exposing any round or granting live access.
        public void ValidateForStorage(){Restore(new DenyLiveAccess());}
        private sealed class DenyLiveAccess:IMatchAccessPolicy
        {public bool CanAccess(string match,string actor)=>false;}

        internal InMemoryRondaMatch Restore(IMatchAccessPolicy access)
        {
            if(FormatVersion!=SchemaVersion)throw new InvalidOperationException("Stored schema unsupported.");
            if(RulesetVersion!=RondaRules.Version)throw new InvalidOperationException("Stored ruleset unsupported.");
            var recovery=new RecoveryAccess(access,Actors);
            var live=new InMemoryRondaMatch(MatchId,PreparedDeck,Actors,DealerSeat,recovery);
            live.TryRead(Actors[0],out var initial);
            long previous=initial.Revision;
            foreach(var entry in Plays)
            {
                if(entry.Request.MatchId!=MatchId)throw new InvalidOperationException("Corrupt stored match identity.");
                var result=live.Play(entry.ActorId,entry.Request);
                if(result.Status!=CommandStatus.Applied||result.Revision!=entry.Revision||entry.Revision!=previous+1)
                    throw new InvalidOperationException("Corrupt stored command history.");
                previous=entry.Revision;
            }
            recovery.Replaying=false;
            return live;
        }
        private sealed class RecoveryAccess:IMatchAccessPolicy
        {
            private readonly IMatchAccessPolicy current;private readonly HashSet<string> actors;
            public bool Replaying=true;
            public RecoveryAccess(IMatchAccessPolicy policy,IEnumerable<string> values){current=policy;actors=new HashSet<string>(values,StringComparer.Ordinal);}
            public bool CanAccess(string match,string actor)=>Replaying?actors.Contains(actor):current.CanAccess(match,actor);
        }
    }

    // Implementations MUST atomically CAS generation + immutable state/history/results + outbox.
    // Immutable definition and accepted history prefix must never be replaced.
    // A false return means no write. Exceptions may mean unknown commit: retry the SAME command ID.
    // Match IDs are never reused; Load returns one consistent snapshot. Storage is server-only.
    public interface IRondaMatchStore
    {
        StoredRondaMatch Load(string matchId);
        bool TryCommit(int expectedGeneration,StoredRondaMatch next);
    }
    public enum StoredCommandStatus { Committed, Rejected, Unavailable, RetryLater }
    public sealed class StoredCommandOutcome
    {
        public StoredCommandStatus Status { get; }
        public CommandOutcome Command { get; }
        internal StoredCommandOutcome(StoredCommandStatus status,CommandOutcome command=null){Status=status;Command=command;}
    }

    // Rehydrates one finite round per operation. No process-local state is acknowledged before CAS.
    // This is an adapter seam, not a durable database implementation or authenticated endpoint.
    public sealed class RecoverableRondaMatch
    {
        private readonly string matchId;private readonly IRondaMatchStore store;private readonly IMatchAccessPolicy access;
        public RecoverableRondaMatch(string matchId,IRondaMatchStore store,IMatchAccessPolicy access)
        { if(string.IsNullOrWhiteSpace(matchId)||matchId.Length>64)throw new ArgumentException("Invalid match ID.",nameof(matchId));
          this.matchId=matchId;this.store=store??throw new ArgumentNullException(nameof(store));this.access=access??throw new ArgumentNullException(nameof(access)); }
        private bool Allowed(string actor)=>!string.IsNullOrWhiteSpace(actor)&&actor.Length<=128&&access.CanAccess(matchId,actor);
        private StoredRondaMatch Load()
        {var state=store.Load(matchId);if(state!=null&&state.MatchId!=matchId)throw new InvalidOperationException("Store returned wrong match.");return state;}
        public bool TryRead(string verifiedActorId,out RondaView view)
        {
            view=null;if(!Allowed(verifiedActorId))return false;
            var state=Load();return state!=null&&state.Restore(access).TryRead(verifiedActorId,out view);
        }
        public StoredCommandOutcome Play(string verifiedActorId,PlayCardRequest request)
        {
            for(int attempt=0;attempt<3;attempt++)
            {
                if(!Allowed(verifiedActorId))return new StoredCommandOutcome(StoredCommandStatus.Unavailable);
                var state=Load();if(state==null)return new StoredCommandOutcome(StoredCommandStatus.Unavailable);
                var owner=state.Restore(access);
                if(!owner.TryRead(verifiedActorId,out var before))return new StoredCommandOutcome(StoredCommandStatus.Unavailable);
                var result=owner.Play(verifiedActorId,request);
                if(result.Status!=CommandStatus.Applied)return new StoredCommandOutcome(StoredCommandStatus.Rejected,result);
                // Existing accepted result (possibly older revision) is already committed, not another write.
                if(result.Revision<=before.Revision)return new StoredCommandOutcome(StoredCommandStatus.Committed,result);
                if(!Allowed(verifiedActorId))return new StoredCommandOutcome(StoredCommandStatus.Unavailable);
                if(store.TryCommit(state.Generation,state.Append(verifiedActorId,request,result.Revision.Value)))
                    return new StoredCommandOutcome(StoredCommandStatus.Committed,result);
            }
            return new StoredCommandOutcome(StoredCommandStatus.RetryLater);
        }
    }
}
