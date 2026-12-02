using System;
using System.Collections.Generic;
using System.Linq;
using Jalsa.Rules.Cards;
using Jalsa.Rules.Ronda;

namespace Jalsa.Rules.Practice
{
    // Local practice only. Seeded System.Random is reproducible and is NOT online shuffle security.
    public sealed class RondaPracticeSession
    {
        private sealed class LocalShuffler : ICardShuffler
        {
            private readonly Random random;
            internal LocalShuffler(int seed) { random = new Random(seed); }
            internal int FirstDealer(int players) => random.Next(players);
            public void Shuffle(IList<SpanishCard> cards)
            {
                for (int i = cards.Count - 1; i > 0; i--)
                { int j = random.Next(i + 1); var temporary = cards[i]; cards[i] = cards[j]; cards[j] = temporary; }
            }
        }
        private readonly LocalShuffler shuffler;
        private RondaRound round;
        public int RoundNumber { get; private set; }
        public int PlayerCount { get; }
        public int LocalSeat { get; }
        public PreparedRondaOpening Preparation { get; private set; }
        public RondaView PublicView => round.SpectatorView();
        public RondaView PlayerView => LocalSeat<0?round.SpectatorView():round.ViewForSeat(LocalSeat);
        public bool Closed => PublicView.RoundComplete || PublicView.WinnerTeam >= 0;
        // Optional first permutation is a trusted local replay/fixture input, never a network command.
        public RondaPracticeSession(int seed, IReadOnlyList<SpanishCard> firstPermutation = null, int? firstDealer = null, int playerCount = 2,int localSeat=0)
        {
            if(playerCount!=2&&playerCount!=4)throw new ArgumentOutOfRangeException(nameof(playerCount));
            PlayerCount=playerCount;
            if(localSeat < -1||localSeat>=playerCount)throw new ArgumentOutOfRangeException(nameof(localSeat));
            LocalSeat=localSeat;
            shuffler = new LocalShuffler(seed);
            int dealer = firstDealer ?? shuffler.FirstDealer(PlayerCount);
            if (dealer < 0 || dealer >=PlayerCount) throw new ArgumentOutOfRangeException(nameof(firstDealer));
            Begin(dealer, 0, 0, firstPermutation);
        }
        private void Begin(int dealer, int score0, int score1, IReadOnlyList<SpanishCard> firstPermutation = null)
        {
            var cards = firstPermutation == null ? SpanishCard.Deck().ToList() : firstPermutation.ToList();
            if (firstPermutation == null) shuffler.Shuffle(cards);
            var preparation = RondaOpening.Prepare(cards, PlayerCount, shuffler);
            var next = RondaRound.Start(preparation.Deck, PlayerCount, dealer, score0, score1);
            Preparation = preparation; round = next; RoundNumber++;
        }
        public PlayResult Play(SpanishCard card)
        {
            var view = PublicView;
            return round.Execute(LocalSeat, new PlayCardCommand("local-" + view.Revision, view.Revision, card));
        }
        public PlayResult PlayComputer(bool includeLocalSeat=false)
        {
            if (Closed || PublicView.TurnSeat == LocalSeat&&!includeLocalSeat) return null;
            int actor=PublicView.TurnSeat;
            var view = round.ViewForSeat(actor);
            // Bot policy receives only its own allowlisted observation, never the player's hand or stock.
            var choice = view.OwnHand.OrderByDescending(c => RondaRules.Capture(view.Table, c).Count)
                .ThenBy(c => c.RankIndex).ThenBy(c => c.Id).First();
            return round.Execute(actor, new PlayCardCommand("local-" + view.Revision, view.Revision, choice));
        }
        public bool NextRound()
        {
            var view = PublicView;
            if (!view.RoundComplete || view.WinnerTeam >= 0) return false;
            Begin((view.DealerSeat + 1) % PlayerCount, view.Scores[0], view.Scores[1]);
            return true;
        }
    }
}
