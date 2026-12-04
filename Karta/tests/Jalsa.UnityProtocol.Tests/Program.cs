using System;
using System.Linq;
using System.Text;
using System.Text.Json;
using Jalsa.Client;
using Jalsa.Client.Unity;
internal static class Program
{
    private static int passed,failed;
    private static void Check(bool value){if(!value)throw new Exception("assertion_failed");}
    private static void Test(string name,Action body){try{body();passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine("FAIL "+name+" "+e.GetType().Name);}}
    private static bool Standard(string text){try{using var doc=JsonDocument.Parse(text,new JsonDocumentOptions{MaxDepth=16});return true;}catch(JsonException){return false;}}
    private static bool Gate(string text){try{JsonSyntax.Validate(text);return true;}catch(FormatException){return false;}}
    private static TransportReply Decode(string text,string match="fixture",PlayIntent intent=null)=>LocalProtocol.Decode(200,"application/json",Encoding.UTF8.GetBytes(text),match,intent,null);
    private const string View="{\"protocolVersion\":1,\"matchId\":\"fixture\",\"rulesetVersion\":\"test-v1\",\"revision\":0,\"turnSeat\":0,\"dealerSeat\":0,\"dealNumber\":6,\"deckCount\":0,\"roundComplete\":false,\"winnerTeam\":-1,\"table\":[0],\"ownHand\":[1],\"handCounts\":[1,0],\"capturedCounts\":[0,0],\"scores\":[0,0],\"announcements\":[\"None\",\"None\"],\"pendingHitCount\":0,\"pendingHitSeat\":-1,\"pendingHitCards\":[]}";
    public static int Main(){
        Test("strict syntax gate matches standard parser for10000deterministic mutations",()=>{
            var random=new Random(127);string alphabet="{}[],:\"\\0123456789eE+-.truefalsn \t\n\r/ux'";
            var seeds=new[]{View,"{\"revision\":1}","[true,false,null,-12,0.5,2e-3,\"hello\\nworld\"]","\"escaped\\\"quote\"","{\"x\":[{\"a\":0}]}"};
            foreach(var seed in seeds){Check(Gate(seed)&&Standard(seed));for(int i=0;i<2000;i++){string value=seed;int changes=random.Next(1,5);for(int n=0;n<changes;n++){int at=random.Next(value.Length+1);if(value.Length>0&&random.Next(2)==0)value=value.Remove(Math.Min(at,value.Length-1),1);else value=value.Insert(at,alphabet[random.Next(alphabet.Length)].ToString());}Check(Gate(value)==Standard(value));}}
        });
        Test("native wire codec preserves deterministic six-field command body",()=>{
            var intent=new PlayIntent("fixture","same-id","test-v1",0,1);var a=LocalProtocol.Encode(intent);var b=LocalProtocol.Encode(intent);Check(a.SequenceEqual(b));using var doc=JsonDocument.Parse(a);Check(doc.RootElement.EnumerateObject().Count()==6&&doc.RootElement.GetProperty("commandId").GetString()=="same-id");
        });
        Test("native snapshot rejects hidden extra fields scope drift coercion and duplicate escaped keys",()=>{
            Check(Decode(View).Kind==TransportKind.Snapshot&&Decode(View).Snapshot.OwnHand.SequenceEqual(new[]{1}));
            foreach(string bad in new[]{View.Replace("\"revision\":0","\"revision\":\"0\""),View.Replace("\"revision\":0","\"revision\":0,\"\\u0072evision\":0"),View.Replace("\"table\":[0]","\"table\":[1]"),View.Substring(0,View.Length-1)+",\"deck\":[2]}"})Check(Decode(bad).Kind==TransportKind.InvalidResponse);
            Check(Decode(View,"other").Kind==TransportKind.InvalidResponse);
        });
        Test("native codec rejects malformed Unicode excessive nesting and size",()=>{
            Check(LocalProtocol.Decode(200,"application/json",new byte[]{0xc0,0xaf},"fixture",null,null).Kind==TransportKind.InvalidResponse);
            Check(Decode(View.Replace("None","\\ud83d\\ude00")).Kind==TransportKind.Snapshot);
            Check(Decode(View.Replace("None","\\ud800")).Kind==TransportKind.InvalidResponse);
            Check(Decode(View.Replace("None","\\udc00")).Kind==TransportKind.InvalidResponse);
            Check(Decode(new string('[',32)+"0"+new string(']',32)).Kind==TransportKind.InvalidResponse);
            Check(Decode(new string(' ',LocalProtocol.MaximumBytes+1)).Kind==TransportKind.InvalidResponse);
        });
        Test("native accepted acknowledgement requires exact integer revision and shape",()=>{
            var intent=new PlayIntent("fixture","ack","test-v1",0,1);
            Check(Decode("{\"protocolVersion\":1,\"status\":\"applied\",\"revision\":1}",intent:intent).Kind==TransportKind.Applied);
            foreach(string value in new[]{"1.0","1e0","\"1\"","true","null","9223372036854775808"})Check(Decode("{\"protocolVersion\":1,\"status\":\"applied\",\"revision\":"+value+"}",intent:intent).Kind==TransportKind.InvalidResponse);
        });
        Console.WriteLine("RESULT "+JsonSerializer.Serialize(new{status=failed==0?"PASS":"FAIL",passed,failed,scope="Shared native codec on desktop .NET with installed Unity Newtonsoft; not Unity transport execution"}));return failed==0?0:1;
    }
}
