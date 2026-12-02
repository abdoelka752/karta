using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Jalsa.Rules.Sessions
{
    public enum RoomChatResult { Sent, Empty, TooLong, NotAllowed, TooFast, Duplicate, ReplyUnavailable, MentionUnavailable }
    public sealed class RoomChatEntry
    {
        public long Id { get; }
        public string Author { get; }
        public string Text { get; }
        public long ReplyId { get; }
        public string ReplyAuthor { get; }
        public string ReplyText { get; }
        public IReadOnlyList<string> Mentions { get; }
        public string MentionTarget { get; }
        public string MentionName { get; }
        internal RoomChatEntry(long id,string author,string text,RoomChatEntry reply,string[] mentions,string mentionTarget=null,string mentionName=null)
        { Id=id;Author=author;Text=text;ReplyId=reply?.Id??0;ReplyAuthor=reply?.Author;ReplyText=reply?.Text;Mentions=Array.AsReadOnly(mentions);MentionTarget=mentionTarget;MentionName=mentionName; }
    }
    // Session-only message model. Caller supplies current presence and monotonic time.
    // A future server must authenticate, authorize and rate-limit independently.
    public sealed class RoomChatLog
    {
        public const int Capacity=60, MaxLength=300;
        public const long MinIntervalMs=750, DuplicateWindowMs=5000;
        private readonly List<RoomChatEntry> messages=new List<RoomChatEntry>();
        private readonly Dictionary<string,(long time,string text)> last=new Dictionary<string,(long,string)>();
        private long nextId=1;
        public IReadOnlyList<RoomChatEntry> Messages=>messages.AsReadOnly();
        public RoomChatEntry Find(long id)=>messages.Find(m=>m.Id==id);
        public void Clear(){messages.Clear();last.Clear();} // IDs never reused in this session
        public RoomChatResult TrySend(string author,string raw,long replyId,long now,IEnumerable<string> present,out RoomChatEntry entry)
            =>TrySendCore(author,raw,replyId,now,present,null,null,false,out entry);
        public RoomChatResult TrySendMention(string author,string raw,string target,string displayName,long now,IEnumerable<string> present,out RoomChatEntry entry)
            =>TrySendCore(author,raw,0,now,present,target,displayName,true,out entry);
        private RoomChatResult TrySendCore(string author,string raw,long replyId,long now,IEnumerable<string> present,string target,string displayName,bool structuredOnly,out RoomChatEntry entry)
        {
            entry=null;
            var ids=new HashSet<string>(present??Enumerable.Empty<string>(),StringComparer.OrdinalIgnoreCase);
            if(string.IsNullOrWhiteSpace(author)||!ids.Contains(author))return RoomChatResult.NotAllowed;
            string text=(raw??string.Empty).Trim();
            if(text.Length==0)return RoomChatResult.Empty;
            bool tagged=!string.IsNullOrEmpty(target);
            if(tagged&&(!ids.Contains(target)||string.Equals(author,target,StringComparison.OrdinalIgnoreCase)))return RoomChatResult.MentionUnavailable;
            string display=tagged?(string.IsNullOrWhiteSpace(displayName)?target:displayName.Trim().Replace('\r',' ').Replace('\n',' ')):null;
            if(tagged&&display.Length>64){int end=char.IsHighSurrogate(display[63])?63:64;display=display.Substring(0,end);}
            if(text.Length+(tagged?display.Length+2:0)>MaxLength)return RoomChatResult.TooLong;
            string fingerprint=tagged?target+"\u001f"+text:text;
            var reply=replyId==0?null:Find(replyId);
            if(replyId!=0&&reply==null)return RoomChatResult.ReplyUnavailable;
            if(last.TryGetValue(author,out var previous))
            {
                if(now<previous.time||now-previous.time<MinIntervalMs)return RoomChatResult.TooFast;
                if(now-previous.time<DuplicateWindowMs&&string.Equals(fingerprint,previous.text,StringComparison.OrdinalIgnoreCase))return RoomChatResult.Duplicate;
            }
            var mentions=Regex.Matches(text,@"(?<![\w@])@([A-Za-z0-9_-]+)").Cast<Match>().Select(m=>m.Groups[1].Value)
                .Where(ids.Contains).Where(id=>!string.Equals(id,author,StringComparison.OrdinalIgnoreCase)).Distinct(StringComparer.OrdinalIgnoreCase).Take(8).ToArray();
            if(structuredOnly)mentions=tagged?new[]{target}:Array.Empty<string>();
            entry=new RoomChatEntry(nextId++,author,text,reply,mentions,tagged?target:null,display);
            if(messages.Count>=Capacity)messages.RemoveAt(0);
            messages.Add(entry);last[author]=(now,fingerprint);
            // Bound actor rate-limit state too; local caller normally has only one actor.
            if(last.Count>Capacity)foreach(var key in last.OrderBy(pair=>pair.Value.time).Take(last.Count-Capacity).Select(pair=>pair.Key).ToArray())last.Remove(key);
            return RoomChatResult.Sent;
        }
    }
}
