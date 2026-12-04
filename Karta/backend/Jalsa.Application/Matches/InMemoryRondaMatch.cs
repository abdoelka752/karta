using System;
using System.Collections.Generic;
using Jalsa.Rules.Cards;
using Jalsa.Rules.Ronda;

namespace Jalsa.Application.Matches
{
    // Implement in the trusted host using current verified-session/room access state.
    // Neither this interface nor the string actor parameter authenticates a network client.
    public interface IMatchAccessPolicy
    {
        bool CanAccess(string matchId, string verifiedActorId);
    }

    // Untrusted transport payload: intentionally has no actor, seat, deck, score or outcome.
    public sealed class PlayCardRequest
    {
        public int ProtocolVersion { get; }
        public string MatchId { get; }
        public string CommandId { get; }
        public string RulesetVersion { get; }
        public long ExpectedRevision { get; }
        public int CardId { get; }
        public PlayCardRequest(int protocolVersion, string matchId, string commandId,
            string rulesetVersion, long expectedRevision, int cardId)
        { ProtocolVersion=protocolVersion; MatchId=matchId; CommandId=commandId;
          RulesetVersion=rulesetVersion; ExpectedRevision=expectedRevision; CardId=cardId; }
    }

    public enum CommandStatus { Applied, Forbidden, NotSeated, InvalidRequest, WrongProtocol, WrongMatch, RulesRejected }
    public sealed class CommandOutcome
    {
        public CommandStatus Status { get; }
        public long? Revision { get; }
        public PlayRejection? RuleRejection { get; }
        internal CommandOutcome(CommandStatus status, long? revision=null, PlayRejection? rejection=null)
        { Status=status; Revision=revision; RuleRejection=rejection; }
    }

    // One round, one owning process. No durability, authentication, transport or server entropy here.
    // Construct with trusted, already prepared deck and immutable actor-to-seat roster.
    public sealed class InMemoryRondaMatch
    {
        public const int ProtocolVersion=1;
        private readonly object gate=new object();
        private readonly RondaRound round;
        private readonly Dictionary<string,int> seats=new Dictionary<string,int>(StringComparer.Ordinal);
        private readonly IMatchAccessPolicy access;
        public string MatchId { get; }

        public InMemoryRondaMatch(string matchId, IReadOnlyList<SpanishCard> preparedDeck,
            IReadOnlyList<string> seatedActors, int dealerSeat, IMatchAccessPolicy accessPolicy)
        {
            if(!ValidId(matchId))throw new ArgumentException("Invalid match ID.",nameof(matchId));
            if(accessPolicy==null)throw new ArgumentNullException(nameof(accessPolicy));
            if(seatedActors==null||(seatedActors.Count!=2&&seatedActors.Count!=4))
                throw new ArgumentException("Ronda supports two or four seated actors.",nameof(seatedActors));
            for(int seat=0;seat<seatedActors.Count;seat++)
            {
                var actor=seatedActors[seat];
                if(!ValidActor(actor)||seats.ContainsKey(actor))throw new ArgumentException("Unique bounded actor IDs required.",nameof(seatedActors));
                seats.Add(actor,seat);
            }
            MatchId=matchId;access=accessPolicy;
            round=RondaRound.Start(preparedDeck,seatedActors.Count,dealerSeat);
        }

        public bool TryRead(string verifiedActorId,out RondaView view)
        {
            lock(gate)
            {
                view=null;
                if(!Allowed(verifiedActorId))return false;
                view=seats.TryGetValue(verifiedActorId,out int seat)?round.ViewForSeat(seat):round.SpectatorView();
                return true;
            }
        }

        public CommandOutcome Play(string verifiedActorId,PlayCardRequest request)
        {
            lock(gate)
            {
                // Access is rechecked even for retries: a revoked actor cannot replay a cached result.
                if(!Allowed(verifiedActorId))return new CommandOutcome(CommandStatus.Forbidden);
                if(!seats.TryGetValue(verifiedActorId,out int seat))return new CommandOutcome(CommandStatus.NotSeated);
                if(request==null||!ValidId(request.CommandId)||request.ExpectedRevision<0||request.CardId<0||request.CardId>=40||
                    string.IsNullOrWhiteSpace(request.RulesetVersion)||request.RulesetVersion.Length>64)
                    return new CommandOutcome(CommandStatus.InvalidRequest);
                if(request.ProtocolVersion!=ProtocolVersion)return new CommandOutcome(CommandStatus.WrongProtocol);
                if(!string.Equals(request.MatchId,MatchId,StringComparison.Ordinal))return new CommandOutcome(CommandStatus.WrongMatch);
                // The existing round handles actor-scoped duplicate lookup BEFORE stale revision rejection.
                // Its committed results are naturally bounded by accepted moves in one finite round.
                var result=round.Execute(seat,new PlayCardCommand(request.CommandId,request.ExpectedRevision,
                    new SpanishCard(request.CardId),request.RulesetVersion));
                return new CommandOutcome(result.Accepted?CommandStatus.Applied:CommandStatus.RulesRejected,
                    result.Revision,result.Accepted?(PlayRejection?)null:result.Rejection);
            }
        }

        private bool Allowed(string actor)=>ValidActor(actor)&&access.CanAccess(MatchId,actor);
        private static bool ValidActor(string value)=>!string.IsNullOrWhiteSpace(value)&&value.Length<=128;
        private static bool ValidId(string value)
        {
            if(string.IsNullOrEmpty(value)||value.Length>64)return false;
            foreach(char c in value)if(!((c>='a'&&c<='z')||(c>='A'&&c<='Z')||(c>='0'&&c<='9')||c=='-'||c=='_'))return false;
            return true;
        }
    }
}
