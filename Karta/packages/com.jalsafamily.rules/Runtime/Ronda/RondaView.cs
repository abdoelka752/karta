using System;
using System.Collections.ObjectModel;
using System.Linq;
using Jalsa.Rules.Cards;

namespace Jalsa.Rules.Ronda
{
    // An explicit allowlist projection. Never expose state, deck order or pending announcement ranks.
    public sealed class RondaView
    {
        public string RulesetVersion => RondaRules.Version;
        public long Revision { get; }
        public int TurnSeat { get; }
        public int DealerSeat { get; }
        public int DealNumber { get; }
        public int DeckCount { get; }
        public int LastCollectorSeat { get; }
        public bool RoundComplete { get; }
        public int WinnerTeam { get; }
        public ReadOnlyCollection<SpanishCard> Table { get; }
        public ReadOnlyCollection<SpanishCard> OwnHand { get; }
        public ReadOnlyCollection<int> HandCounts { get; }
        public ReadOnlyCollection<int> CapturedCounts { get; }
        public ReadOnlyCollection<int> Scores { get; }
        public ReadOnlyCollection<AnnouncementKind> Announcements { get; }
        public int PendingHitCount { get; }
        public int PendingHitSeat { get; }
        public ReadOnlyCollection<SpanishCard> PendingHitCards { get; }

        internal RondaView(RondaState s, int? seat)
        {
            Revision = s.Revision; TurnSeat = s.Turn; DealerSeat = s.Dealer; DealNumber = s.Deal;
            DeckCount = s.Deck.Count; LastCollectorSeat = s.LastCollector;
            RoundComplete = s.Complete; WinnerTeam = s.Winner;
            Table = s.Table.ToList().AsReadOnly();
            OwnHand = (seat.HasValue ? s.Hands[seat.Value].ToList() : new System.Collections.Generic.List<SpanishCard>()).AsReadOnly();
            HandCounts = s.Hands.Select(h => h.Count).ToList().AsReadOnly();
            CapturedCounts = s.Captured.Select(c => c.Count).ToList().AsReadOnly();
            Scores = s.Scores.ToList().AsReadOnly();
            Announcements = s.VisibleAnnouncements.ToList().AsReadOnly();
            PendingHitCount = s.HitCount; PendingHitSeat = s.HitSeat;
            PendingHitCards = s.HitCards.ToList().AsReadOnly();
        }
    }
}
