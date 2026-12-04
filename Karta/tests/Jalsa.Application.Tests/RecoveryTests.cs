using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Jalsa.Application.Matches;
using Jalsa.Rules.Cards;
using Jalsa.Rules.Ronda;

internal static partial class Program
{
    // Contract test double only: survives coordinator replacement, NOT process restart/disk loss.
    private sealed class Store:IRondaMatchStore
    {
        private readonly object gate=new object();
        public StoredRondaMatch State;
        public bool FailBefore,FailAfter;public int Conflicts,Attempts,Reads;
        public Store(int players=2){State=new StoredRondaMatch("match-1",RondaRules.Version,0,Deck(players),new[]{"A","B","C","D"}.Take(players),Array.Empty<RecordedPlay>());}
        public StoredRondaMatch Load(string id){lock(gate){Reads++;return id==State.MatchId?State:null;}}
        public bool TryCommit(int expected,StoredRondaMatch next)
        {
            lock(gate)
            {
                Attempts++;
                if(FailBefore){FailBefore=false;throw new InvalidOperationException("simulated before commit");}
                if(Conflicts>0){Conflicts--;return false;}
                if(State.Generation!=expected)return false;
                Check(next.MatchId==State.MatchId&&next.Generation==expected+1,"store contract");
                Check(next.Plays.Take(expected).SequenceEqual(State.Plays),"immutable accepted prefix");
                State=next;
                if(FailAfter){FailAfter=false;throw new InvalidOperationException("simulated response loss after commit");}
                return true;
            }
        }
    }
    private sealed class CurrentAccess:IMatchAccessPolicy
    {
        public string Denied;
        public bool CanAccess(string match,string actor)=>match=="match-1"&&actor!=Denied&&new[]{"A","B","C","D","observer"}.Contains(actor);
    }
    private static RecoverableRondaMatch Recover(Store store,IMatchAccessPolicy policy=null)=>new RecoverableRondaMatch("match-1",store,policy??new CurrentAccess());
    private static RondaView RView(RecoverableRondaMatch match,string actor="B"){Check(match.TryRead(actor,out var view));return view;}
    private static PlayCardRequest RRequest(RecoverableRondaMatch match,string actor="B",string id="move-1")
    {var view=RView(match,actor);return new PlayCardRequest(1,"match-1",id,RondaRules.Version,view.Revision,view.OwnHand[0].Id);}
    private static void RecoveryTests()
    {
        Test("recovery accepted move and outbox commit together",()=>{var s=new Store();var m=Recover(s);Check(m.Play("B",RRequest(m)).Status==StoredCommandStatus.Committed);Check(s.State.Generation==1&&s.State.Outbox.Count==1&&s.State.Outbox[0].Revision==1&&RView(Recover(s)).Revision==1);});
        Test("recovery response loss retry returns original committed result",()=>{var s=new Store{FailAfter=true};var m=Recover(s);var q=RRequest(m);Throws<InvalidOperationException>(()=>m.Play("B",q));Check(s.State.Generation==1);var next=Recover(s);var a=RRequest(next,"A","next");Check(next.Play("A",a).Command.Revision==2);var retry=Recover(s).Play("B",q);Check(retry.Status==StoredCommandStatus.Committed&&retry.Command.Revision==1&&s.State.Generation==2&&s.State.Outbox.Count==2);});
        Test("recovery failure before commit exposes no speculative move",()=>{var s=new Store{FailBefore=true};var m=Recover(s);var q=RRequest(m);Throws<InvalidOperationException>(()=>m.Play("B",q));Check(s.State.Generation==0&&s.State.Outbox.Count==0&&RView(Recover(s)).Revision==0);Check(Recover(s).Play("B",q).Command.Revision==1);});
        Test("recovery conflicting retry cannot replace committed payload",()=>{var s=new Store();var m=Recover(s);var q=RRequest(m);m.Play("B",q);var changed=new PlayCardRequest(1,"match-1",q.CommandId,q.RulesetVersion,q.ExpectedRevision,(q.CardId+1)%40);var r=Recover(s).Play("B",changed);Check(r.Status==StoredCommandStatus.Rejected&&r.Command.RuleRejection==PlayRejection.RequestConflict&&s.State.Generation==1);});
        Test("recovery parallel coordinators deduplicate one command",()=>{var s=new Store();var q=RRequest(Recover(s));var results=new StoredCommandOutcome[32];Parallel.For(0,32,i=>results[i]=Recover(s).Play("B",q));Check(results.All(r=>r.Status==StoredCommandStatus.Committed&&r.Command.Revision==1)&&s.State.Generation==1&&s.State.Outbox.Count==1);});
        Test("recovery parallel distinct commands preserve one revision",()=>{var s=new Store();var q=RRequest(Recover(s));var results=new StoredCommandOutcome[32];Parallel.For(0,32,i=>results[i]=Recover(s).Play("B",new PlayCardRequest(1,"match-1","race-"+i,q.RulesetVersion,0,q.CardId)));Check(results.Count(r=>r.Status==StoredCommandStatus.Committed)==1&&results.Count(r=>r.Command?.RuleRejection==PlayRejection.StaleRevision)==31&&s.State.Generation==1);});
        Test("recovery retry budget is bounded without speculative success",()=>{var s=new Store{Conflicts=3};var m=Recover(s);var q=RRequest(m);Check(m.Play("B",q).Status==StoredCommandStatus.RetryLater&&s.Attempts==3&&s.State.Generation==0);Check(m.Play("B",q).Status==StoredCommandStatus.Committed&&s.State.Generation==1);});
        Test("recovery revoked actor denied before storage or retry",()=>{var s=new Store();var policy=new CurrentAccess();var m=Recover(s,policy);var q=RRequest(m);m.Play("B",q);policy.Denied="B";int before=s.Reads;Check(m.Play("B",q).Status==StoredCommandStatus.Unavailable&&!m.TryRead("B",out var hidden)&&hidden==null&&s.Reads==before);Check(RView(Recover(s,policy),"A").Revision==1);});
        Test("recovery current observer projection never includes a hand",()=>{var s=new Store(4);var m=Recover(s);m.Play("B",RRequest(m));var next=Recover(s);Check(RView(next,"observer").OwnHand.Count==0&&RView(next,"A").OwnHand.Count==3&&RView(next,"B").OwnHand.Count==2);Check(next.Play("observer",RRequest(next,"A")).Command.Status==CommandStatus.NotSeated);});
        Test("recovery corrupt revision and repeated history fail closed",()=>{var s=new Store();var m=Recover(s);m.Play("B",RRequest(m));var original=s.State;foreach(var history in new[]{new[]{new RecordedPlay("B",original.Plays[0].Request,2)},new[]{original.Plays[0],original.Plays[0]}}){s.State=new StoredRondaMatch("match-1",RondaRules.Version,0,Deck(),new[]{"A","B"},history);Throws<InvalidOperationException>(()=>Recover(s).TryRead("observer",out _));}});
        Test("recovery unknown ruleset and wrong stored request identity fail closed",()=>{var s=new Store();s.State=new StoredRondaMatch("match-1","future",0,Deck(),new[]{"A","B"},Array.Empty<RecordedPlay>());Throws<InvalidOperationException>(()=>Recover(s).TryRead("B",out _));var q=new PlayCardRequest(1,"other","x",RondaRules.Version,0,0);s.State=new StoredRondaMatch("match-1",RondaRules.Version,0,Deck(),new[]{"A","B"},new[]{new RecordedPlay("B",q,1)});Throws<InvalidOperationException>(()=>Recover(s).TryRead("B",out _));});
        Test("recovery unknown schema is rejected before projection",()=>{var s=new Store();s.State=new StoredRondaMatch("match-1",RondaRules.Version,0,Deck(),new[]{"A","B"},Array.Empty<RecordedPlay>(),2);Throws<InvalidOperationException>(()=>Recover(s).TryRead("observer",out _));});
        Test("recovery immutable storage copies and finite history bound",()=>{var deck=Deck();var actors=new[]{"A","B"};var list=new List<RecordedPlay>();var state=new StoredRondaMatch("match-1",RondaRules.Version,0,deck,actors,list);actors[1]="observer";deck[0]=deck[1];Check(state.Actors[1]=="B"&&state.PreparedDeck[0].Id!=state.PreparedDeck[1].Id);Throws<NotSupportedException>(()=>((IList<string>)state.Actors)[0]="other");var q=new PlayCardRequest(1,"match-1","x",RondaRules.Version,0,0);Throws<ArgumentException>(()=>new StoredRondaMatch("match-1",RondaRules.Version,0,Deck(),actors,Enumerable.Repeat(new RecordedPlay("B",q,1),37)));});
        Test("recovery public outbox contains only invalidation identity",()=>{Check(typeof(MatchChanged).GetProperties().Select(p=>p.Name).OrderBy(x=>x).SequenceEqual(new[]{"EventId","MatchId","Revision"}));var s=new Store();var m=Recover(s);m.Play("B",RRequest(m));Check(s.State.Outbox[0].EventId=="match-1:1");});
        Test("recovery full round survives coordinator replacement every move",()=>{var s=new Store();int moves=0;while(!RView(Recover(s),"observer").RoundComplete){var m=Recover(s);var v=RView(m,"observer");var actor=v.TurnSeat==0?"A":"B";var q=RRequest(m,actor,"full-"+moves);Check(m.Play(actor,q).Status==StoredCommandStatus.Committed);Check(++moves<=36);}Check(moves==36&&s.State.Generation==36&&s.State.Outbox.Count==36&&RView(Recover(s),"observer").RoundComplete);});
        Test("recovery denied and missing matches do not expose identity",()=>{var s=new Store();var m=Recover(s);int before=s.Reads;Check(m.Play("unknown",null).Status==StoredCommandStatus.Unavailable&&!m.TryRead("unknown",out _)&&s.Reads==before);var missing=new RecoverableRondaMatch("match-2",s,new Access());Check(missing.Play("B",null).Status==StoredCommandStatus.Unavailable&&!missing.TryRead("B",out _));});
    }
}
