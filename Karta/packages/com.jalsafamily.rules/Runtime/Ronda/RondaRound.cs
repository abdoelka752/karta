using System;
using System.Collections.Generic;
using System.Linq;
using Jalsa.Rules.Cards;

namespace Jalsa.Rules.Ronda
{
    public enum PlayRejection { None, InvalidCommand, WrongRuleset, RequestConflict, StaleRevision, RoundClosed, WrongTurn, CardNotOwned }
    public sealed class PlayCardCommand
    {
        public string RequestId { get; }
        public string RulesetVersion { get; }
        public long ExpectedRevision { get; }
        public SpanishCard Card { get; }
        public PlayCardCommand(string requestId, long expectedRevision, SpanishCard card, string rulesetVersion = RondaRules.Version)
        { RequestId = requestId; ExpectedRevision = expectedRevision; Card = card; RulesetVersion = rulesetVersion; }
        internal bool SamePayload(PlayCardCommand other) => ExpectedRevision == other.ExpectedRevision && Card.Equals(other.Card) && RulesetVersion == other.RulesetVersion;
    }
    public sealed class PlayResult
    {
        public bool Accepted => Rejection == PlayRejection.None;
        public PlayRejection Rejection { get; }
        public long Revision { get; }
        internal PlayResult(PlayRejection rejection, long revision) { Rejection = rejection; Revision = revision; }
    }

    // Trusted local domain owner, single-threaded. Not authentication, durable idempotency or a network endpoint.
    public sealed class RondaRound
    {
        private RondaState state;
        private readonly Dictionary<string, (PlayCardCommand command, PlayResult result)> committed = new Dictionary<string, (PlayCardCommand, PlayResult)>();
        internal RondaState StateForTests => state.Clone();
        internal RondaRound(RondaState fixture) { fixture.Validate(); state = fixture.Clone(); }

        // The application supplies a complete prepared permutation and dealer. Invalid opening requests replacement
        // at that boundary; no hidden/random shuffle, timeout, wallet or new round is invented here.
        public static RondaRound Start(IReadOnlyList<SpanishCard> preparedDeck, int playerCount, int dealerSeat, int score0 = 0, int score1 = 0)
        {
            if (playerCount != 2 && playerCount != 4) throw new ArgumentOutOfRangeException(nameof(playerCount));
            if (dealerSeat < 0 || dealerSeat >= playerCount) throw new ArgumentOutOfRangeException(nameof(dealerSeat));
            if (preparedDeck == null || preparedDeck.Count != 40 || preparedDeck.Select(c => c.Id).Distinct().Count() != 40)
                throw new ArgumentException("Supply all forty cards exactly once.", nameof(preparedDeck));
            if (score0 < 0 || score1 < 0 || RondaRules.Winner(new[] { score0, score1 }) >= 0)
                throw new ArgumentException("Cannot start an already won round.");
            var s = new RondaState { Players = playerCount, Dealer = dealerSeat, Turn = (dealerSeat + 1) % playerCount,
                Deck = preparedDeck.ToList(), Hands = Enumerable.Range(0, playerCount).Select(_ => new List<SpanishCard>()).ToArray(),
                VisibleAnnouncements = new AnnouncementKind[playerCount], Scores = new[] { score0, score1 } };
            Deal(s);
            s.Table = s.Deck.Take(4).ToList(); s.Deck.RemoveRange(0, 4);
            if (!RondaRules.IsLegalOpening(s.Table)) throw new ArgumentException("Opening needs explicit replacement/shuffle at the application boundary.", nameof(preparedDeck));
            s.Validate(); return new RondaRound(s);
        }

        public RondaView SpectatorView() => new RondaView(state, null);
        // Call only with a seat resolved by the owning application, never an unverified client-supplied seat.
        public RondaView ViewForSeat(int trustedSeat)
        {
            if (trustedSeat < 0 || trustedSeat >= state.Players) throw new ArgumentOutOfRangeException(nameof(trustedSeat));
            return new RondaView(state, trustedSeat);
        }

        public PlayResult Execute(int trustedSeat, PlayCardCommand command)
        {
            PlayResult Reject(PlayRejection reason) => new PlayResult(reason, state.Revision);
            if (command == null || string.IsNullOrWhiteSpace(command.RequestId) || command.RequestId.Length > 64 || trustedSeat < 0 || trustedSeat >= state.Players)
                return Reject(PlayRejection.InvalidCommand);
            string key = trustedSeat + ":" + command.RequestId;
            if (committed.TryGetValue(key, out var old))
                return old.command.SamePayload(command) ? old.result : Reject(PlayRejection.RequestConflict);
            if (command.RulesetVersion != RondaRules.Version) return Reject(PlayRejection.WrongRuleset);
            if (command.ExpectedRevision != state.Revision) return Reject(PlayRejection.StaleRevision);
            if (state.Complete || state.Winner >= 0) return Reject(PlayRejection.RoundClosed);
            if (trustedSeat != state.Turn) return Reject(PlayRejection.WrongTurn);
            if (!state.Hands[trustedSeat].Contains(command.Card)) return Reject(PlayRejection.CardNotOwned);
            var next = state.Clone();
            Apply(next, command.Card);
            next.Revision++; next.Validate();
            state = next;
            var result = new PlayResult(PlayRejection.None, state.Revision);
            committed.Add(key, (command, result)); // <=36 accepted moves for this round; rejected commands are not retained.
            return result;
        }

