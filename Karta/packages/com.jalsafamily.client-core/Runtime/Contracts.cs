using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace Jalsa.Client
{
    public sealed class PlayIntent
    {
        public int ProtocolVersion=>1;
        public string MatchId {get;} public string CommandId {get;} public string RulesetVersion {get;}
        public long ExpectedRevision {get;} public int CardId {get;}
        public PlayIntent(string matchId,string commandId,string rulesetVersion,long revision,int card)
        {
            if(!ValidId(matchId)||!ValidId(commandId)||string.IsNullOrWhiteSpace(rulesetVersion)||rulesetVersion.Length>64||revision<0||revision>36||card<0||card>=40)throw new ArgumentException("Invalid play intent.");
            MatchId=matchId;CommandId=commandId;RulesetVersion=rulesetVersion;ExpectedRevision=revision;CardId=card;
        }
        internal static bool ValidId(string id)=>!string.IsNullOrEmpty(id)&&id.Length<=64&&id.All(c=>(c>='A'&&c<='Z'||c>='a'&&c<='z'||c>='0'&&c<='9')||c=='-'||c=='_');
    }
    public sealed class RondaSnapshot
    {
        public string MatchId {get;} public string RulesetVersion {get;} public long Revision {get;}
        public int TurnSeat {get;} public int DealerSeat {get;} public int DealNumber {get;} public int DeckCount {get;}
        public bool RoundComplete {get;} public int WinnerTeam {get;} public int PendingHitCount {get;} public int PendingHitSeat {get;}
        public ReadOnlyCollection<int> Table {get;} public ReadOnlyCollection<int> OwnHand {get;} public ReadOnlyCollection<int> HandCounts {get;}
        public ReadOnlyCollection<int> CapturedCounts {get;} public ReadOnlyCollection<int> Scores {get;} public ReadOnlyCollection<string> Announcements {get;} public ReadOnlyCollection<int> PendingHitCards {get;}
        internal RondaSnapshot(SnapshotWire w)
        {
            if(!PlayIntent.ValidId(w.MatchId)||string.IsNullOrWhiteSpace(w.RulesetVersion)||w.RulesetVersion.Length>64||w.ProtocolVersion!=1||w.Revision<0||w.Revision>36||
                w.HandCounts==null||(w.HandCounts.Length!=2&&w.HandCounts.Length!=4)||w.HandCounts.Any(c=>c<0||c>3)||
                w.TurnSeat<0||w.TurnSeat>=w.HandCounts.Length||w.DealerSeat<0||w.DealerSeat>=w.HandCounts.Length||w.DealNumber<1||w.DealNumber>6||w.DeckCount<0||w.DeckCount>40||w.WinnerTeam< -1||w.WinnerTeam>1||
                !Cards(w.Table,40)||!Cards(w.OwnHand,3)||!Cards(w.PendingHitCards,40)||w.Table.Intersect(w.OwnHand).Any()||
                w.CapturedCounts==null||w.CapturedCounts.Length!=2||w.CapturedCounts.Any(c=>c<0||c>40)||w.Scores==null||w.Scores.Length!=2||w.Scores.Any(c=>c<0)||
                w.Announcements==null||w.Announcements.Length!=w.HandCounts.Length||w.Announcements.Any(a=>string.IsNullOrWhiteSpace(a)||a.Length>32)||w.PendingHitCount<0||w.PendingHitCount>4||w.PendingHitSeat< -1||w.PendingHitSeat>=w.HandCounts.Length)
                throw new ArgumentException("Invalid public snapshot.");
            MatchId=w.MatchId;RulesetVersion=w.RulesetVersion;Revision=w.Revision;TurnSeat=w.TurnSeat;DealerSeat=w.DealerSeat;DealNumber=w.DealNumber;DeckCount=w.DeckCount;RoundComplete=w.RoundComplete;WinnerTeam=w.WinnerTeam;PendingHitCount=w.PendingHitCount;PendingHitSeat=w.PendingHitSeat;
            Table=Copy(w.Table);OwnHand=Copy(w.OwnHand);HandCounts=Copy(w.HandCounts);CapturedCounts=Copy(w.CapturedCounts);Scores=Copy(w.Scores);Announcements=Copy(w.Announcements);PendingHitCards=Copy(w.PendingHitCards);
        }
        private static bool Cards(int[] ids,int max)=>ids!=null&&ids.Length<=max&&ids.All(c=>c>=0&&c<40)&&ids.Distinct().Count()==ids.Length;
        private static ReadOnlyCollection<T> Copy<T>(IEnumerable<T> values)=>Array.AsReadOnly(values.ToArray());
    }
    internal sealed class SnapshotWire
    {
        public int ProtocolVersion {get;set;} public string MatchId {get;set;} public string RulesetVersion {get;set;} public long Revision {get;set;}
        public int TurnSeat {get;set;} public int DealerSeat {get;set;} public int DealNumber {get;set;} public int DeckCount {get;set;} public bool RoundComplete {get;set;} public int WinnerTeam {get;set;}
        public int[] Table {get;set;} public int[] OwnHand {get;set;} public int[] HandCounts {get;set;} public int[] CapturedCounts {get;set;} public int[] Scores {get;set;} public string[] Announcements {get;set;}
        public int PendingHitCount {get;set;} public int PendingHitSeat {get;set;} public int[] PendingHitCards {get;set;}
    }
    public enum TransportKind { Snapshot, Applied, Rejected, AccessLost, Retryable, Unavailable, Canceled, InvalidResponse }
    public sealed class TransportReply
    {
        public TransportKind Kind {get;} public RondaSnapshot Snapshot {get;} public long? Revision {get;} public string ErrorCode {get;} public TimeSpan? RetryAfter {get;}
        internal TransportReply(TransportKind kind,RondaSnapshot snapshot=null,long? revision=null,string error=null,TimeSpan? retry=null)
        {Kind=kind;Snapshot=snapshot;Revision=revision;ErrorCode=error;RetryAfter=retry;}
    }
    public interface IRondaTransport
    {
        Task<TransportReply> ReadAsync(string matchId,CancellationToken cancellation=default);
        Task<TransportReply> PlayAsync(PlayIntent intent,CancellationToken cancellation=default);
    }
}
