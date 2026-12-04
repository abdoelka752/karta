using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using Jalsa.Application.Matches;
using Jalsa.Infrastructure.Sqlite;
using Jalsa.Rules.Cards;
using Jalsa.Rules.Ronda;
using Microsoft.Data.Sqlite;

internal static class Program
{
    private static int passed,failed;
    private static string folder;
    private sealed class Access:IMatchAccessPolicy
    {public string Denied;public bool CanAccess(string match,string actor)=>actor!=Denied&&new[]{"A","B","C","D","observer"}.Contains(actor);}
    private static void Check(bool value){if(!value)throw new Exception("assertion failed");}
    private static void Throws<T>(Action action)where T:Exception {try{action();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
    private static void Test(string name,Action body){try{body();passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine("FAIL "+name+": "+e.GetType().Name+" "+e.Message);}}
    private static SpanishCard[] Deck(int players=2)
    {
        var prefix=Enumerable.Range(0,players).SelectMany(s=>new[]{SpanishCard.From((SpanishSuit)s,1),SpanishCard.From((SpanishSuit)s,3),SpanishCard.From((SpanishSuit)s,5)}).ToList();
        prefix.AddRange(new[]{2,4,7,12}.Select(r=>SpanishCard.From(SpanishSuit.Coins,r)));
        return prefix.Concat(SpanishCard.Deck().Where(c=>!prefix.Contains(c))).ToArray();
    }
    private static StoredRondaMatch Initial(string match="match-1",int players=2)=>new StoredRondaMatch(match,RondaRules.Version,0,Deck(players),new[]{"A","B","C","D"}.Take(players),Array.Empty<RecordedPlay>());
    private static string Database()=>Path.Combine(folder,Guid.NewGuid().ToString("N")+".db");
    private static SqliteRondaMatchStore Seed(string path,int players=2){var s=new SqliteRondaMatchStore(path);Check(s.TryCreate(Initial(players:players)));return s;}
    private static RecoverableRondaMatch Match(IRondaMatchStore s,Access policy=null)=>new RecoverableRondaMatch("match-1",s,policy??new Access());
    private static RondaView View(RecoverableRondaMatch m,string actor="B"){Check(m.TryRead(actor,out var v));return v;}
    private static PlayCardRequest Request(RecoverableRondaMatch m,string actor="B",string id="move-1")
    {var v=View(m,actor);return new PlayCardRequest(1,"match-1",id,RondaRules.Version,v.Revision,v.OwnHand[0].Id);}
    private static void Sql(string path,string sql)
    {using var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,ForeignKeys=true,Pooling=false}.ToString());c.Open();using var cmd=c.CreateCommand();cmd.CommandText=sql;cmd.ExecuteNonQuery();}
    private static long Count(string path,string table)
    {using var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,Pooling=false}.ToString());c.Open();using var cmd=c.CreateCommand();cmd.CommandText="SELECT count(*) FROM "+table;return Convert.ToInt64(cmd.ExecuteScalar());}
    private static Process Child(string mode,string path,string value)
    {
        var info=new ProcessStartInfo(Environment.ProcessPath){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
        info.ArgumentList.Add(Assembly.GetExecutingAssembly().Location);info.ArgumentList.Add(mode);info.ArgumentList.Add(path);info.ArgumentList.Add(value);
        return Process.Start(info)??throw new Exception("Child not started");
    }
    private static int Exit(Process child)
    {using(child){if(!child.WaitForExit(20000)){child.Kill(true);throw new Exception("Child deadline exceeded");}var output=child.StandardOutput.ReadToEnd();var error=child.StandardError.ReadToEnd();if(output.Length+error.Length>4000)throw new Exception("Unexpected child output");return child.ExitCode;}}
    private static int Main(string[] args)
    {
        if(args.Length>0)
        {
            var s=args[0]=="--crash"?new SqliteRondaMatchStore(args[1],stage=>{if(stage.ToString()==args[2])Process.GetCurrentProcess().Kill();}):new SqliteRondaMatchStore(args[1]);
            var m=Match(s);
            if(args[0]=="--read")return View(m,"observer").Revision==long.Parse(args[2])?0:2;
            var q=new PlayCardRequest(1,"match-1","child-command",RondaRules.Version,0,Deck()[0].Id);
            return m.Play("B",q).Status==StoredCommandStatus.Committed?0:3;
        }
        folder=Path.Combine(Environment.GetEnvironmentVariable("DOTNET_CLI_HOME")??throw new Exception("Use tooling/dotnet.ps1"),"sqlite-specs",Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        Test("SQLite create persists a private initial round and refuses replacement",()=>{var p=Database();var s=Seed(p);Check(!s.TryCreate(Initial())&&new SqliteRondaMatchStore(p).Load("match-1").Generation==0&&Count(p,"matches")==1);Check(s.Load("missing")==null);});
        Test("SQLite committed move reopens with original private projections",()=>{var p=Database();var m=Match(Seed(p));var q=Request(m);Check(m.Play("B",q).Status==StoredCommandStatus.Committed);var reopened=Match(new SqliteRondaMatchStore(p));Check(View(reopened).Revision==1&&View(reopened).OwnHand.Count==2&&View(reopened,"A").OwnHand.Count==3&&View(reopened,"observer").OwnHand.Count==0&&Count(p,"commands")==1&&Count(p,"outbox")==1);Check(Exit(Child("--read",p,"1"))==0);});
        Test("SQLite retry after reopen preserves original result after later moves",()=>{var p=Database();var m=Match(Seed(p));var q=Request(m);m.Play("B",q);m.Play("A",Request(m,"A","later"));var retry=Match(new SqliteRondaMatchStore(p)).Play("B",q);Check(retry.Command.Revision==1&&Count(p,"commands")==2&&Count(p,"outbox")==2);});
        Test("SQLite conflict cannot overwrite an accepted command",()=>{var p=Database();var m=Match(Seed(p));var q=Request(m);m.Play("B",q);var other=new PlayCardRequest(1,"match-1",q.CommandId,q.RulesetVersion,0,(q.CardId+1)%40);Check(Match(new SqliteRondaMatchStore(p)).Play("B",other).Command.RuleRejection==PlayRejection.RequestConflict&&Count(p,"commands")==1);});
        Test("SQLite rejected command leaves all persisted records untouched",()=>{var p=Database();var m=Match(Seed(p));Check(m.Play("A",Request(m,"A")).Status==StoredCommandStatus.Rejected&&m.Play("B",null).Status==StoredCommandStatus.Rejected&&Count(p,"commands")==0&&Count(p,"outbox")==0);});
        Test("SQLite independent connections deduplicate concurrent same command",()=>{var p=Database();var s=Seed(p);var q=Request(Match(s));var stores=Enumerable.Range(0,8).Select(_=>new SqliteRondaMatchStore(p)).ToArray();var results=new StoredCommandOutcome[8];Parallel.For(0,8,i=>results[i]=Match(stores[i]).Play("B",q));Check(results.All(r=>r.Status==StoredCommandStatus.Committed&&r.Command.Revision==1)&&Count(p,"commands")==1&&Count(p,"outbox")==1);});
        Test("SQLite independent connections serialize competing moves",()=>{var p=Database();var s=Seed(p);var q=Request(Match(s));var stores=Enumerable.Range(0,8).Select(_=>new SqliteRondaMatchStore(p)).ToArray();var results=new StoredCommandOutcome[8];Parallel.For(0,8,i=>results[i]=Match(stores[i]).Play("B",new PlayCardRequest(1,"match-1","race-"+i,RondaRules.Version,0,q.CardId)));Check(results.Count(r=>r.Status==StoredCommandStatus.Committed)==1&&results.Count(r=>r.Command?.RuleRejection==PlayRejection.StaleRevision)==7&&Count(p,"outbox")==1);});
        Test("SQLite separate processes deduplicate one command",()=>{var p=Database();Seed(p);var first=Child("--play",p,"");var second=Child("--play",p,"");Check(Exit(first)==0&&Exit(second)==0&&Count(p,"commands")==1&&Count(p,"outbox")==1);});
        foreach(var point in new[]{CommitStage.AfterCommand,CommitStage.BeforeCommit})
            Test("SQLite killed writer rolls back "+point,()=>{var p=Database();Seed(p);Check(Exit(Child("--crash",p,point.ToString()))!=0);var s=new SqliteRondaMatchStore(p);Check(s.Load("match-1").Generation==0&&Count(p,"commands")==0&&Count(p,"outbox")==0);Check(Exit(Child("--play",p,""))==0&&s.Load("match-1").Generation==1);});
        Test("SQLite killed process after commit recovers and deduplicates",()=>{var p=Database();Seed(p);Check(Exit(Child("--crash",p,CommitStage.AfterCommit.ToString()))!=0);var s=new SqliteRondaMatchStore(p);Check(s.Load("match-1").Generation==1&&Exit(Child("--play",p,""))==0&&Count(p,"commands")==1&&Count(p,"outbox")==1);});
        Test("SQLite failing outbox insert rolls back command and snapshot",()=>{var p=Database();var s=Seed(p);Sql(p,"CREATE TRIGGER fail_outbox BEFORE INSERT ON outbox BEGIN SELECT RAISE(ABORT,'synthetic failure'); END");var m=Match(s);var q=Request(m);Throws<SqliteException>(()=>m.Play("B",q));Check(s.Load("match-1").Generation==0&&Count(p,"commands")==0&&Count(p,"outbox")==0);Sql(p,"DROP TRIGGER fail_outbox");Check(m.Play("B",q).Status==StoredCommandStatus.Committed);});
        Test("SQLite unique actor command and revision constraints are real",()=>{var p=Database();var m=Match(Seed(p));m.Play("B",Request(m));Throws<SqliteException>(()=>Sql(p,"INSERT INTO commands VALUES('match-1','B','move-1',2)"));Throws<SqliteException>(()=>Sql(p,"INSERT INTO commands VALUES('match-1','A','other',1)"));Check(Count(p,"commands")==1);});
        Test("SQLite immutable definition and accepted prefix cannot be replaced",()=>{var p=Database();var s=Seed(p);var m=Match(s);m.Play("B",Request(m));var current=s.Load("match-1");var nextEntry=new RecordedPlay("A",Request(m,"A","next"),2);var changed=new StoredRondaMatch("match-1",RondaRules.Version,0,current.PreparedDeck,new[]{"X","B"},current.Plays.Concat(new[]{new RecordedPlay("X",nextEntry.Request,2)}));Throws<InvalidOperationException>(()=>s.TryCommit(1,changed));Check(s.Load("match-1").Generation==1);});
        Test("SQLite stale direct CAS returns false without new rows",()=>{var p=Database();var s=Seed(p);var m=Match(s);m.Play("B",Request(m));Check(!s.TryCommit(0,s.Load("match-1"))&&Count(p,"commands")==1);});
        Test("SQLite unsupported database version and corrupt snapshot fail closed",()=>{var p=Database();Seed(p);Sql(p,"PRAGMA user_version=2");Throws<InvalidOperationException>(()=>new SqliteRondaMatchStore(p));var other=Database();var s=Seed(other);Sql(other,"UPDATE matches SET snapshot='{}'");Throws<InvalidOperationException>(()=>s.Load("match-1"));});
        Test("SQLite missing outbox or result index fails closed",()=>{foreach(var table in new[]{"outbox","commands"}){var p=Database();var s=Seed(p);var m=Match(s);m.Play("B",Request(m));Sql(p,"DELETE FROM outbox;"+(table=="commands"?"DELETE FROM commands;":""));Throws<InvalidOperationException>(()=>s.Load("match-1"));}});
        Test("SQLite current revocation and four-seat hand privacy survive reopen",()=>{var p=Database();var s=Seed(p,4);var m=Match(s);var q=Request(m);m.Play("B",q);var access=new Access{Denied="B"};var next=Match(new SqliteRondaMatchStore(p),access);Check(!next.TryRead("B",out _)&&next.Play("B",q).Status==StoredCommandStatus.Unavailable&&View(next,"observer").OwnHand.Count==0&&View(next,"C").OwnHand.Count==3);});
        Test("SQLite full round reopens after each of36 moves",()=>{var p=Database();Seed(p);int moves=0;while(true){var m=Match(new SqliteRondaMatchStore(p));var v=View(m,"observer");if(v.RoundComplete)break;var actor=v.TurnSeat==0?"A":"B";Check(m.Play(actor,Request(m,actor,"round-"+moves)).Status==StoredCommandStatus.Committed);Check(++moves<=36);}Check(moves==36&&Count(p,"commands")==36&&Count(p,"outbox")==36);});
        Test("SQLite native integrity remains valid after crash and race scenarios",()=>{
            foreach(var path in Directory.GetFiles(folder,"*.db")){
                using var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,Pooling=false}.ToString());c.Open();
                using var cmd=c.CreateCommand();cmd.CommandText="PRAGMA integrity_check";Check((string)cmd.ExecuteScalar()=="ok");
            }
            using var metadata=new SqliteConnection("Data Source=:memory:");metadata.Open();
            Console.WriteLine("DETAIL sqlite="+metadata.ServerVersion+"; disk/crash specs use separate local files");
        });
        var result=new {status=failed==0?"PASS":"FAIL",passed,failed,scope="Local SQLite disk/reopen, independent connections/processes and abrupt writer termination; no power-loss/production/HTTP proof"};
        Console.WriteLine("RESULT "+JsonSerializer.Serialize(result));return failed==0?0:1;
    }
}
