using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Jalsa.Rules.Cards;

namespace Jalsa.Rules.Ronda
{
    public enum AnnouncementKind { None, Ronda, Tringa }

    internal readonly struct Announcement
    {
        internal readonly int Seat, Rank;
        internal readonly AnnouncementKind Kind;
        internal int Value => Kind == AnnouncementKind.Tringa ? 5 : Kind == AnnouncementKind.Ronda ? 1 : 0;
        internal Announcement(int seat, int rank, AnnouncementKind kind) { Seat = seat; Rank = rank; Kind = kind; }
    }

    public static class RondaRules
    {
        public const string Version = "jalsa-ronda-0.1";
        public const int TargetScore = 41;

        public static bool IsLegalOpening(IReadOnlyList<SpanishCard> table)
        {
            if (table == null || table.Count != 4) return false;
            var ranks = table.Select(c => c.RankIndex).OrderBy(r => r).ToArray();
            return ranks.Distinct().Count() == 4 && ranks[3] - ranks[0] != 3;
        }

        // Rank equality forces capture; stop at the first gap. No sums or 12 -> 1 wrap.
        public static ReadOnlyCollection<SpanishCard> Capture(IReadOnlyList<SpanishCard> table, SpanishCard played)
        {
            if (table == null) throw new ArgumentNullException(nameof(table));
            if (table.Select(c => c.RankIndex).Distinct().Count() != table.Count)
                throw new ArgumentException("Ronda table contains duplicate ranks.", nameof(table));
            var taken = new List<SpanishCard>();
            for (int rank = played.RankIndex; rank < 10; rank++)
            {
                int found = -1;
                for (int i = 0; i < table.Count; i++) if (table[i].RankIndex == rank) { found = i; break; }
                if (found < 0) break;
                taken.Add(table[found]);
            }
            return taken.AsReadOnly();
        }

        internal static Announcement Detect(int seat, IReadOnlyList<SpanishCard> hand)
        {
            foreach (var group in hand.GroupBy(c => c.RankIndex))
                if (group.Count() >= 2) return new Announcement(seat, group.Key, group.Count() == 3 ? AnnouncementKind.Tringa : AnnouncementKind.Ronda);
            return new Announcement(seat, -1, AnnouncementKind.None);
        }

        internal static int[] SettleAnnouncements(IReadOnlyList<Announcement> entries)
        {
            var points = new int[2];
            if (entries.Count == 0) return points;
            int strength = entries.Max(a => (int)a.Kind * 10 + a.Rank);
            var winners = entries.Where(a => (int)a.Kind * 10 + a.Rank == strength).ToArray();
            int share = entries.Sum(a => a.Value) / winners.Length;
            foreach (var winner in winners) points[winner.Seat % 2] += share;
            return points;
        }

        internal static int Winner(IReadOnlyList<int> scores)
            => Math.Max(scores[0], scores[1]) < TargetScore || scores[0] == scores[1] ? -1 : scores[0] > scores[1] ? 0 : 1;
    }
}
