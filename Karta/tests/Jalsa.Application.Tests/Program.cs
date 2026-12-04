using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Jalsa.Application.Matches;
using Jalsa.Rules.Cards;
using Jalsa.Rules.Ronda;

internal static partial class Program
{
    private sealed class Access : IMatchAccessPolicy
    {
        public bool Revoked;
        public bool CanAccess(string match,string actor)=>!Revoked&&(match=="match-1"||match=="match-2")&&(actor=="A"||actor=="B"||actor=="C"||actor=="D"||actor=="observer");
    }
    private static int passed,failed;
    private static void Check(bool value,string message="assertion") { if(!value)throw new Exception(message); }
    private static void Test(string name,Action body){try{body();passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine("FAIL "+name+": "+e.Message);}}
    private static void Throws<T>(Action action) where T:Exception {try{action();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
    private static SpanishCard C(int rank,int suit=0)=>SpanishCard.From((SpanishSuit)suit,rank);
    private static SpanishCard[] Deck(int players=2)
    {
        var prefix=Enumerable.Range(0,players).SelectMany(s=>new[]{C(1,s),C(3,s),C(5,s)}).ToList();
        prefix.AddRange(new[]{C(2),C(4),C(7),C(12)});
        return prefix.Concat(SpanishCard.Deck().Where(c=>!prefix.Contains(c))).ToArray();
    }
    private static InMemoryRondaMatch Match(Access access=null,string[] seats=null)=>new InMemoryRondaMatch("match-1",Deck(seats?.Length??2),seats??new[]{"A","B"},0,access??new Access());
    private static RondaView View(InMemoryRondaMatch m,string actor="B"){Check(m.TryRead(actor,out var v),"read denied");return v;}
    private static PlayCardRequest Request(InMemoryRondaMatch m,string actor="B",string id="move-1")
    {var v=View(m,actor);return new PlayCardRequest(1,m.MatchId,id,RondaRules.Version,v.Revision,v.OwnHand[0].Id);}
    private static int Main()
    {
        Test("private player projections and public observer",()=>{var m=Match();var a=View(m,"A");var b=View(m);var o=View(m,"observer");Check(a.OwnHand.Count==3&&b.OwnHand.Count==3&&!a.OwnHand.Intersect(b.OwnHand).Any());Check(o.OwnHand.Count==0&&o.HandCounts.Count==2);});
        Test("unknown actor gets neither snapshot nor revision",()=>{var m=Match();Check(!m.TryRead("unknown",out var v)&&v==null);var r=m.Play("unknown",Request(m));Check(r.Status==CommandStatus.Forbidden&&r.Revision==null);});
        Test("authorized observer cannot play",()=>{var m=Match();Check(m.Play("observer",Request(m)).Status==CommandStatus.NotSeated&&View(m).Revision==0);});
        Test("trusted actor map governs turn",()=>{var m=Match();var r=m.Play("A",Request(m));Check(r.RuleRejection==PlayRejection.WrongTurn&&View(m).Revision==0);});
        Test("mapped actor plays exactly one owned card",()=>{var m=Match();var r=m.Play("B",Request(m));Check(r.Status==CommandStatus.Applied&&r.Revision==1&&View(m).OwnHand.Count==2);});
        Test("cannot play another player's card",()=>{var m=Match();var v=View(m,"A");var r=m.Play("B",new PlayCardRequest(1,m.MatchId,"other-hand",RondaRules.Version,0,v.OwnHand[0].Id));Check(r.RuleRejection==PlayRejection.CardNotOwned&&View(m).Revision==0);});
        Test("stale revision cannot mutate state",()=>{var m=Match();var q=Request(m);var r=m.Play("B",new PlayCardRequest(1,m.MatchId,q.CommandId,q.RulesetVersion,5,q.CardId));Check(r.RuleRejection==PlayRejection.StaleRevision&&View(m).Revision==0);});
        Test("retry after later move returns original revision",()=>{var m=Match();var q=Request(m);Check(m.Play("B",q).Revision==1);Check(m.Play("A",Request(m,"A","later")).Revision==2);var r=m.Play("B",q);Check(r.Status==CommandStatus.Applied&&r.Revision==1&&View(m).Revision==2);});
        Test("same command ID different payload conflicts",()=>{var m=Match();var q=Request(m);m.Play("B",q);var r=m.Play("B",new PlayCardRequest(1,m.MatchId,q.CommandId,q.RulesetVersion,1,q.CardId));Check(r.RuleRejection==PlayRejection.RequestConflict&&View(m).Revision==1);});
        Test("same command ID scoped to distinct actors",()=>{var m=Match();m.Play("B",Request(m));var r=m.Play("A",Request(m,"A"));Check(r.Status==CommandStatus.Applied&&r.Revision==2);});
        Test("protocol and match mismatch rejected before mutation",()=>{var m=Match();var q=Request(m);Check(m.Play("B",new PlayCardRequest(2,m.MatchId,"x",q.RulesetVersion,0,q.CardId)).Status==CommandStatus.WrongProtocol);Check(m.Play("B",new PlayCardRequest(1,"other","x",q.RulesetVersion,0,q.CardId)).Status==CommandStatus.WrongMatch&&View(m).Revision==0);});
        Test("ruleset mismatch remains explicit",()=>{var m=Match();var q=Request(m);Check(m.Play("B",new PlayCardRequest(1,m.MatchId,"x","unsupported",0,q.CardId)).RuleRejection==PlayRejection.WrongRuleset);});
        Test("malformed bounded request rejected",()=>{var m=Match();var q=Request(m);Check(m.Play("B",null).Status==CommandStatus.InvalidRequest);foreach(var id in new[]{"",new string('x',65),"space id"})Check(m.Play("B",new PlayCardRequest(1,m.MatchId,id,q.RulesetVersion,0,q.CardId)).Status==CommandStatus.InvalidRequest);foreach(int card in new[]{-1,40,int.MaxValue})Check(m.Play("B",new PlayCardRequest(1,m.MatchId,"x",q.RulesetVersion,0,card)).Status==CommandStatus.InvalidRequest);Check(View(m).Revision==0);});
        Test("revocation checked before retry/read",()=>{var policy=new Access();var m=Match(policy);var q=Request(m);m.Play("B",q);policy.Revoked=true;Check(m.Play("B",q).Status==CommandStatus.Forbidden&&!m.TryRead("B",out _));policy.Revoked=false;Check(View(m).Revision==1);});
        Test("four-seat identity mapping and observer privacy",()=>{var m=Match(seats:new[]{"A","B","C","D"});var cards=new List<SpanishCard>();foreach(var a in new[]{"A","B","C","D"})cards.AddRange(View(m,a).OwnHand);Check(cards.Count==12&&cards.Distinct().Count()==12&&View(m,"observer").OwnHand.Count==0);Check(m.Play("B",Request(m)).Status==CommandStatus.Applied);});
        Test("input roster copy cannot change seat mapping",()=>{var seats=new[]{"A","B"};var m=Match(seats:seats);seats[1]="observer";Check(m.Play("B",Request(m)).Status==CommandStatus.Applied&&m.Play("observer",Request(m,"A")).Status==CommandStatus.NotSeated);});
        Test("invalid trusted construction rejected",()=>{Throws<ArgumentException>(()=>Match(seats:new[]{"A","A"}));Throws<ArgumentException>(()=>new InMemoryRondaMatch("m",Deck(),new[]{"A","B","C"},0,new Access()));Throws<ArgumentNullException>(()=>new InMemoryRondaMatch("m",Deck(),new[]{"A","B"},0,null));Throws<ArgumentException>(()=>new InMemoryRondaMatch("m",new SpanishCard[40],new[]{"A","B"},0,new Access()));});
        Test("immutable snapshots do not change after move",()=>{var m=Match();var old=View(m);Throws<NotSupportedException>(()=>((IList<SpanishCard>)old.OwnHand).Add(C(7)));m.Play("B",Request(m));Check(old.Revision==0&&old.OwnHand.Count==3&&View(m).OwnHand.Count==2);});
        Test("concurrent duplicate commands apply once",()=>{var m=Match();var q=Request(m);var result=new CommandOutcome[32];Parallel.For(0,result.Length,i=>result[i]=m.Play("B",q));Check(result.All(r=>r.Status==CommandStatus.Applied&&r.Revision==1)&&View(m).Revision==1);});
        Test("concurrent competing commands share one revision",()=>{var m=Match();var q=Request(m);var result=new CommandOutcome[32];Parallel.For(0,result.Length,i=>result[i]=m.Play("B",new PlayCardRequest(1,m.MatchId,"move-"+i,q.RulesetVersion,0,q.CardId)));Check(result.Count(r=>r.Status==CommandStatus.Applied)==1&&result.Count(r=>r.RuleRejection==PlayRejection.StaleRevision)==31&&View(m).Revision==1);});
        Test("command IDs are isolated across distinct matches",()=>{var one=Match();var two=new InMemoryRondaMatch("match-2",Deck(),new[]{"A","B"},0,new Access());Check(one.Play("B",Request(one)).Revision==1&&two.Play("B",Request(two)).Revision==1);});
        Test("complete finite round through application boundary",()=>{var m=Match();int n=0;while(!View(m).RoundComplete&&View(m).WinnerTeam<0){var v=View(m);var actor=v.TurnSeat==0?"A":"B";Check(m.Play(actor,Request(m,actor,"turn-"+n)).Status==CommandStatus.Applied);Check(++n<=36);}Check(n>0&&View(m,"observer").OwnHand.Count==0);var end=View(m);var rejected=m.Play("B",new PlayCardRequest(1,m.MatchId,"after-close",RondaRules.Version,end.Revision,0));Check(rejected.RuleRejection==PlayRejection.RoundClosed&&View(m).Revision==end.Revision);Console.WriteLine("DETAIL application-round moves="+n);});
        Test("transport DTO excludes client authority fields",()=>{var fields=typeof(PlayCardRequest).GetProperties().Select(p=>p.Name).ToArray();Check(!fields.Any(p=>new[]{"ActorId","Seat","Deck","Score","Winner"}.Contains(p))&&fields.Length==6);});
        RecoveryTests();
        Console.WriteLine("RESULT passed="+passed+" failed="+failed);return failed==0?0:1;
    }
}
