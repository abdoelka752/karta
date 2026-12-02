using System;
using System.Collections.Generic;
using System.Linq;
using Jalsa.Rules.Cards;
using Jalsa.Rules.Ronda;
using Jalsa.Rules.Practice;
using Jalsa.Rules.Sessions;

// Dependency-free executable specification. It can run with the installed Roslyn/runtime fallback;
// it is not NUnit discovery, a .NET SDK build, server authorization or a network test.
internal static class Program
{
    private sealed class TestShuffler : ICardShuffler
    {
        private readonly Action<IList<SpanishCard>> shuffle;
        internal TestShuffler(Action<IList<SpanishCard>> shuffle) { this.shuffle=shuffle; }
        public void Shuffle(IList<SpanishCard> cards) => shuffle(cards);
    }
    private static void First(IList<SpanishCard> cards, SpanishCard chosen)
    { int at=cards.IndexOf(chosen);Check(at>=0,"fixture replacement missing");var temp=cards[0];cards[0]=cards[at];cards[at]=temp; }
    private static int failures;
    private static readonly List<string> passed = new List<string>();
    private static void Check(bool condition, string message) { if (!condition) throw new Exception(message); }
    private static void Test(string name, Action body)
    {
        try { body(); passed.Add(name); Console.WriteLine("PASS " + name); }
        catch (Exception e) { failures++; Console.WriteLine("FAIL " + name + ": " + e.Message); }
    }
    private static SpanishCard C(int rank, int suit = 0) => SpanishCard.From((SpanishSuit)suit, rank);
    private static RondaState Fixture(int players, int turn, SpanishCard[] table, params SpanishCard[][] hands)
    {
        var s = new RondaState { Players = players, Turn = turn, Dealer = players - 1, Deal = 1,
            Table = table.ToList(), Hands = hands.Select(h => h.ToList()).ToArray(), VisibleAnnouncements = new AnnouncementKind[players] };
        var used = table.Concat(hands.SelectMany(h => h)).Select(c => c.Id).ToArray();
        Check(used.Distinct().Count() == used.Length, "test fixture duplicates a card");
        // Complete forty-card fixture; all unspecified cards have already been captured.
        s.Captured[0] = SpanishCard.Deck().Where(c => !used.Contains(c.Id)).ToList();
        s.Validate(); return s;
    }
    private static void Play(RondaRound round, int actor, SpanishCard card, string id = null)
    {
        var before = round.SpectatorView();
        var result = round.Execute(actor, new PlayCardCommand(id ?? "move-" + before.Revision, before.Revision, card));
        Check(result.Accepted, result.Rejection.ToString());
        round.StateForTests.Validate();
    }
    private static void CaptureCase(string id, SpanishCard[] table, SpanishCard card, int[] expected)
    {
        Test(id, () => Check(RondaRules.Capture(table, card).Select(c => c.Rank).SequenceEqual(expected), "capture sequence"));
    }
    private static int[] Ann(params Announcement[] entries) => RondaRules.SettleAnnouncements(entries);
    private static Announcement A(int seat, int rank, bool tringa = false) => new Announcement(seat, C(rank).RankIndex, tringa ? AnnouncementKind.Tringa : AnnouncementKind.Ronda);
    private static SpanishCard[] Prepared(int players)
    {
        // Distinct ranks in all hands; legal non-consecutive opening after the hands.
        var prefix = Enumerable.Range(0, players).SelectMany(s => new[] { C(1, s), C(3, s), C(5, s) }).ToList();
        prefix.AddRange(new[] { C(2), C(4), C(7), C(12) });
        return prefix.Concat(SpanishCard.Deck().Where(c => !prefix.Contains(c))).ToArray();
    }
    private static RondaRound HitFixture(bool sweep = false)
    {
        var s = Fixture(4, 0, sweep ? new SpanishCard[0] : new[] { C(12) },
            new[] { C(5), C(1) }, new[] { C(5, 1), C(2) }, new[] { C(5, 2), C(3) }, new[] { C(5, 3), C(4) });
        return new RondaRound(s);
    }
    private static void MainCases()
    {
        Test("Cards forty IDs, suits and ranks roundtrip", () => {
            Check(SpanishCard.Deck().Count == 40, "deck size");
            foreach (var c in SpanishCard.Deck()) Check(SpanishCard.From(c.Suit, c.Rank).Equals(c), "mapping");
            foreach (int rank in new[] { 0, 8, 9, 13 }) { bool threw = false; try { C(rank); } catch (ArgumentOutOfRangeException) { threw = true; } Check(threw, "bad rank accepted"); }
        });
        CaptureCase("R01 gap after 10", new[] { C(6), C(7), C(10), C(12) }, C(6, 1), new[] { 6, 7, 10 });
        CaptureCase("R02 no sum", new[] { C(1), C(2) }, C(3), new int[0]);
        Test("R03 chain and sweep", () => {
            var r = new RondaRound(Fixture(2, 0, new[] { C(7), C(10), C(11) }, new[] { C(7, 1) }, new[] { C(2) }));
            Play(r, 0, C(7, 1)); Check(r.SpectatorView().Table.Count == 0 && r.SpectatorView().Scores[0] == 1, "sweep");
        });
        CaptureCase("R04 no wrap", new[] { C(12), C(1) }, C(12, 1), new[] { 12 });
        Test("R05 capturing dropped card in a chain is not a hit", () => {
            var s = Fixture(2, 0, new[] { C(3), C(4) }, new[] { C(3, 1) }, new[] { C(2) });
            s.DroppedSeat = 1; s.DroppedCard = C(4).Id;
            var r = new RondaRound(s); Play(r, 0, C(3, 1)); Check(r.SpectatorView().Scores[0] == 1, "only sweep");
        });
        Test("R06 duplicate opening detected (replacement deferred)", () => Check(!RondaRules.IsLegalOpening(new[] { C(2), C(2, 1), C(6), C(12) }), "duplicate opening"));
        Test("R07 opening chain and legal alternative", () => {
            Check(!RondaRules.IsLegalOpening(new[] { C(6), C(7), C(10), C(11) }), "chain opening");
            Check(RondaRules.IsLegalOpening(new[] { C(2), C(5), C(10), C(12) }), "legal opening");
        });
        foreach (int players in new[] { 2, 4 }) Test(players == 2 ? "R08 initial 1v1 deal" : "R09 initial 2v2 deal", () => {
            var r = RondaRound.Start(Prepared(players), players, players - 1);
            var v = r.SpectatorView(); Check(v.HandCounts.All(n => n == 3) && v.DeckCount == 36 - 3 * players && v.TurnSeat == 0, "deal counts");
        });
        Test("R10 higher pair", () => Check(Ann(A(0, 7), A(1, 12)).SequenceEqual(new[] { 0, 2 }), "points"));
        Test("R11 tringa beats pair", () => Check(Ann(A(0, 12), A(1, 1, true)).SequenceEqual(new[] { 0, 6 }), "points"));
        Test("R12 higher tringa", () => Check(Ann(A(0, 3, true), A(1, 10, true)).SequenceEqual(new[] { 0, 10 }), "points"));
        Test("R13 tied pair", () => Check(Ann(A(0, 7), A(1, 7)).SequenceEqual(new[] { 1, 1 }), "split"));
        Test("R14 odd announcement pool discards fraction", () => Check(Ann(A(0, 7), A(1, 7), A(2, 3)).SequenceEqual(new[] { 1, 1 }), "floor split"));
        Test("R15 four-card hit settles ten and transfers bundle", () => {
            var r = HitFixture(); for (int i = 0; i < 4; i++) Play(r, i, C(5, i));
            var s = r.StateForTests; Check(s.Scores.SequenceEqual(new[] { 0, 10 }) && s.HitCards.Count == 0 && s.LastCollector == 3 && s.Captured[1].Count == 4, "hit settlement");
        });
        Test("R16 interrupted chain settles five", () => {
            var r = HitFixture(); for (int i = 0; i < 3; i++) Play(r, i, C(5, i)); Play(r, 3, C(4));
            var s = r.StateForTests; Check(s.Scores.SequenceEqual(new[] { 5, 0 }) && s.LastCollector == 2, "five replaces one");
        });
        Test("R17 hit sweep follows bundle once", () => {
            var r = HitFixture(true); for (int i = 0; i < 3; i++) Play(r, i, C(5, i)); Play(r, 3, C(4));
            Check(r.SpectatorView().Scores[0] == 6, "five plus one sweep");
        });
        Test("R18 deal boundary clears previous drop", () => {
            var s = Fixture(2, 1, new[] { C(5) }, new SpanishCard[0], new[] { C(2) });
            // Give a complete next deal from previously captured cards, including a matching five.
            var next = new[] { C(5, 1), C(1), C(3), C(4), C(6), C(7) };
            foreach (var c in next) s.Captured[0].Remove(c); s.Deck.AddRange(next);
            s.DroppedSeat = 0; s.DroppedCard = C(5).Id;
            var r = new RondaRound(s); Play(r, 1, C(2)); Play(r, 0, C(5, 1));
            Check(r.SpectatorView().Scores[0] == 0 && r.StateForTests.DroppedCard == -1, "no cross-deal hit");
        });
        Test("R19 final dealer card hit has no sweep or plus-five", () => {
            var s = Fixture(2, 1, new[] { C(5) }, new SpanishCard[0], new[] { C(5, 1) });
            s.DroppedSeat = 0; s.DroppedCard = C(5).Id;
            // Split previous captures 19/19 so majority points cannot hide a scoring bug.
            s.Captured[1].AddRange(s.Captured[0].Skip(19)); s.Captured[0].RemoveRange(19, 19);
            var r = new RondaRound(s); Play(r, 1, C(5, 1));
            Check(r.SpectatorView().Scores.SequenceEqual(new[] { 0, 2 }), "one hit plus one majority; no sweep");
        });
        Test("R20 majority 26/14 and 20/20", () => {
            foreach (int wanted in new[] { 20, 26 }) {
                var s = Fixture(2, 1, new[] { C(1), C(3), C(5) }, new SpanishCard[0], new[] { C(12, 1) });
                s.LastCollector = 0; int beforeRemainder = wanted - 4;
                s.Captured[1].AddRange(s.Captured[0].Skip(beforeRemainder)); s.Captured[0].RemoveRange(beforeRemainder, s.Captured[0].Count - beforeRemainder);
                var r = new RondaRound(s); Play(r, 1, C(12, 1));
                Check(r.SpectatorView().Scores.SequenceEqual(new[] { Math.Max(0, wanted - 20), 0 }), "majority");
            }
        });
        Test("R21 leftover cards go to last collector without sweep", () => {
            var s = Fixture(2, 1, new[] { C(1), C(3) }, new SpanishCard[0], new[] { C(12) }); s.LastCollector = 0;
            var r = new RondaRound(s); Play(r, 1, C(12)); var v = r.SpectatorView();
            Check(v.RoundComplete && v.Table.Count == 0 && v.CapturedCounts.Sum() == 40 && v.Scores[0] == 20, "only majority, no sweep");
        });
        Test("R22 forty points cannot win on unsettled hit", () => {
            var r0 = HitFixture(); var s = r0.StateForTests; s.Scores[1] = 40; var r = new RondaRound(s);
            Play(r, 0, C(5)); Play(r, 1, C(5, 1));
            Check(r.SpectatorView().WinnerTeam == -1 && r.SpectatorView().Scores[1] == 40, "premature win");
            Play(r, 2, C(5, 2)); Play(r, 3, C(4)); Check(r.SpectatorView().Scores.SequenceEqual(new[] { 5, 40 }), "cancel prior hit");
        });
        Test("R23 lone announcement wins before a card is played", () => {
            var prefix = new[] { C(7), C(7, 1), C(3), C(1), C(4), C(6), C(2), C(5), C(10), C(12) };
            var deck = prefix.Concat(SpanishCard.Deck().Where(c => !prefix.Contains(c))).ToArray();
            var r = RondaRound.Start(deck, 2, 1, 40, 0);
            Check(r.SpectatorView().WinnerTeam == 0 && r.SpectatorView().Scores[0] == 41 && r.SpectatorView().HandCounts.Sum() == 6, "announcement win");
            Check(r.Execute(0, new PlayCardCommand("closed", 0, C(7))).Rejection == PlayRejection.RoundClosed, "play after win");
        });
        Test("R24 equal 41 scores continue", () => {
            var points = Ann(A(0, 7), A(1, 7)); Check(RondaRules.Winner(new[] { 40 + points[0], 40 + points[1] }) == -1, "tie policy");
        });
        Test("R25 turn, ownership, revision, ruleset and idempotency", () => {
            var r = RondaRound.Start(Prepared(2), 2, 1); var before = r.ViewForSeat(0);
            Check(r.Execute(1, new PlayCardCommand("bad-turn", 0, C(1, 1))).Rejection == PlayRejection.WrongTurn, "turn");
            Check(r.Execute(0, new PlayCardCommand("bad-card", 0, C(12, 3))).Rejection == PlayRejection.CardNotOwned, "ownership");
            Check(r.Execute(0, new PlayCardCommand("bad-rev", 10, C(1))).Rejection == PlayRejection.StaleRevision, "revision");
            Check(r.Execute(0, new PlayCardCommand("bad-rules", 0, C(1), "other")).Rejection == PlayRejection.WrongRuleset, "ruleset");
            Check(r.SpectatorView().Revision == 0 && r.ViewForSeat(0).OwnHand.SequenceEqual(before.OwnHand), "rejection mutated state");
            var cmd = new PlayCardCommand("once", 0, before.OwnHand[0]); var accepted = r.Execute(0, cmd);
            Check(accepted.Accepted && ReferenceEquals(accepted, r.Execute(0, cmd)) && r.SpectatorView().Revision == 1, "replayed move");
            Check(r.Execute(0, new PlayCardCommand("once", 0, before.OwnHand[1])).Rejection == PlayRejection.RequestConflict, "payload conflict");
            Check(before.OwnHand.Count == 3 && before.Revision == 0, "old view changed");
            bool readOnly = false; try { ((IList<SpanishCard>)before.OwnHand)[0] = C(12); } catch (NotSupportedException) { readOnly = true; } Check(readOnly, "mutable view");
        });
        Test("R26 allowlist projection hides hands, deck and announcement ranks", () => {
            var r = RondaRound.Start(Prepared(4), 4, 3); var v = r.SpectatorView();
            Check(v.OwnHand.Count == 0 && r.ViewForSeat(0).OwnHand.Count == 3 && r.ViewForSeat(2).OwnHand.All(c => c.Suit == SpanishSuit.Swords), "hands");
            var names = typeof(RondaView).GetProperties().Select(p => p.Name).OrderBy(n => n).ToArray();
            var allowed = new[] { "RulesetVersion", "Revision", "TurnSeat", "DealerSeat", "DealNumber", "DeckCount", "LastCollectorSeat", "RoundComplete", "WinnerTeam", "Table", "OwnHand", "HandCounts", "CapturedCounts", "Scores", "Announcements", "PendingHitCount", "PendingHitSeat", "PendingHitCards" }.OrderBy(n => n);
            Check(names.SequenceEqual(allowed), "unexpected projection field");
        });
        Test("Invalid decks and internal table corruption rejected", () => {
            bool threw = false; try { RondaRound.Start(Enumerable.Repeat(C(1), 40).ToArray(), 2, 0); } catch (ArgumentException) { threw = true; } Check(threw, "bad deck");
            threw = false; try { RondaRules.Capture(new[] { C(1), C(1, 1) }, C(1, 2)); } catch (ArgumentException) { threw = true; } Check(threw, "duplicate table");
            var prefix = new[] { C(1), C(3), C(5), C(1, 1), C(3, 1), C(5, 1), C(6), C(7), C(10), C(11) };
            var deck = prefix.Concat(SpanishCard.Deck().Where(c => !prefix.Contains(c))).ToArray();
            threw = false; try { RondaRound.Start(deck, 2, 1); } catch (ArgumentException) { threw = true; } Check(threw, "opening must request preparation instead of silently shuffling");
        });
        Test("Stable hit win stops triggering card and later announcements", () => {
            var r0 = HitFixture(); var s = r0.StateForTests; s.Scores[1] = 40; s.PendingAnnouncements.Add(A(0, 1)); var r = new RondaRound(s);
            Play(r, 0, C(5)); Play(r, 1, C(5, 1)); Play(r, 2, C(3));
            Check(r.SpectatorView().WinnerTeam == 1 && r.ViewForSeat(2).OwnHand.Contains(C(3)) && r.SpectatorView().Scores[0] == 0, "post-win movement/points");
        });
    }
    private static string Fingerprint(RondaState s)
    {
        string Ids(IEnumerable<SpanishCard> cards) => string.Join(",",cards.Select(c=>c.Id));
        return string.Join("|",s.Players,s.Dealer,s.Turn,s.Deal,s.LastCollector,s.Winner,s.Revision,s.Complete,
            Ids(s.Deck),Ids(s.Table),Ids(s.HitCards),string.Join(";",s.Hands.Select(Ids)),string.Join(";",s.Captured.Select(Ids)),
            string.Join(",",s.Scores),string.Join(";",s.PendingAnnouncements.Select(a=>a.Seat+":"+a.Rank+":"+a.Kind)),
            string.Join(",",s.VisibleAnnouncements),s.DroppedSeat,s.DroppedCard,s.HitRank,s.HitSeat,s.HitCount,s.HitSweep);
    }
    private static void ReplayRounds()
    {
        int rounds = 0, commands = 0;
        for (int players = 2; players <= 4; players += 2)
        for (int seed = 0; seed < 250; seed++)
        {
            var rng = new Random(seed); SpanishCard[] deck;
            do {
                deck = SpanishCard.Deck().ToArray();
                for (int i = deck.Length - 1; i > 0; i--) { int j = rng.Next(i + 1); var tmp = deck[i]; deck[i] = deck[j]; deck[j] = tmp; }
            } while (!RondaRules.IsLegalOpening(deck.Skip(players * 3).Take(4).ToArray()));
            // Test-only pseudo-random fixtures. Production entropy/replacement is not implemented by this sampler.
            var a = RondaRound.Start(deck, players, players - 1); var b = RondaRound.Start(deck, players, players - 1);
            int moves = 0;
            while (!a.SpectatorView().RoundComplete && a.SpectatorView().WinnerTeam < 0)
            {
                Check(moves < 36, "round failed to terminate"); var v = a.SpectatorView(); int actor = v.TurnSeat;
                var card = a.ViewForSeat(actor).OwnHand[rng.Next(a.ViewForSeat(actor).OwnHand.Count)];
                var cmd = new PlayCardCommand("r-" + moves, v.Revision, card);
                Check(a.Execute(actor, cmd).Accepted && b.Execute(actor, cmd).Accepted, "legal command rejected");
                a.StateForTests.Validate(); b.StateForTests.Validate();
                Check(Fingerprint(a.StateForTests)==Fingerprint(b.StateForTests), "full-state replay diverged");
                for (int seat = 0; seat < players; seat++) {
                    var av = a.ViewForSeat(seat); var bv = b.ViewForSeat(seat);
                    Check(av.OwnHand.SequenceEqual(bv.OwnHand) && av.Table.SequenceEqual(bv.Table) && av.Scores.SequenceEqual(bv.Scores) && av.PendingHitCards.SequenceEqual(bv.PendingHitCards), "replay diverged");
                }
                Check(a.SpectatorView().OwnHand.Count == 0, "spectator leak"); moves++; commands++;
            }
            var end = a.SpectatorView(); Check(moves == 36 && end.CapturedCounts.Sum() == 40 && end.HandCounts.Sum() == 0 && end.DeckCount == 0, "round totals");
            Check(end.DealNumber == (players == 2 ? 6 : 3), "redeal count"); rounds++;
        }
        Console.WriteLine("DETAIL replay rounds=" + rounds + " commands=" + commands + "; not a performance benchmark");
    }
    private static void PracticeCases()
    {
        SpanishCard[] Permutation(params SpanishCard[] prefix) => prefix.Concat(SpanishCard.Deck().Where(c=>!prefix.Contains(c))).ToArray();
        Test("Opening replacement preserves hands and accepted table; outcomes replay",()=>{
            var deck=Permutation(C(1),C(3),C(5),C(1,1),C(3,1),C(5,1),C(2),C(2,1),C(6),C(12));
            var original=deck.ToArray();
            var prepared=RondaOpening.Prepare(deck,2,new TestShuffler(cards=>First(cards,C(4))));
            Check(prepared.ReplacementShuffles.Count==1&&prepared.Deck.Take(7).SequenceEqual(deck.Take(7)),"changed already dealt cards");
            Check(prepared.Deck.Skip(7).First().Equals(C(4))&&deck.SequenceEqual(original),"replacement/source mutation");
            int cursor=0;
            var replay=RondaOpening.Prepare(deck,2,new TestShuffler(cards=>{var recorded=prepared.ReplacementShuffles[cursor++];for(int i=0;i<cards.Count;i++)cards[i]=recorded[i];}));
            Check(prepared.Deck.SequenceEqual(replay.Deck),"replacement replay changed");
            RondaRound.Start(prepared.Deck,2,1).StateForTests.Validate();
        });
        Test("Opening four-card chain replaces only its final card",()=>{
            var deck=Permutation(C(1),C(3),C(5),C(1,1),C(3,1),C(5,1),C(6),C(7),C(10),C(11));
            var p=RondaOpening.Prepare(deck,2,new TestShuffler(cards=>First(cards,C(2))));
            Check(p.Deck.Take(9).SequenceEqual(deck.Take(9))&&p.Deck[9].Equals(C(2))&&p.ReplacementShuffles.Count==1,"chain repair");
        });
        Test("Opening rejects corrupt shuffler and bounds retries without mutating input",()=>{
            var deck=Permutation(C(1),C(3),C(5),C(1,1),C(3,1),C(5,1),C(2),C(2,1),C(6),C(12));
            var original=deck.ToArray();bool threw=false;
            try {RondaOpening.Prepare(deck,2,new TestShuffler(cards=>cards[0]=cards[1]));} catch(InvalidOperationException){threw=true;}
            Check(threw&&deck.SequenceEqual(original),"corrupt shuffle accepted or input mutated");
            int calls=0;threw=false;
            try {RondaOpening.Prepare(deck,2,new TestShuffler(cards=>{calls++;First(cards,C(2,1));}),2);} catch(InvalidOperationException){threw=true;}
            Check(threw&&calls==2&&deck.SequenceEqual(original),"unbounded replacement");
        });
        Test("Local practice plays complete rounds, preserves scores and rotates dealer",()=>{
            var p=new RondaPracticeSession(17,firstDealer:1);int moves=0;
            Check(!p.NextRound(),"new round during play");
            while(!p.Closed){var v=p.PlayerView;if(v.TurnSeat==0)Check(p.Play(v.OwnHand[0]).Accepted,"player move");else Check(p.PlayComputer().Accepted,"computer move");Check(++moves<=36,"termination");}
            var before=p.PublicView;Check(moves==36&&before.CapturedCounts.Sum()==40,"full practice round");
            Check(p.NextRound()&&p.RoundNumber==2&&p.PublicView.DealerSeat!=before.DealerSeat,"round transition");
            Check(p.PublicView.Scores[0]>=before.Scores[0]&&p.PublicView.Scores[1]>=before.Scores[1],"lost scores");
            var revision=p.PublicView.Revision;Check(p.Play(p.PlayerView.OwnHand[0]).Rejection==PlayRejection.WrongTurn&&p.PublicView.Revision==revision,"wrong turn mutated practice");
        });
        Test("Four-seat practice advances all three computers and preserves teams across rounds",()=>{
            var p=new RondaPracticeSession(17,firstDealer:3,playerCount:4);int moves=0;
            Check(p.PlayerCount==4&&p.PublicView.HandCounts.Count==4&&p.PlayerView.OwnHand.Count==3,"four seats");
            Check(p.PublicView.OwnHand.Count==0&&p.PlayComputer()==null,"spectator privacy or computer on human turn");
            while(!p.Closed)
            {
                var v=p.PlayerView;int actor=v.TurnSeat;
                Check(actor==0?p.Play(v.OwnHand[0]).Accepted:p.PlayComputer().Accepted,"legal actor move");
                var after=p.PublicView;
                Check(after.DeckCount+after.Table.Count+after.HandCounts.Sum()+after.CapturedCounts.Sum()+after.PendingHitCards.Count==40,"card conservation");
                Check(++moves<=36,"termination");
                if(!p.Closed)Check(after.TurnSeat==(actor+1)%4,"seat rotation");
            }
            var before=p.PublicView;
            Check(moves==36&&before.CapturedCounts.Sum()==40,"four-seat full round");
            Check(p.NextRound()&&p.PublicView.DealerSeat==0,"dealer wraps modulo four");
            Check(p.PublicView.Scores[0]>=before.Scores[0]&&p.PublicView.Scores[1]>=before.Scores[1],"team scores lost");
            bool invalid=false;try{new RondaPracticeSession(1,playerCount:3);}catch(ArgumentOutOfRangeException){invalid=true;}Check(invalid,"unsupported seat count");
        });
        Test("Practice computer capture choice uses an own-hand observation",()=>{
            var deck=Permutation(C(1),C(3),C(5),C(6,1),C(2,1),C(4,1),C(6),C(7),C(10),C(12));
            var p=new RondaPracticeSession(1,deck,1);Check(p.Play(C(1)).Accepted,"opening move");
            Check(p.PlayComputer().Accepted&&p.PublicView.CapturedCounts[1]==4&&!p.PublicView.Table.Any(c=>c.Rank==6||c.Rank==7||c.Rank==10),"computer missed visible chain");
        });
        Test("Practice supports a legal ten-card center without losing cards",()=>{
            var deck=Permutation(C(2),C(4),C(6),C(10,1),C(11,1),C(12,1),C(1),C(3),C(5),C(7));
            var p=new RondaPracticeSession(17,deck,1);
            foreach(int rank in new[]{2,4,6}){Check(p.Play(C(rank)).Accepted,"player drop");Check(p.PlayComputer().Accepted,"computer drop");}
            Check(p.PublicView.Table.Count==10&&p.PublicView.DealNumber==2,"crowded center fixture");
        });
        Test("Practice first dealer varies with explicit local entropy and replays",()=>{
            var dealers=new HashSet<int>();
            for(int seed=0;seed<50;seed++)
            {
                var a=new RondaPracticeSession(seed);var b=new RondaPracticeSession(seed);
                dealers.Add(a.PublicView.DealerSeat);
                Check(a.PublicView.DealerSeat==b.PublicView.DealerSeat&&a.PlayerView.OwnHand.SequenceEqual(b.PlayerView.OwnHand)&&a.PublicView.Table.SequenceEqual(b.PublicView.Table),"initial replay diverged");
            }
            Check(dealers.Count==2,"first dealer is fixed");
        });
    }
    private static SeatRoster Roster(int capacity=4,bool full=false)
    {
        var r=new SeatRoster("P1",capacity,full?Enumerable.Range(1,capacity).Select(i=>"P"+i).ToArray():new[]{"P1","P2"});
        r.Provision(new[]{"P1","P2","P3","P4","P5","P6"},new[]{"P2"});return r;
    }
    private static void SeatCases()
    {
        Test("Seats owner and member invite, visitor and absent identity cannot",()=>{
            var r=Roster();Check(r.Invite("P3","P4",2,0)==0&&r.Invite("P1","missing",2,0)==0,"untrusted role/presence");
            int a=r.Invite("P2","P3",2,0),b=r.Invite("P1","P4",3,0);Check(a>0&&b>0,"authorized invites");
            Check(r.Respond("P3",a,true,1)&&r.Respond("P4",b,true,1)&&r.Ready&&r.OccupiedCount==4,"accepted seats");
            Check(r.Invite("P1","P5",0,2)==0&&r.TakeOpenSeat("P5",3,true,2)==false&&r.OccupiedCount==4,"full table overfilled");
        });
        Test("Seats target consent, cancellation, decline, expiry and role recheck",()=>{
            var r=Roster();int id=r.Invite("P1","P3",2,0);Check(!r.Respond("P4",id,true,1)&&r.OccupiedCount==2,"wrong recipient");
            Check(r.Cancel("P1",id,2)&&!r.Respond("P3",id,true,3),"cancelled acceptance");
            id=r.Invite("P1","P3",2,4);Check(r.Respond("P3",id,false,5)&&!r.Respond("P3",id,true,6),"decline idempotency");
            id=r.Invite("P1","P3",2,10);Check(!r.Respond("P3",id,true,60010)&&r.View(2).InvitedPerson==null,"expiry inclusive");
            id=r.Invite("P2","P3",2,60011);r.Provision(new[]{"P1","P2","P3"},new string[0]);Check(!r.Respond("P3",id,true,60012),"revoked inviter role");
        });
        Test("Seat reservation prevents two accepts for one slot and one person in two slots",()=>{
            var r=Roster();int a=r.Invite("P1","P3",2,0);Check(r.Invite("P2","P4",2,0)==0&&r.Invite("P1","P3",3,0)==0,"reservation race");
            Check(r.Respond("P3",a,true,1)&&!r.Respond("P3",a,true,1)&&r.SeatOf("P3")==2&&r.OccupiedCount==3,"duplicate acceptance");
            Check(!r.Leave(null,2),"null identity released vacant seat");
        });
        Test("Replacement waits at round boundary while computer retains active seat",()=>{
            var r=Roster(full:true);Check(r.BeginRound("P1",0)&&r.Leave("P3",1)&&r.View(2).BotUntilBoundary,"round departure");
            int id=r.Invite("P2","P5",2,2);Check(r.Respond("P5",id,true,3)&&r.View(2).Person==null&&r.View(2).NextPerson=="P5"&&r.SeatOf("P5")==-1,"replacement inherited current hand");
            Check(r.CompleteRound(4)&&r.View(2).Person=="P5"&&!r.View(2).BotUntilBoundary&&r.BeginRound("P1",5),"boundary promotion");
        });
        Test("Disconnected seat is reserved for thirty seconds and late rejoin fails",()=>{
            var r=Roster(full:true);r.BeginRound("P1",0);Check(r.Disconnect("P3",10)&&!r.Disconnect("P3",20000),"disconnect timer extended");
            Check(r.Invite("P1","P5",2,30009)==0&&r.Reconnect("P3",30009),"grace lost");
            r.Disconnect("P3",40000);Check(!r.Reconnect("P3",70000)&&r.View(2).Person==null&&r.View(2).BotUntilBoundary,"late rejoin");
            Check(r.Invite("P1","P5",2,70000)>0,"expired slot remains blocked");
        });
        Test("Mic and game admissions remain separate and require self-join permission",()=>{
            var game=Roster();var mic=Roster(10);int id=mic.Invite("P1","P3",2,0);
            Check(mic.Respond("P3",id,true,1)&&game.SeatOf("P3")==-1,"mic acceptance changed game");
            Check(!mic.TakeOpenSeat("P4",3,false,2)&&mic.TakeOpenSeat("P4",3,true,2)&&!mic.TakeOpenSeat("P4",4,true,3),"self permission/duplicate");
        });
        Test("Roster ready/start, computer fill and invalid initialization",()=>{
            var r=Roster();Check(!r.BeginRound("P2",0)&&!r.BeginRound("P1",0)&&!r.FillComputer("P2",2,0),"start/owner gates");
            Check(r.FillComputer("P1",2,0)&&r.FillComputer("P1",3,0)&&r.BeginRound("P1",1)&&!r.FillComputer("P1",0,2),"computer fills");
            bool invalid=false;try{new SeatRoster("P1",4,new[]{"P1","P1"});}catch(ArgumentException){invalid=true;}Check(invalid,"duplicate seed");
        });
        Test("Invitation history is bounded and spectator bot can finish abandoned local turn",()=>{
            var r=Roster();for(int i=0;i<70;i++){int id=r.Invite("P1","P3",2,i);Check(id>0&&r.Respond("P3",id,false,i),"history request");}Check(r.Invitations.Count<=40,"unbounded history");
            var p=new RondaPracticeSession(17,firstDealer:1);Check(p.PlayComputer()==null&&p.PlayComputer(true).Accepted&&p.PublicView.Revision==1,"abandoned local seat");
        });
    }
    private static TableLobby Lobby(params string[] initial)
    {var lobby=new TableLobby("P1",initial);lobby.Seats.Provision(new[]{"P1","P2","P3","P4","P5"},new[]{"P2"});return lobby;}
    private static void LobbyCases()
    {
        Test("Lobby mode matrix follows all seven game versions instead of a universal four-player choice",()=>{
            string[] games={"ronda","hez2","quinza","touti","parchisi","draughts","chess"};
            string[] expected={"Duel/Individuals/Teams","Duel/Individuals/Individuals","Duel//","//Teams","Duel/Individuals/Teams,Individuals","Duel//","Duel//"};
            for(int i=0;i<games.Length;i++)Check(string.Join("/",new[]{2,3,4}.Select(n=>string.Join(",",GameModeCatalog.Modes(games[i],n))))==expected[i],"matrix "+games[i]);
            Check(GameModeCatalog.Modes("unknown",4).Count==0&&GameModeCatalog.Modes(null,2).Count==0&&GameModeCatalog.Modes("hez2",5).Count==0,"invalid catalog input");
            Check(!GameModeCatalog.HasEngine("ronda",3,TableMode.Individuals)&&GameModeCatalog.HasEngine("ronda",4,TableMode.Teams)&&!GameModeCatalog.HasEngine("parchisi",4,TableMode.Teams),"engine availability distinct from documented mode");
        });
        Test("Lobby opens empty, selection does not start, and capacity changes preserve people",()=>{
            var lobby=Lobby();Check(lobby.Game==null&&lobby.Seats.OccupiedCount==0&&Enumerable.Range(0,4).All(lobby.OpenCorner),"not an empty four-corner lobby");
            Check(!lobby.Select("P2","chess")&&lobby.Select("P1","parchisi")&&!lobby.Playing,"selection authority/start");
            Check(lobby.Seats.TakeOpenSeat("P1",1,true,0)&&lobby.Seats.TakeOpenSeat("P2",3,true,0)&&lobby.Select("P1","chess"),"setup");
            Check(lobby.Seats.OccupiedCount==2&&!lobby.OpenCorner(1)&&lobby.OpenCorner(2),"selection silently removed occupants or left third chair open");
        });
        Test("Lobby requires individual consent and rejects double start or post-start mode changes",()=>{
            var lobby=Lobby("P1","P2","P3","P4");lobby.Select("P1","parchisi");var choice=lobby.Choose("P1",TableMode.Teams,0);
            Check(choice!=null&&!lobby.Accept("P5",choice,0)&&!lobby.Start("P1",choice,0),"missing consent");
            foreach(var id in choice.Players)Check(lobby.Accept(id,choice,0),"consent");
            Check(!lobby.Start("P2",choice,0)&&lobby.Start("P1",choice,0)&&!lobby.Start("P1",choice,0)&&!lobby.Select("P1","hez2"),"authority or duplicate start");
            Check(choice.Corners.SequenceEqual(new[]{0,1,2,3}),"four corners");
        });
        Test("Lobby invalidates accepted proposals after leave, selection, disconnect or presence removal",()=>{
            var lobby=Lobby("P1",null,"P2");lobby.Select("P1","ronda");var old=lobby.Choose("P1",TableMode.Duel,0);lobby.Accept("P1",old,0);lobby.Accept("P2",old,0);
            lobby.Seats.Leave("P2",0);Check(!lobby.Start("P1",old,0),"stale leave accepted");
            lobby.Seats.TakeOpenSeat("P2",2,true,1);old=lobby.Choose("P1",TableMode.Duel,1);lobby.Select("P1","hez2");Check(!lobby.Accept("P1",old,1),"stale game accepted");
            lobby.Seats.Disconnect("P2",2);Check(lobby.Choose("P1",TableMode.Duel,2)==null,"disconnected participant starts");lobby.Seats.Reconnect("P2",3);
            old=lobby.Choose("P1",TableMode.Duel,3);lobby.Seats.Provision(new[]{"P1"},new string[0]);Check(!lobby.Accept("P2",old,4),"absent participant accepts");
        });
        Test("Lobby waits for pending invitations and preserves diagonal identity mapping",()=>{
            var lobby=Lobby("P2",null,null,"P1");lobby.Select("P1","parchisi");int invite=lobby.Seats.Invite("P1","P3",1,0);
            Check(invite>0&&lobby.Choose("P1",TableMode.Duel,0)==null,"pending chair erased at start");lobby.Seats.Cancel("P1",invite,1);
            var choice=lobby.Choose("P1",TableMode.Duel,1);Check(choice.Players.SequenceEqual(new[]{"P2","P1"})&&choice.Corners.SequenceEqual(new[]{0,2}),"diagonal compaction changed identity");
            Check(lobby.Seats.SeatOf("P1")==3,"view mapping mutated seat identity");
        });
        Test("Lobby rejects impossible game counts and allows documented three-player preview without a fake engine",()=>{
            var lobby=Lobby("P1","P2","P3");lobby.Select("P1","chess");Check(lobby.Choose("P1",TableMode.Individuals,0)==null,"three-player chess");
            lobby.Select("P1","touti");Check(lobby.Choose("P1",TableMode.Teams,0)==null,"three-player Touti");
            lobby.Select("P1","ronda");var choice=lobby.Choose("P1",TableMode.Individuals,0);Check(choice!=null&&!GameModeCatalog.HasEngine(choice.Game,3,choice.Mode),"Ronda3 engine overclaim");
        });
        Test("Practice local identity can own seat one or three without exposing another private hand",()=>{
            foreach(int players in new[]{2,4})
            {
                int local=players-1;var session=new RondaPracticeSession(17,firstDealer:local-1,playerCount:players,localSeat:local);
                var other=new RondaPracticeSession(17,firstDealer:local-1,playerCount:players);
                Check(session.PlayerView.OwnHand.Count==3&&!session.PlayerView.OwnHand.Intersect(other.PlayerView.OwnHand).Any(),"private mapping");
                Check(session.PlayComputer()==null&&session.Play(session.PlayerView.OwnHand[0]).Accepted,"local actor/turn mapping");
                while(session.PublicView.TurnSeat!=local)Check(session.PlayComputer()?.Accepted==true,"other bot mapping");
            }
        });
        Test("Observer-owned room has only a public projection while all computer seats advance",()=>{
            var session=new RondaPracticeSession(17,firstDealer:1,localSeat:-1);
            Check(session.PlayerView.OwnHand.Count==0&&session.PlayComputer()?.Accepted==true&&session.PublicView.Revision==1,"observer sees hand or blocks table");
        });
    }
    private static void RoomAuthorityCases()
    {
        Test("Compact person menu: membership before staff promotion; consent and revocation",()=>{
            var room=new RoomAuthority("O");
            Check(room.InviteFromProfile("O","M",RoomRank.Admin,0)==0&&room.InviteFromProfile("O","M",RoomRank.SuperAdmin,0)==0,"visitor must accept membership first");
            int member=room.InviteFromProfile("O","M",RoomRank.Member,1);
            Check(member>0&&room.RankOf("M")==RoomRank.Visitor&&!room.MayTakeMic("M"),"pending membership grants nothing");
            Check(room.Respond("M",member,true,2)&&room.MayTakeMic("M"),"member accepted");
            int admin=room.InviteFromProfile("O","M",RoomRank.Admin,3);
            Check(admin>0&&room.RankOf("M")==RoomRank.Member&&room.Respond("M",admin,false,4)&&room.RankOf("M")==RoomRank.Member,"decline leaves rank unchanged");
            admin=room.InviteFromProfile("O","M",RoomRank.Admin,5);
            Check(room.Respond("M",admin,true,6)&&room.RankOf("M")==RoomRank.Admin,"admin accepts");
            int super=room.InviteFromProfile("O","M",RoomRank.SuperAdmin,7);
            Check(super>0&&room.RankOf("M")==RoomRank.Admin&&room.Respond("M",super,true,8)&&room.RankOf("M")==RoomRank.SuperAdmin,"super accepts");
            Check(room.Remove("O","M",9)&&room.RankOf("M")==RoomRank.Member&&room.MayTakeMic("M"),"revoke staff retains membership");
            Check(room.Remove("O","M",10)&&room.RankOf("M")==RoomRank.Visitor&&!room.MayTakeMic("M"),"revoke membership removes privilege");
            Check(room.InviteFromProfile("M","O",RoomRank.Member,11)==0&&!room.Remove("M","O",11),"owner protected");
        });
        Test("Room ranks: owner protected, staff hierarchy and no admin role grants",()=>{
            var room=new RoomAuthority("O");int id=room.Invite("O","S",RoomRank.SuperAdmin,0);
            Check(id>0&&room.Respond("S",id,true,1),"super grant");
            id=room.Invite("S","A",RoomRank.Admin,2);Check(id>0&&room.Respond("A",id,true,3),"admin grant");
            Check(!room.CanModerate("S","O")&&!room.CanModerate("A","S")&&!room.CanModerate("A","A")&&room.CanModerate("A","V"),"hierarchy");
            Check(room.Invite("A","V",RoomRank.Member,4)==0&&room.Invite("S","V",RoomRank.SuperAdmin,4)==0,"grant escalation");
            Check(!room.Remove("S","O",4)&&room.Remove("S","A",4)&&!room.Staff("A"),"revoke");
        });
        Test("Room role capacity is first accepted, not first invited; expired stays terminal",()=>{
            var room=new RoomAuthority("O",admins:1,supers:1,roleLifetime:180);
            int a=room.Invite("O","A",RoomRank.SuperAdmin,0),b=room.Invite("O","B",RoomRank.SuperAdmin,0);
            Check(a>0&&b>0&&room.Respond("B",b,true,10)&&!room.Respond("A",a,true,10)&&room.Count(RoomRank.SuperAdmin)==1,"capacity race");
            Check(room.Remove("O","B",11)&&!room.Respond("A",a,true,12),"terminal invite revived");
            int c=room.Invite("O","A",RoomRank.Admin,20);Check(!room.Respond("A",c,true,200),"expiry boundary");
        });
        Test("Room role consent validates recipient, revoke invalidates issuer, membership survives promotion",()=>{
            var room=new RoomAuthority("O");int m=room.Invite("O","A",RoomRank.Member,0);
            Check(!room.Respond("B",m,true,0)&&room.Respond("A",m,true,1)&&!room.Respond("A",m,true,2),"recipient/replay");
            int a=room.Invite("O","A",RoomRank.SuperAdmin,3);Check(room.Respond("A",a,true,4),"promotion");
            int b=room.Invite("A","B",RoomRank.Admin,5);Check(b>0&&room.Remove("O","A",6)&&room.RankOf("A")==RoomRank.Member&&!room.Respond("B",b,true,7),"issuer revoked");
            Check(room.Remove("O","A",8)&&!room.MayTakeMic("A"),"membership removal");
        });
        Test("Registered room membership snapshot excludes pending invitations and removed visitors",()=>{
            var room=new RoomAuthority("O");
            int pending=room.Invite("O","V",RoomRank.Member,0);
            int member=room.Invite("O","M",RoomRank.Member,0);
            Check(pending>0&&member>0&&room.Respond("M",member,true,1),"member consent");
            int admin=room.Invite("O","A",RoomRank.Admin,2);
            Check(admin>0&&room.Respond("A",admin,true,3),"admin consent");
            Check(room.MemberIds().SequenceEqual(new[]{"O","A","M"}),"registered roster excludes pending visitor");
            int promote=room.Invite("O","M",RoomRank.SuperAdmin,4);
            Check(promote>0&&room.Respond("M",promote,true,5)&&room.MemberIds().SequenceEqual(new[]{"O","M","A"}),"no duplicate after promotion");
            Check(room.Remove("O","A",6)&&room.Remove("O","M",7)&&room.MemberIds().SequenceEqual(new[]{"O","M"}),"role removal preserves underlying accepted membership only");
            Check(room.Remove("O","M",8)&&room.MemberIds().SequenceEqual(new[]{"O"}),"membership removed");
        });
        Test("Room capacity snapshot excludes owner and pending offers; competing offers do not revive",()=>{
            var room=new RoomAuthority("O",admins:1,supers:1,roleLifetime:300);
            int a=room.Invite("O","A",RoomRank.Admin,10),b=room.Invite("O","B",RoomRank.Admin,10);
            Check(a>0&&b>0&&room.Remaining(RoomRank.Admin)==1&&room.Remaining(RoomRank.SuperAdmin)==1,"pending does not reserve staff capacity");
            Check(room.Respond("B",b,true,12)&&room.Remaining(RoomRank.Admin)==0&&!room.Respond("A",a,true,13),"capacity claim");
            Check(room.Remove("O","B",14)&&room.Remaining(RoomRank.Admin)==1&&!room.Respond("A",a,true,15),"terminal offers never revive");
            Check(room.Invite("O","computer-1",RoomRank.Admin,16)==0&&room.Invite("O","O",RoomRank.Admin,16)==0,"protected targets");
        });
        Test("Room audit records terminal expiry and cancellation once, bounded and historical actor rank",()=>{
            var room=new RoomAuthority("O",roleLifetime:180);
            int a=room.Invite("O","A",RoomRank.Member,0);Check(a>0,"create offer");
            room.Tick(180);room.Tick(181);
            Check(room.AuditEntries.Count(e=>e.Action=="expire:Member"&&e.Target=="A")==1,"expiry exactly once");
            int b=room.Invite("O","B",RoomRank.SuperAdmin,182);Check(room.Respond("B",b,true,183),"appoint staff");
            int c=room.Invite("B","C",RoomRank.Admin,184);Check(c>0,"delegated offer");
            room.CancelFor("C",185);room.CancelFor("C",186);Check(!room.Respond("C",c,true,187),"cancel terminal");
            Check(room.AuditEntries.Count(e=>e.Action=="cancel:Admin"&&e.Target=="C")==1,"cancel once");
            Check(room.Remove("O","B",188)&&room.AuditEntries.Any(e=>e.Actor=="B"&&e.ActorRank==RoomRank.SuperAdmin&&e.Action=="invite:Admin"),"historical rank retained");
            for(int i=0;i<250;i++)room.Record("O","X","test",200+i);
            Check(room.AuditEntries.Count==200&&room.AuditEntries[0].At==250&&room.AuditEntries[199].At==449,"bounded oldest eviction");
        });
        Test("Room authority isolated between rooms and invalid role rejected",()=>{
            var a=new RoomAuthority("O",admins:0,supers:0);var b=new RoomAuthority("O");
            Check(a.Invite("O","M",RoomRank.Admin,0)==0&&a.Invite("O","M",(RoomRank)99,0)==0,"invalid/disabled role");
            int id=b.Invite("O","M",RoomRank.Member,0);Check(b.Respond("M",id,true,1)&&a.RankOf("M")==RoomRank.Visitor,"room isolation");
            Check(a.AuditEntries.Count==0&&b.AuditEntries.Count==2,"audit isolation");
        });
        Test("Voice invitations do not reserve, do not expire, first acceptance wins even locked",()=>{
            var mic=new SeatRoster("O",10,voice:true);mic.Provision(new[]{"O","A","B","M"},new[]{"M"},new[]{"A"});
            Check(mic.SetLocked("A",0,true,0)&&!mic.TakeOpenSeat("M",0,true,0)&&!mic.TakeOpenSeat("B",1,true,0),"lock or visitor self grant");
            int a=mic.Invite("O","B",0,0),b=mic.Invite("A","M",0,0);
            Check(a>0&&b>0&&mic.Invite("M","O",1,0)==0,"invite authorization");
            Check(mic.Respond("M",b,true,900000)&&!mic.Respond("B",a,true,900000)&&mic.SeatOf("M")==0,"voice claim race");
            Check(mic.Leave("M",900001)&&!mic.Respond("B",a,true,900002),"old invite revived");
        });
        Test("Voice direct claim cancels competitors, presence and sender rank checked",()=>{
            var mic=new SeatRoster("O",10,voice:true);mic.Provision(new[]{"O","A","B","M"},new[]{"M"},new[]{"A"});
            int a=mic.Invite("A","B",0,0);Check(a>0&&mic.TakeOpenSeat("M",0,true,1)&&!mic.Respond("B",a,true,2),"direct claim");
            a=mic.Invite("A","B",1,3);mic.Provision(new[]{"O","A","B","M"},new[]{"M"});Check(!mic.Respond("B",a,true,4),"revoked staff");
            a=mic.Invite("O","B",1,5);mic.Provision(new[]{"O","A","M"},new[]{"M"});Check(!mic.Respond("B",a,true,6),"absent target");
        });
        Test("Delegated table control preserves player consent and current staff permission",()=>{
            var lobby=new TableLobby("O",new[]{"A",null,"B"});lobby.Seats.Provision(new[]{"O","A","B"},new string[0],new[]{"A"});
            Check(lobby.Select("A","chess"),"admin select");var choice=lobby.Choose("A",TableMode.Duel,0);
            Check(choice!=null&&!lobby.Start("A",choice,0)&&lobby.Accept("A",choice,0)&&lobby.Accept("B",choice,0),"consent");
            lobby.Seats.Provision(new[]{"O","A","B"},new string[0]);Check(!lobby.Start("A",choice,1)&&lobby.Start("O",choice,1),"revoked start");
        });
    }
    private static void RoomMentionCases()
    {
        Test("structured mention targets stable identity without quoting",()=>{
            var log=new RoomChatLog();var ids=new[]{"A","B","C"};
            Check(log.TrySendMention("A","hello","B","Same name",0,ids,out var first)==RoomChatResult.Sent,"send");
            Check(first.MentionTarget=="B"&&first.MentionName=="Same name"&&first.Text=="hello"&&first.ReplyId==0&&first.Mentions.SequenceEqual(new[]{"B"}),"identity snapshot");
            Check(log.TrySendMention("A","hello","B","Renamed",1000,ids,out _)==RoomChatResult.Duplicate,"duplicate uses stable id");
            Check(log.TrySendMention("A","hello","C","Same name",1000,ids,out var second)==RoomChatResult.Sent&&second.MentionTarget=="C","same name distinct ids");
            Check(log.TrySendMention("A","hi","X","Missing",2000,ids,out _)==RoomChatResult.MentionUnavailable,"absent target");
            Check(log.TrySendMention("A","hi","A","Self",2000,ids,out _)==RoomChatResult.MentionUnavailable,"no self mention");
            Check(log.TrySendMention("A","@B hello",null,null,2000,ids,out var plain)==RoomChatResult.Sent&&plain.MentionTarget==null&&plain.Mentions.Count==0,"typed at text is literal");
            Check(log.TrySendMention("A",new string('a',299),"B","Name",3000,ids,out _)==RoomChatResult.TooLong,"combined limit");
            Check(log.TrySendMention("A"," ","B","Name",3000,ids,out _)==RoomChatResult.Empty,"no empty message");
        });
    }
    private static void RoomChatCases()
    {
        Test("Room chat validates presence, size, rate and duplicate",()=>{
            var log=new RoomChatLog();var ids=new[]{"A","B"};
            Check(log.TrySend("X","hi",0,0,ids,out _)==RoomChatResult.NotAllowed,"absent");
            Check(log.TrySend("A","  ",0,0,ids,out _)==RoomChatResult.Empty,"empty");
            Check(log.TrySend("A",new string('x',301),0,0,ids,out _)==RoomChatResult.TooLong,"length");
            Check(log.TrySend("A"," hi ",0,0,ids,out var first)==RoomChatResult.Sent&&first.Text=="hi","trim");
            Check(log.TrySend("A","different",0,749,ids,out _)==RoomChatResult.TooFast,"interval");
            Check(log.TrySend("A","HI",0,750,ids,out _)==RoomChatResult.Duplicate,"duplicate");
            Check(log.TrySend("A","HI",0,5000,ids,out _)==RoomChatResult.Sent,"expiry");
        });
        Test("Room chat reply snapshots, exact mentions and room isolation",()=>{
            var a=new RoomChatLog();var b=new RoomChatLog();var ids=new[]{"A","B","Demo-01"};
            Check(a.TrySend("A","hello",0,0,ids,out var first)==RoomChatResult.Sent,"first");
            Check(b.TrySend("B","reply",first.Id,0,ids,out _)==RoomChatResult.ReplyUnavailable,"other room");
            Check(a.TrySend("B","@A @A @Demo-01 @Missing @B email@A",first.Id,0,ids,out var reply)==RoomChatResult.Sent,"reply");
            Check(reply.ReplyText=="hello"&&reply.ReplyAuthor=="A"&&reply.Mentions.SequenceEqual(new[]{"A","Demo-01"}),"snapshot and mentions");
            for(int i=0;i<60;i++)Check(a.TrySend("A","message "+i,0,1000L*(i+1),ids,out _)==RoomChatResult.Sent,"bounded append");
            Check(a.Messages.Count==60&&a.Find(first.Id)==null&&reply.ReplyText=="hello","eviction");
            Check(a.TrySend("B","stale",first.Id,90000,ids,out _)==RoomChatResult.ReplyUnavailable,"stale reply");
        });
    }
    public static int Main()
    {
        MainCases();PracticeCases();SeatCases();LobbyCases();RoomAuthorityCases(); RoomChatCases(); RoomMentionCases(); Test("500 complete deterministic rounds conserve cards and replay", ReplayRounds);
        Console.WriteLine("RESULT passed=" + passed.Count + " failed=" + failures);
        return failures == 0 ? 0 : 1;
    }
}
