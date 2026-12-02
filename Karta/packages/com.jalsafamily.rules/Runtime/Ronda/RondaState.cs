using System;
using System.Collections.Generic;
using System.Linq;
using Jalsa.Rules.Cards;

namespace Jalsa.Rules.Ronda
{
    internal sealed class RondaState
    {
        internal int Players, Dealer, Turn, Deal, LastCollector = -1, Winner = -1;
        internal long Revision;
        internal bool Complete;
        internal List<SpanishCard> Deck = new List<SpanishCard>(), Table = new List<SpanishCard>(), HitCards = new List<SpanishCard>();
        internal List<SpanishCard>[] Hands, Captured = { new List<SpanishCard>(), new List<SpanishCard>() };
        internal int[] Scores = new int[2];
        internal List<Announcement> PendingAnnouncements = new List<Announcement>();
        internal AnnouncementKind[] VisibleAnnouncements;
        internal int DroppedSeat = -1, DroppedCard = -1, HitRank = -1, HitSeat = -1, HitCount;
        internal bool HitSweep;

        internal RondaState Clone() => new RondaState
        {
            Players = Players, Dealer = Dealer, Turn = Turn, Deal = Deal, LastCollector = LastCollector,
            Winner = Winner, Revision = Revision, Complete = Complete,
            Deck = Deck.ToList(), Table = Table.ToList(), HitCards = HitCards.ToList(),
            Hands = Hands.Select(h => h.ToList()).ToArray(), Captured = Captured.Select(c => c.ToList()).ToArray(),
            Scores = (int[])Scores.Clone(), PendingAnnouncements = PendingAnnouncements.ToList(),
            VisibleAnnouncements = (AnnouncementKind[])VisibleAnnouncements.Clone(),
            DroppedSeat = DroppedSeat, DroppedCard = DroppedCard, HitRank = HitRank,
            HitSeat = HitSeat, HitCount = HitCount, HitSweep = HitSweep
        };

        internal void Validate()
        {
            var cards = Deck.Concat(Table).Concat(Hands.SelectMany(h => h)).Concat(Captured.SelectMany(h => h)).Concat(HitCards).ToArray();
            if (cards.Length != 40 || cards.Select(c => c.Id).Distinct().Count() != 40)
                throw new InvalidOperationException("Card conservation violated.");
            if (Table.Select(c => c.RankIndex).Distinct().Count() != Table.Count)
                throw new InvalidOperationException("Table ranks must be distinct.");
            if ((Players != 2 && Players != 4) || Hands.Length != Players || Turn < 0 || Turn >= Players ||
                Dealer < 0 || Dealer >= Players || Hands.Any(h => h.Count > 3) || Scores.Any(p => p < 0))
                throw new InvalidOperationException("Invalid round state.");
        }
    }
}
