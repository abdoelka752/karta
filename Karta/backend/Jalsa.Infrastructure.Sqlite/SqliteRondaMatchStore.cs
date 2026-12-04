using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jalsa.Application.Matches;
using Jalsa.Rules.Cards;
using Microsoft.Data.Sqlite;

[assembly: InternalsVisibleTo("Jalsa.Infrastructure.Tests")]
namespace Jalsa.Infrastructure.Sqlite
{
    internal enum CommitStage { AfterCommand, BeforeCommit, AfterCommit }

    // Local server-side adapter only. Database and rollback journals contain PRIVATE hands/deck.
    public sealed class SqliteRondaMatchStore:IRondaMatchStore
    {
        private readonly string connectionString;
        private readonly Action<CommitStage> fault;
        private static readonly JsonSerializerOptions json=new JsonSerializerOptions
        { MaxDepth=8, UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow };
        public SqliteRondaMatchStore(string databasePath):this(databasePath,null){}
        // Fault seam is available only to the executable conformance assembly, never client input.
        internal SqliteRondaMatchStore(string databasePath,Action<CommitStage> fault)
        {
            if(string.IsNullOrWhiteSpace(databasePath)||!Path.IsPathFullyQualified(databasePath))
                throw new ArgumentException("Absolute local database file required.",nameof(databasePath));
            connectionString=new SqliteConnectionStringBuilder { DataSource=databasePath,
                Mode=SqliteOpenMode.ReadWriteCreate,Cache=SqliteCacheMode.Private,
                ForeignKeys=true,Pooling=false,DefaultTimeout=3 }.ToString();
            this.fault=fault;
            using var connection=Open();
            using var tx=connection.BeginTransaction(deferred:false);
            var version=Convert.ToInt32(Scalar(connection,tx,"PRAGMA user_version"));
            if(version!=0&&version!=1)throw new InvalidOperationException("Unsupported database schema.");
            if(version==0)
            {
                if(Convert.ToInt64(Scalar(connection,tx,"SELECT count(*) FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%'"))!=0)
                    throw new InvalidOperationException("Unversioned nonempty database refused.");
                Execute(connection,tx,@"
CREATE TABLE matches(match_id TEXT PRIMARY KEY, generation INTEGER NOT NULL CHECK(generation BETWEEN 0 AND 36), snapshot TEXT NOT NULL CHECK(length(snapshot)<=65536));
CREATE TABLE commands(match_id TEXT NOT NULL REFERENCES matches(match_id), actor_id TEXT NOT NULL, command_id TEXT NOT NULL, revision INTEGER NOT NULL CHECK(revision BETWEEN 1 AND 36), PRIMARY KEY(match_id,actor_id,command_id), UNIQUE(match_id,revision));
CREATE TABLE outbox(match_id TEXT NOT NULL, revision INTEGER NOT NULL, event_id TEXT NOT NULL UNIQUE, PRIMARY KEY(match_id,revision), FOREIGN KEY(match_id,revision) REFERENCES commands(match_id,revision));
PRAGMA user_version=1;");
            }
            tx.Commit();
        }
        private SqliteConnection Open()
        {
            var c=new SqliteConnection(connectionString);
            try {c.Open();Execute(c,null,"PRAGMA synchronous=FULL");return c;}
            catch {c.Dispose();throw;}
        }
        private static SqliteCommand Command(SqliteConnection c,SqliteTransaction tx,string sql,params (string,object)[] args)
        {var cmd=c.CreateCommand();cmd.Transaction=tx;cmd.CommandText=sql;foreach(var a in args)cmd.Parameters.AddWithValue(a.Item1,a.Item2);return cmd;}
        private static int Execute(SqliteConnection c,SqliteTransaction tx,string sql,params (string,object)[] args)
        {using var cmd=Command(c,tx,sql,args);return cmd.ExecuteNonQuery();}
        private static object Scalar(SqliteConnection c,SqliteTransaction tx,string sql,params (string,object)[] args)
        {using var cmd=Command(c,tx,sql,args);return cmd.ExecuteScalar();}

        public bool TryCreate(StoredRondaMatch initial)
        {
            ArgumentNullException.ThrowIfNull(initial);initial.ValidateForStorage();
            if(initial.Generation!=0)throw new ArgumentException("Create requires an empty round journal.",nameof(initial));
            var encoded=Encode(initial);
            using var c=Open();using var tx=c.BeginTransaction(deferred:false);
            int rows=Execute(c,tx,"INSERT INTO matches(match_id,generation,snapshot) VALUES($id,0,$state) ON CONFLICT(match_id) DO NOTHING",("$id",initial.MatchId),("$state",encoded));
            tx.Commit();return rows==1;
        }
        public StoredRondaMatch Load(string matchId)
        {
            using var c=Open();using var tx=c.BeginTransaction(deferred:true);
            var state=Load(c,tx,matchId);tx.Commit();return state;
        }
        private static StoredRondaMatch Load(SqliteConnection c,SqliteTransaction tx,string matchId)
        {
            string encoded;int generation;
            using(var cmd=Command(c,tx,"SELECT generation,snapshot FROM matches WHERE match_id=$id",("$id",matchId)))
            using(var reader=cmd.ExecuteReader())
            {if(!reader.Read())return null;generation=reader.GetInt32(0);encoded=reader.GetString(1);}
            var state=Decode(encoded);
            if(state.MatchId!=matchId||state.Generation!=generation)throw new InvalidOperationException("Stored generation/identity mismatch.");
            // Check command result index and outbox against the same snapshot transaction.
            var records=new List<(string actor,string command,long revision)>();
            using(var cmd=Command(c,tx,"SELECT actor_id,command_id,revision FROM commands WHERE match_id=$id ORDER BY revision",("$id",matchId)))
            using(var reader=cmd.ExecuteReader())while(reader.Read())records.Add((reader.GetString(0),reader.GetString(1),reader.GetInt64(2)));
            if(records.Count!=state.Generation||!records.Select((r,i)=>r.actor==state.Plays[i].ActorId&&r.command==state.Plays[i].Request.CommandId&&r.revision==state.Plays[i].Revision).All(x=>x))
                throw new InvalidOperationException("Stored command index mismatch.");
            var events=new List<string>();
            using(var cmd=Command(c,tx,"SELECT event_id FROM outbox WHERE match_id=$id ORDER BY revision",("$id",matchId)))
            using(var reader=cmd.ExecuteReader())while(reader.Read())events.Add(reader.GetString(0));
            if(!events.SequenceEqual(state.Outbox.Select(e=>e.EventId)))throw new InvalidOperationException("Stored outbox mismatch.");
            return state;
        }
        public bool TryCommit(int expectedGeneration,StoredRondaMatch next)
        {
            ArgumentNullException.ThrowIfNull(next);next.ValidateForStorage();
            if(expectedGeneration<0||next.Generation!=expectedGeneration+1)throw new ArgumentException("Exactly one accepted move required.");
            var encoded=Encode(next);
            using var c=Open();using var tx=c.BeginTransaction(deferred:false);
            var current=Load(c,tx,next.MatchId);
            if(current==null||current.Generation!=expectedGeneration)return false;
            var prefix=new StoredRondaMatch(next.MatchId,next.RulesetVersion,next.DealerSeat,next.PreparedDeck,next.Actors,next.Plays.Take(expectedGeneration),next.FormatVersion);
            if(Encode(prefix)!=Encode(current))throw new InvalidOperationException("Immutable definition/history replacement refused.");
            var play=next.Plays[next.Generation-1];var change=next.Outbox[next.Generation-1];
            Execute(c,tx,"INSERT INTO commands(match_id,actor_id,command_id,revision) VALUES($id,$actor,$command,$revision)",("$id",next.MatchId),("$actor",play.ActorId),("$command",play.Request.CommandId),("$revision",play.Revision));
            fault?.Invoke(CommitStage.AfterCommand);
            Execute(c,tx,"INSERT INTO outbox(match_id,revision,event_id) VALUES($id,$revision,$event)",("$id",next.MatchId),("$revision",change.Revision),("$event",change.EventId));
            if(Execute(c,tx,"UPDATE matches SET generation=$generation,snapshot=$state WHERE match_id=$id AND generation=$expected",("$generation",next.Generation),("$state",encoded),("$id",next.MatchId),("$expected",expectedGeneration))!=1)
                throw new InvalidOperationException("Atomic generation update failed.");
            fault?.Invoke(CommitStage.BeforeCommit);
            tx.Commit();fault?.Invoke(CommitStage.AfterCommit);return true;
        }
        private static string Encode(StoredRondaMatch state)
        {
            var data=new Snapshot { Format=state.FormatVersion,Match=state.MatchId,Rules=state.RulesetVersion,Dealer=state.DealerSeat,
                Deck=state.PreparedDeck.Select(c=>c.Id).ToArray(),Actors=state.Actors.ToArray(),
                Plays=state.Plays.Select(p=>new Entry { Actor=p.ActorId,Protocol=p.Request.ProtocolVersion,Match=p.Request.MatchId,
                    Command=p.Request.CommandId,Rules=p.Request.RulesetVersion,Expected=p.Request.ExpectedRevision,Card=p.Request.CardId,Revision=p.Revision }).ToArray() };
            var text=JsonSerializer.Serialize(data,json);if(text.Length>65536)throw new InvalidOperationException("Stored payload too large.");return text;
        }
        private static StoredRondaMatch Decode(string text)
        {
            if(text.Length>65536)throw new InvalidOperationException("Stored payload too large.");
            var s=JsonSerializer.Deserialize<Snapshot>(text,json)??throw new InvalidOperationException("Missing stored snapshot.");
            if(s.Deck==null||s.Deck.Length!=40||s.Actors==null||(s.Actors.Length!=2&&s.Actors.Length!=4)||s.Plays==null||s.Plays.Length>36)
                throw new InvalidOperationException("Invalid stored bounds.");
            var result=new StoredRondaMatch(s.Match,s.Rules,s.Dealer,s.Deck.Select(id=>new SpanishCard(id)),s.Actors,
                s.Plays.Select(p=>p==null?throw new InvalidOperationException("Null stored play."):new RecordedPlay(p.Actor,new PlayCardRequest(p.Protocol,p.Match,p.Command,p.Rules,p.Expected,p.Card),p.Revision)),s.Format);
            result.ValidateForStorage();return result;
        }
        private sealed class Snapshot
        {
            public int Format {get;set;}public string Match {get;set;}public string Rules {get;set;}public int Dealer {get;set;}
            public int[] Deck {get;set;}public string[] Actors {get;set;}public Entry[] Plays {get;set;}
        }
        private sealed class Entry
        {
            public string Actor {get;set;}public int Protocol {get;set;}public string Match {get;set;}public string Command {get;set;}
            public string Rules {get;set;}public long Expected {get;set;}public int Card {get;set;}public long Revision {get;set;}
        }
    }
}
