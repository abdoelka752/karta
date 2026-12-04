using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
namespace Jalsa.Client.Unity
{
    // Explicit field reads avoid reflection-based DTO construction and polymorphic deserialization.
    internal static class LocalProtocol
    {
        internal const int MaximumBytes = 16384;
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);
        internal static byte[] Encode(PlayIntent p) => Utf8.GetBytes(new JObject {
            ["protocolVersion"]=1,["matchId"]=p.MatchId,["commandId"]=p.CommandId,
            ["rulesetVersion"]=p.RulesetVersion,["expectedRevision"]=p.ExpectedRevision,["cardId"]=p.CardId
        }.ToString(Formatting.None));
        internal static TransportReply Invalid() => new TransportReply(TransportKind.InvalidResponse,error:"invalid_response");
        internal static TransportReply Decode(long status,string contentType,byte[] bytes,string match,PlayIntent intent,string retryAfter)
        {
            try {
                if(bytes==null||bytes.Length>MaximumBytes||!string.Equals((contentType??"").Split(';')[0].Trim(),"application/json",StringComparison.OrdinalIgnoreCase))return Invalid();
                string text=Utf8.GetString(bytes);JsonSyntax.Validate(text);
                using var reader=new JsonTextReader(new StringReader(text)){DateParseHandling=DateParseHandling.None,MaxDepth=8};
                var root=JObject.Load(reader,new JsonLoadSettings{DuplicatePropertyNameHandling=DuplicatePropertyNameHandling.Error});
                if(reader.Read())return Invalid();
                if(status==200) {
                    if(intent!=null) {
                        Exact(root,"protocolVersion","status","revision");
                        long revision=Integer(root,"revision");
                        if(Integer(root,"protocolVersion")!=1||String(root,"status")!="applied"||revision!=intent.ExpectedRevision+1||revision>36)return Invalid();
                        return new TransportReply(TransportKind.Applied,revision:revision);
                    }
                    Exact(root,"protocolVersion","matchId","rulesetVersion","revision","turnSeat","dealerSeat","dealNumber","deckCount","roundComplete","winnerTeam","table","ownHand","handCounts","capturedCounts","scores","announcements","pendingHitCount","pendingHitSeat","pendingHitCards");
                    var wire=new SnapshotWire {ProtocolVersion=Int(root,"protocolVersion"),MatchId=String(root,"matchId"),RulesetVersion=String(root,"rulesetVersion"),Revision=Integer(root,"revision"),TurnSeat=Int(root,"turnSeat"),DealerSeat=Int(root,"dealerSeat"),DealNumber=Int(root,"dealNumber"),DeckCount=Int(root,"deckCount"),RoundComplete=Boolean(root,"roundComplete"),WinnerTeam=Int(root,"winnerTeam"),Table=Ints(root,"table"),OwnHand=Ints(root,"ownHand"),HandCounts=Ints(root,"handCounts"),CapturedCounts=Ints(root,"capturedCounts"),Scores=Ints(root,"scores"),Announcements=Strings(root,"announcements"),PendingHitCount=Int(root,"pendingHitCount"),PendingHitSeat=Int(root,"pendingHitSeat"),PendingHitCards=Ints(root,"pendingHitCards")};
                    var snapshot=new RondaSnapshot(wire);
                    return snapshot.MatchId==match?new TransportReply(TransportKind.Snapshot,snapshot):Invalid();
                }
                Exact(root,"error");string error=String(root,"error");
                if(status==401&&error=="test_session_required"||status==404&&error=="not_found")return new TransportReply(TransportKind.AccessLost,error:error);
                if(status==429&&error=="rate_limited"||status==503&&(error=="storage_unavailable"||error=="retry_same_command")||status==500&&error=="internal_error")
                    return new TransportReply(TransportKind.Retryable,error:error,retry:Retry(retryAfter));
                bool rejected=status switch {
                    400=>new[]{"invalid_command","invalid_json","invalid_request","invalid_match_id","match_mismatch","unsupported_protocol","invalid_host"}.Contains(error),
                    403=>error=="not_seated"||error=="browser_origin_not_allowed",
                    409=>new[]{"command_conflict","stale_revision","unsupported_ruleset","round_closed","wrong_turn","card_not_owned"}.Contains(error),
                    413=>error=="body_too_large"||error=="invalid_request",415=>error=="json_utf8_required",_=>false};
                return rejected?new TransportReply(TransportKind.Rejected,error:error):Invalid();
            } catch(JsonException){return Invalid();}catch(ArgumentException){return Invalid();}catch(OverflowException){return Invalid();}catch(FormatException){return Invalid();}
        }
        private static void Exact(JObject root,params string[] names) {if(!root.Properties().Select(p=>p.Name).OrderBy(n=>n,StringComparer.Ordinal).SequenceEqual(names.OrderBy(n=>n,StringComparer.Ordinal)))throw new FormatException();}
        private static long Integer(JObject root,string name)=>Integer(root[name]);
        private static long Integer(JToken token) {if(token==null||token.Type!=JTokenType.Integer)throw new FormatException();return checked((long)token);}
        private static int Int(JObject root,string name)=>checked((int)Integer(root,name));
        private static string String(JObject root,string name) {var token=root[name];if(token==null||token.Type!=JTokenType.String)throw new FormatException();var value=(string)token;Utf8.GetByteCount(value);return value;}
        private static bool Boolean(JObject root,string name) {var token=root[name];if(token==null||token.Type!=JTokenType.Boolean)throw new FormatException();return (bool)token;}
        private static int[] Ints(JObject root,string name) {if(!(root[name] is JArray a)||a.Count>40)throw new FormatException();return a.Select(v=>checked((int)Integer(v))).ToArray();}
        private static string[] Strings(JObject root,string name) {if(!(root[name] is JArray a)||a.Count>4||a.Any(t=>t.Type!=JTokenType.String))throw new FormatException();var result=a.Select(t=>(string)t).ToArray();foreach(string value in result)Utf8.GetByteCount(value);return result;}
        private static TimeSpan? Retry(string header) {
            if(header==null)return null;
            TimeSpan result;
            if(header.Length>0&&header.All(c=>c>='0'&&c<='9')&&long.TryParse(header,NumberStyles.None,CultureInfo.InvariantCulture,out long seconds)&&seconds<=86400)result=TimeSpan.FromSeconds(seconds);
            else if(DateTimeOffset.TryParseExact(header,"r",CultureInfo.InvariantCulture,DateTimeStyles.AssumeUniversal,out var date))result=date-DateTimeOffset.UtcNow;
            else throw new FormatException();
            if(result<TimeSpan.Zero)result=TimeSpan.Zero;if(result>TimeSpan.FromDays(1))throw new FormatException();return result;
        }
    }
    // Json.NET deliberately accepts JavaScript extensions. Gate RFC JSON syntax before its bounded token parser.
    internal sealed class JsonSyntax
    {
        private readonly string text;private int index;
        private JsonSyntax(string value){text=value;}
        internal static void Validate(string text){var p=new JsonSyntax(text);p.Value(0);p.Space();if(p.index!=text.Length)throw new FormatException();}
        private void Space(){while(index<text.Length&&(text[index]==' '||text[index]=='\r'||text[index]=='\n'||text[index]=='\t'))index++;}
        private bool Take(char value){Space();if(index<text.Length&&text[index]==value){index++;return true;}return false;}
        private void Need(char value){if(!Take(value))throw new FormatException();}
        private void Value(int depth) {
            if(depth>8)throw new FormatException();Space();if(index==text.Length)throw new FormatException();char c=text[index];
            if(c=='{'){index++;if(Take('}'))return;do{Text();Need(':');Value(depth+1);if(Take('}'))return;Need(',');}while(true);}
            if(c=='['){index++;if(Take(']'))return;do{Value(depth+1);if(Take(']'))return;Need(',');}while(true);}
            if(c=='"'){Text();return;}
            foreach(string literal in new[]{"true","false","null"})if(index+literal.Length<=text.Length&&string.CompareOrdinal(text,index,literal,0,literal.Length)==0){index+=literal.Length;return;}
            if(c=='-')index++;if(index==text.Length)throw new FormatException();
            if(text[index]=='0')index++;else{if(text[index]<'1'||text[index]>'9')throw new FormatException();Digits();}
            if(index<text.Length&&text[index]=='.'){index++;Digits(true);}
            if(index<text.Length&&(text[index]=='e'||text[index]=='E')){index++;if(index<text.Length&&(text[index]=='+'||text[index]=='-'))index++;Digits(true);}
        }
        private void Digits(bool required=false){int start=index;while(index<text.Length&&text[index]>='0'&&text[index]<='9')index++;if(required&&index==start)throw new FormatException();}
        private int Hex(){if(index+4>text.Length)throw new FormatException();int value=0;for(int i=0;i<4;i++){char c=text[index++];int digit=c>='0'&&c<='9'?c-'0':c>='a'&&c<='f'?c-'a'+10:c>='A'&&c<='F'?c-'A'+10:-1;if(digit<0)throw new FormatException();value=value*16+digit;}return value;}
        private void Text(){
            Need('"');while(index<text.Length){char c=text[index++];if(c=='"')return;if(c<32)throw new FormatException();
                if(char.IsHighSurrogate(c)){if(index==text.Length||!char.IsLowSurrogate(text[index++]))throw new FormatException();continue;}
                if(char.IsLowSurrogate(c))throw new FormatException();if(c!='\\')continue;
                if(index==text.Length)throw new FormatException();c=text[index++];
                if(c=='u'){int value=Hex();if(value>=0xd800&&value<=0xdbff){if(index+2>text.Length||text[index++]!='\\'||text[index++]!='u')throw new FormatException();int low=Hex();if(low<0xdc00||low>0xdfff)throw new FormatException();}else if(value>=0xdc00&&value<=0xdfff)throw new FormatException();}
                else if("\"\\/bfnrt".IndexOf(c)<0)throw new FormatException();
            }throw new FormatException();
        }
    }
}
