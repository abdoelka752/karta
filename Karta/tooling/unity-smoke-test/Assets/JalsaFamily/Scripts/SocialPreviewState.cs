using System.Collections.Generic;
using Jalsa.Rules.Sessions;

namespace Jalsa.Family.UI
{
    // Session-only design fixtures. Never an account store, permission service or network client.
    // Read-only presentation snapshot until authenticated profile data is available.
    // Null means unavailable, not zero, and must not imply an entitlement.
    public sealed class PreviewProfileDetails
    {
        public string DisplayName, Bio, PreviewAvatarAsset;
        public int? Level, VipTier, AchievementCount, GiftCount, RelationshipCount;
    }

    public sealed class PreviewPerson
    {
        public string Id;
        public readonly PreviewProfileDetails Profile=new PreviewProfileDetails();
        public bool Following, FollowsYou, Blocked, Unread;
        public bool Friend => Following && FollowsYou;
        public readonly List<string> DraftMessages = new List<string>();
        public bool CanMessage => !Blocked && Friend;
    }

    public sealed class PreviewRoom
    {
        public string Id, Owner;
        // Explicit local fixture code, never a production admission credential.
        public string PreviewJoinCode="";
        public string Name="", Bio="", Welcome="";
        public int Cover;
        // Local preview only: independent of profile level and VIP.
        public int RoomLevel=1;
        public string BackgroundId="garden";
        public UiRoute Game;
        public bool Following, Joined;
        // Existing privacy field now means closed to new admissions, not owner presence.
        public bool Private { get; private set; }
        public bool CanJoin(string person,long now)=>!string.IsNullOrWhiteSpace(person)&&!IsRestricted(person,now)&&(!Private||person==Owner);
        public bool CanRemain(string person,long now)=>!string.IsNullOrWhiteSpace(person)&&!AbsentParticipants.Contains(person)&&!IsRestricted(person,now);
        public bool TrySetClosed(string actor,bool closed,long now)
        {
            if(string.IsNullOrWhiteSpace(actor)||actor!=Owner||IsRestricted(actor,now))return false;
            if(Private==closed)return true;
            Private=closed;Authority.Record(actor,Id,closed?"room:closed":"room:opened",now);return true;
        }
        public string Invitation="none";
        public readonly List<string> AudienceIds=new List<string>{"P3","P4","P5","P6"};
        // Explicit local design fixtures; not authenticated accounts or room entitlements.
        public readonly Dictionary<string,PreviewProfileDetails> DemoViewers=new Dictionary<string,PreviewProfileDetails>();
        public string ChatDraft="";
        public readonly RoomChatLog Chat=new RoomChatLog();
        public string ChatMentionTarget;
        public readonly HashSet<string> LocallySilenced=new HashSet<string>();
        public SeatRoster GameSeats,MicSeats;
        private RoomAuthority authority;
        public RoomAuthority Authority => authority??(authority=new RoomAuthority(Owner));
        public RoomRank Rank(string id)=>id=="P1"&&Joined&&Authority.RankOf(id)==RoomRank.Visitor?RoomRank.Member:Authority.RankOf(id);
        public bool Staff(string id)=>Rank(id)>=RoomRank.Admin;
        public bool CanModerate(string actor,string target)=>Authority.CanModerate(actor,target)&&Rank(actor)>Rank(target);
        public TableLobby Lobby;
        public int[] MatchCorners;
        public Jalsa.Rules.Practice.RondaPracticeSession Practice;
        public int PracticeBoundary;
        public UiRoute SeatGame;
        public bool LocalMicMuted=true;
        // Local, room-scoped moderation fixtures. Not a server permission or durable account store.
        public readonly HashSet<string> ForcedMuted=new HashSet<string>();
        public readonly HashSet<string> AbsentParticipants=new HashSet<string>();
        public readonly Dictionary<string,RoomRank> RestrictionRanks=new Dictionary<string,RoomRank>();
        public readonly Dictionary<string,long> RoomRestrictions=new Dictionary<string,long>();
        public bool IsRestricted(string person,long utcSeconds)
        {
            if(!RoomRestrictions.TryGetValue(person,out long until))return false;
            if(until==long.MaxValue||until>utcSeconds)return true;
            RoomRestrictions.Remove(person);RestrictionRanks.Remove(person);return false;
        }
        public bool InvitePending {get=>Invitation=="pending";set=>Invitation=value?"pending":"none";}
    }

    public sealed class SocialPreviewState
    {
        public readonly PreviewProfileDetails SelfProfile=new PreviewProfileDetails {Level=4}; // same explicitly sampled level as AccountReference
        public readonly Dictionary<string,PreviewPerson> People=new Dictionary<string,PreviewPerson>();
        public readonly List<PreviewRoom> Rooms=new List<PreviewRoom>();
        public string Person="P2", ActiveRoom="own", RoomTab="followed", FriendTab="friends", MessageTab="messages", MessageFilter="allMessages";
        public bool MicGranted, SelfOnMic, HasOwnRoom=true;
        public readonly List<string> RecentRooms=new List<string>{"room-p2","room-p5"};
        public readonly HashSet<string> MutedRooms=new HashSet<string>();
        public string ListeningRoom="";
        public bool RoomMinimized;
        public UiRoute RoomResumeRoute=UiRoute.LiveRoom;
        public float MiniX=1f, MiniY=.24f;
        public SocialPreviewState()
        {
            People.Add("P2",new PreviewPerson {Id="P2",Following=true,FollowsYou=true});
            People.Add("P3",new PreviewPerson {Id="P3"});
            People.Add("P4",new PreviewPerson {Id="P4",FollowsYou=true});
            People.Add("P5",new PreviewPerson {Id="P5",Following=true,FollowsYou=true,Unread=true});
            People.Add("P6",new PreviewPerson {Id="P6"});
            Rooms.Add(new PreviewRoom {Id="own",Owner="P1",Game=UiRoute.Parchisi,Joined=true});
            var demoNames=new[]{"Yasmine","Adil","Salma","Karim"};
            var demoLevels=new[]{3,6,10,15};
            for(int i=0;i<demoNames.Length;i++)
            {
                string id="Demo-0"+(i+1);
                Rooms[0].AudienceIds.Add(id);
                Rooms[0].DemoViewers.Add(id,new PreviewProfileDetails {DisplayName=demoNames[i]+" · Demo",Level=demoLevels[i],PreviewAvatarAsset="demo-avatar-"+(i+1)});
            }
            Rooms.Add(new PreviewRoom {Id="room-p2",Owner="P2",PreviewJoinCode="123456",Game=UiRoute.Ronda,InvitePending=true});
            Rooms.Add(new PreviewRoom {Id="room-p3",Owner="P3",Game=UiRoute.Chess,Following=true,Invitation="declined"});
            Rooms.Add(new PreviewRoom {Id="room-p5",Owner="P5",Game=UiRoute.Touti,Joined=true,Following=true});
            Rooms.Add(new PreviewRoom {Id="room-p4",Owner="P4",Game=UiRoute.Draughts,Invitation="expired"});
            long now=System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            Rooms[1].Authority.Invite("P2","P1",RoomRank.Member,now);
            Rooms[3].Authority.Invite("P5","P1",RoomRank.Admin,now);
            Rooms[2].Authority.Invite("P3","P1",RoomRank.SuperAdmin,now);
        }
        public PreviewPerson Contact => People[Person];
        public PreviewRoom Room => Rooms.Find(r=>r.Id==ActiveRoom)??Rooms[0];
        public bool MayTakeMic => Room.Rank("P1")>=RoomRank.Member;
    }
}
