using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Jalsa.Rules.Cards;

namespace Jalsa.Rules.Ronda
{
    public interface ICardShuffler { void Shuffle(IList<SpanishCard> cards); }

    public sealed class PreparedRondaOpening
    {
        public ReadOnlyCollection<SpanishCard> Deck { get; }
        public ReadOnlyCollection<ReadOnlyCollection<SpanishCard>> ReplacementShuffles { get; }
        internal PreparedRondaOpening(List<SpanishCard> deck, List<ReadOnlyCollection<SpanishCard>> shuffles)
        { Deck = deck.ToList().AsReadOnly(); ReplacementShuffles = shuffles.AsReadOnly(); }
    }

    public static class RondaOpening
    {
        // Preserve dealt hands and accepted opening cards. Only the offending drawn card returns
        // to the unseen stock, which is shuffled before the replacement is drawn.
        public static PreparedRondaOpening Prepare(IReadOnlyList<SpanishCard> permutation, int players, ICardShuffler shuffler, int replacementLimit = 128)
        {
            if (players != 2 && players != 4) throw new ArgumentOutOfRangeException(nameof(players));
            if (shuffler == null) throw new ArgumentNullException(nameof(shuffler));
            if (replacementLimit < 1 || replacementLimit > 1024) throw new ArgumentOutOfRangeException(nameof(replacementLimit));
            if (permutation == null || permutation.Count != 40 || permutation.Select(c => c.Id).Distinct().Count() != 40)
                throw new ArgumentException("A complete forty-card permutation is required.", nameof(permutation));
            var hands = permutation.Take(players * 3).ToList();
            var stock = permutation.Skip(players * 3).ToList();
            var table = new List<SpanishCard>();
            var shuffles = new List<ReadOnlyCollection<SpanishCard>>();
            while (table.Count < 4)
            {
                var drawn = stock[0]; stock.RemoveAt(0);
                bool duplicate = table.Any(c => c.RankIndex == drawn.RankIndex);
                table.Add(drawn);
                if (!duplicate && (table.Count < 4 || RondaRules.IsLegalOpening(table))) continue;
                table.RemoveAt(table.Count - 1); stock.Add(drawn);
                if (shuffles.Count >= replacementLimit) throw new InvalidOperationException("Opening replacement budget exhausted; retry explicitly at the host.");
                var ids = stock.Select(c => c.Id).OrderBy(id => id).ToArray();
                shuffler.Shuffle(stock);
                if (!stock.Select(c => c.Id).OrderBy(id => id).SequenceEqual(ids))
                    throw new InvalidOperationException("Shuffler changed the card set.");
                shuffles.Add(stock.ToList().AsReadOnly());
            }
            hands.AddRange(table); hands.AddRange(stock);
            return new PreparedRondaOpening(hands, shuffles);
        }
    }
}