        private static void CheckWinner(RondaState s) { s.Winner = RondaRules.Winner(s.Scores); }
        private static void Deal(RondaState s)
        {
            s.Deal++; s.PendingAnnouncements.Clear(); Array.Clear(s.VisibleAnnouncements, 0, s.Players);
            s.DroppedSeat = s.DroppedCard = -1;
            for (int offset = 1; offset <= s.Players; offset++)
            {
                int seat = (s.Dealer + offset) % s.Players;
                s.Hands[seat].AddRange(s.Deck.Take(3)); s.Deck.RemoveRange(0, 3);
                var a = RondaRules.Detect(seat, s.Hands[seat]);
                s.VisibleAnnouncements[seat] = a.Kind;
                if (a.Kind != AnnouncementKind.None) s.PendingAnnouncements.Add(a);
            }
            if (s.PendingAnnouncements.Count == 1) SettleAnnouncements(s);
        }
        private static void SettleAnnouncements(RondaState s)
        {
            var points = RondaRules.SettleAnnouncements(s.PendingAnnouncements);
            s.Scores[0] += points[0]; s.Scores[1] += points[1];
            s.PendingAnnouncements.Clear(); CheckWinner(s);
        }
        private static void CloseHit(RondaState s)
        {
            if (s.HitCount == 0) return;
            s.Captured[s.HitSeat % 2].AddRange(s.HitCards); s.LastCollector = s.HitSeat;
            s.Scores[s.HitSeat % 2] += (s.HitCount == 1 ? 1 : s.HitCount == 2 ? 5 : 10) + (s.HitSweep ? 1 : 0);
            s.HitCards.Clear(); s.HitCount = 0; s.HitRank = s.HitSeat = -1; s.HitSweep = false;
            CheckWinner(s);
        }
        private static void Apply(RondaState s, SpanishCard card)
        {
            bool reply = s.HitCount > 0 && card.RankIndex == s.HitRank;
            if (s.HitCount > 0 && !reply)
            {
                CloseHit(s);
                if (s.Winner >= 0) return; // Triggering command closes the stable event; its card is not played after a win.
            }
            int actor = s.Turn;
            bool finalCard = s.Deck.Count == 0 && s.Hands.Sum(h => h.Count) == 1;
            var captured = RondaRules.Capture(s.Table, card);
            bool hit = !reply && s.DroppedSeat == (actor + s.Players - 1) % s.Players && s.DroppedCard >= 0 &&
                new SpanishCard(s.DroppedCard).RankIndex == card.RankIndex && captured.Any(c => c.Id == s.DroppedCard);
            s.Hands[actor].Remove(card);
            foreach (var taken in captured) s.Table.Remove(taken);
            if (reply)
            {
                s.HitCards.Add(card); s.HitCards.AddRange(captured); s.HitSeat = actor; s.HitCount++;
                if (s.HitCount == 3) CloseHit(s);
            }
            else if (hit)
            {
                s.HitRank = card.RankIndex; s.HitSeat = actor; s.HitCount = 1;
                s.HitCards.Add(card); s.HitCards.AddRange(captured);
                s.HitSweep = s.Table.Count == 0 && !finalCard;
                if (s.Players == 2) CloseHit(s);
            }
            else if (captured.Count > 0)
            {
                s.Captured[actor % 2].Add(card); s.Captured[actor % 2].AddRange(captured); s.LastCollector = actor;
                if (s.Table.Count == 0 && !finalCard) { s.Scores[actor % 2]++; CheckWinner(s); }
            }
            else s.Table.Add(card);
            s.DroppedSeat = captured.Count == 0 && !reply && !hit ? actor : -1;
            s.DroppedCard = s.DroppedSeat >= 0 ? card.Id : -1;
            s.Turn = (actor + 1) % s.Players;
            if (s.Winner >= 0 || s.Hands.Any(h => h.Count > 0)) return;
            CloseHit(s);
            if (s.Winner >= 0) return;
            SettleAnnouncements(s);
            if (s.Winner >= 0) return;
            if (s.Deck.Count > 0) { Deal(s); return; }
            // A legal played round always has a collector (four copies of every rank).
            if (s.LastCollector < 0) throw new InvalidOperationException("Completed round without a collector.");
            s.Captured[s.LastCollector % 2].AddRange(s.Table); s.Table.Clear();
            for (int team = 0; team < 2; team++) s.Scores[team] += Math.Max(0, s.Captured[team].Count - 20);
            CheckWinner(s); s.Complete = true;
        }
    }
}
