using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Jalsa.Rules.Cards
{
    public enum SpanishSuit { Coins, Cups, Swords, Clubs }

    // Stable IDs match the supplied faces: suit * 10 + rank index (1..7,10,11,12).
    public readonly struct SpanishCard : IEquatable<SpanishCard>
    {
        public int Id { get; }
        public SpanishSuit Suit => (SpanishSuit)(Id / 10);
        public int RankIndex => Id % 10;
        public int Rank => RankIndex < 7 ? RankIndex + 1 : RankIndex + 3;
        public SpanishCard(int id)
        {
            if (id < 0 || id >= 40) throw new ArgumentOutOfRangeException(nameof(id));
            Id = id;
        }
        public static SpanishCard From(SpanishSuit suit, int rank)
        {
            if ((int)suit < 0 || (int)suit > 3) throw new ArgumentOutOfRangeException(nameof(suit));
            int index = rank >= 1 && rank <= 7 ? rank - 1 : rank >= 10 && rank <= 12 ? rank - 3 : -1;
            if (index < 0) throw new ArgumentOutOfRangeException(nameof(rank));
            return new SpanishCard((int)suit * 10 + index);
        }
        public bool Equals(SpanishCard other) => Id == other.Id;
        public override bool Equals(object obj) => obj is SpanishCard other && Equals(other);
        public override int GetHashCode() => Id;
        public override string ToString() => Suit + ":" + Rank;
        public static ReadOnlyCollection<SpanishCard> Deck()
        {
            var cards = new List<SpanishCard>(40);
            for (int i = 0; i < 40; i++) cards.Add(new SpanishCard(i));
            return cards.AsReadOnly();
        }
    }
}
