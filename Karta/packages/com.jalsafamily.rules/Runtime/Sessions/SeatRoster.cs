using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Jalsa.Rules.Sessions
{
    public enum SeatInviteStatus { Pending, Accepted, Queued, Declined, Cancelled, Expired }
    public sealed class SeatInvite
    {
        public int Id { get; }
        public int Seat { get; }
        public string Sender { get; }
        public string Target { get; }
        public long ExpiresAt { get; }
        public SeatInviteStatus Status { get; internal set; }
        internal SeatInvite(int id,int seat,string sender,string target,long expiry)
        {Id=id;Seat=seat;Sender=sender;Target=target;ExpiresAt=expiry;Status=SeatInviteStatus.Pending;}
    }
    public sealed class SeatObservation
    {
        public string Person { get; }
        public string NextPerson { get; }
        public string InvitedPerson { get; }
        public bool Disconnected { get; }
        public bool BotUntilBoundary { get; }
        public long RejoinUntil { get; }
        internal SeatObservation(string person,string next,string invited,bool disconnected,bool bot,long until)
        {Person=person;NextPerson=next;InvitedPerson=invited;Disconnected=disconnected;BotUntilBoundary=bot;RejoinUntil=until;}
    }

    // Local admission policy, separate from card rules. A future trusted host must resolve actors,
    // supply monotonic time/presence/membership, serialize commands and persist their outcomes.
    public sealed class SeatRoster
    {
        public const long InvitationMilliseconds=60000, RejoinMilliseconds=30000;
        private readonly string[] occupants,next;
        private readonly bool[] disconnected,bot,locked;
        private readonly bool voice;
        private readonly HashSet<string> staff=new HashSet<string>();
        private readonly long[] until;
        private readonly HashSet<string> members=new HashSet<string>(),present=new HashSet<string>();
        private readonly List<SeatInvite> invites=new List<SeatInvite>();
        private int serial;
        public string Owner { get; }
        public int Capacity => occupants.Length;
        public bool Playing { get; private set; }
        public long Version { get; private set; }
        public int OccupiedCount => occupants.Count(p=>p!=null);
        public bool Ready => occupants.All(p=>p!=null)&&disconnected.All(d=>!d);
        public ReadOnlyCollection<SeatInvite> Invitations => invites.AsReadOnly();
        public SeatRoster(string owner,int capacity,IReadOnlyList<string> initial=null,bool voice=false)
        {
            if(string.IsNullOrWhiteSpace(owner))throw new ArgumentException(nameof(owner));
            if(capacity<1||capacity>10)throw new ArgumentOutOfRangeException(nameof(capacity));
            Owner=owner;this.voice=voice;locked=new bool[capacity];occupants=new string[capacity];next=new string[capacity];disconnected=new bool[capacity];bot=new bool[capacity];until=new long[capacity];
            if(initial!=null)
            {
                if(initial.Count>capacity)throw new ArgumentException(nameof(initial));
                for(int i=0;i<initial.Count;i++)occupants[i]=initial[i];
                var ids=occupants.Where(p=>p!=null).ToArray();
                if(ids.Any(string.IsNullOrWhiteSpace)||ids.Distinct().Count()!=ids.Length)throw new ArgumentException("Duplicate/empty initial occupant");
            }
        }
        // Provisioning boundary, not a client authority grant.
        public void Provision(IEnumerable<string> presentIds,IEnumerable<string> memberIds,IEnumerable<string> staffIds=null)
        {present.Clear();members.Clear();staff.Clear();if(staffIds!=null)foreach(var id in staffIds)staff.Add(id);foreach(var id in presentIds)if(!string.IsNullOrWhiteSpace(id))present.Add(id);foreach(var id in memberIds)members.Add(id);}
        public bool CanManage(string actor)=>actor==Owner||staff.Contains(actor);
        public bool CanInvite(string actor)=>CanManage(actor)||(!voice&&members.Contains(actor));
        public bool IsLocked(int seat)=>seat>=0&&seat<Capacity&&locked[seat];
        public bool SetLocked(string actor,int seat,bool value,long now)
        {Tick(now);if(!voice||!CanManage(actor)||!IsPresent(actor)||seat<0||seat>=Capacity)return false;locked[seat]=value;Version++;return true;}
        public void CancelFor(string person){foreach(var i in invites.Where(i=>i.Status==SeatInviteStatus.Pending&&(i.Target==person||i.Sender==person))){i.Status=SeatInviteStatus.Cancelled;Version++;}}
        private void CancelCompetitors(int seat,string target)
        {foreach(var i in invites.Where(i=>i.Status==SeatInviteStatus.Pending&&(i.Seat==seat||i.Target==target)))i.Status=SeatInviteStatus.Cancelled;}
        public bool IsPresent(string actor)=>actor!=null&&present.Contains(actor);
        public SeatObservation View(int seat)
        {
            if(seat<0||seat>=Capacity)throw new ArgumentOutOfRangeException(nameof(seat));
            return new SeatObservation(occupants[seat],next[seat],invites.FirstOrDefault(i=>i.Seat==seat&&i.Status==SeatInviteStatus.Pending)?.Target,disconnected[seat],bot[seat],until[seat]);
        }
        public int SeatOf(string person)=>string.IsNullOrWhiteSpace(person)?-1:Array.IndexOf(occupants,person);
        public bool TakeOpenSeat(string actor,int seat,bool permission,long now)
        {
            Tick(now);if(!permission||(voice&&!CanManage(actor)&&!members.Contains(actor))||!present.Contains(actor)||seat<0||seat>=Capacity||!Available(seat)||IsLocked(seat)||(voice?TakenOccupant(actor):Taken(actor)))return false;
            if(Playing)next[seat]=actor;else occupants[seat]=actor;if(voice)CancelCompetitors(seat,actor);Version++;return true;
        }
        public int FreeSeat(long now)
        {Tick(now);for(int i=0;i<Capacity;i++)if(Available(i)&&!IsLocked(i))return i;return -1;}
        private bool Available(int seat)=>occupants[seat]==null&&next[seat]==null&&(voice||!invites.Any(i=>i.Seat==seat&&i.Status==SeatInviteStatus.Pending));
        private bool TakenOccupant(string target)=>occupants.Contains(target)||next.Contains(target);
        private bool Taken(string target)=>TakenOccupant(target)||invites.Any(i=>i.Target==target&&i.Status==SeatInviteStatus.Pending);
        public int Invite(string actor,string target,int seat,long now)
        {
            Tick(now);
            if(!CanInvite(actor)||actor==target||!present.Contains(actor)||!present.Contains(target)||seat<0||seat>=Capacity||!Available(seat)||Taken(target))return 0;
            // Bound retained history without removing active invitations.
            if(invites.Count>=40){var old=invites.FirstOrDefault(i=>i.Status!=SeatInviteStatus.Pending);if(old!=null)invites.Remove(old);else return 0;}
            var invitation=new SeatInvite(++serial,seat,actor,target,voice?long.MaxValue:checked(now+InvitationMilliseconds));invites.Add(invitation);Version++;return invitation.Id;
        }
        public bool Respond(string actor,int id,bool accept,long now)
        {
            Tick(now);var invite=invites.FirstOrDefault(i=>i.Id==id);
            if(invite==null||invite.Status!=SeatInviteStatus.Pending||actor!=invite.Target)return false;
            if(!accept){invite.Status=SeatInviteStatus.Declined;Version++;return true;}
            if(!present.Contains(actor)||!present.Contains(invite.Sender)||!CanInvite(invite.Sender)||occupants[invite.Seat]!=null||next[invite.Seat]!=null||occupants.Contains(actor)||next.Contains(actor))return false;
            if(Playing){next[invite.Seat]=actor;invite.Status=SeatInviteStatus.Queued;}
            else {occupants[invite.Seat]=actor;bot[invite.Seat]=false;invite.Status=SeatInviteStatus.Accepted;}
            if(voice)CancelCompetitors(invite.Seat,actor);Version++;return true;
        }
        public bool Cancel(string actor,int id,long now)
        {
            Tick(now);var invite=invites.FirstOrDefault(i=>i.Id==id);
            if(invite==null||invite.Status!=SeatInviteStatus.Pending||(actor!=invite.Sender&&!CanManage(actor)))return false;
            invite.Status=SeatInviteStatus.Cancelled;Version++;return true;
        }
        public bool FillComputer(string actor,int seat,long now)
        {
            Tick(now);if(!CanManage(actor)||!IsPresent(actor)||Playing||seat<0||seat>=Capacity||!Available(seat))return false;
            occupants[seat]="computer-"+seat;Version++;return true;
        }
        public bool BeginRound(string actor,long now)
        {Tick(now);if(!CanManage(actor)||!present.Contains(actor)||Playing||!Ready)return false;Playing=true;Version++;return true;}
        public bool CompleteRound(long now)
        {
            Tick(now);if(!Playing)return false;
            Playing=false;
            for(int i=0;i<Capacity;i++)
            {
                if(next[i]!=null){occupants[i]=next[i];next[i]=null;foreach(var invite in invites.Where(v=>v.Seat==i&&v.Status==SeatInviteStatus.Queued))invite.Status=SeatInviteStatus.Accepted;}
                bot[i]=false;
            }
            Version++;return true;
        }
        public bool Leave(string actor,long now)
        {
            if(string.IsNullOrWhiteSpace(actor))return false;
            Tick(now);int queued=Array.IndexOf(next,actor);
            if(queued>=0){next[queued]=null;foreach(var i in invites.Where(v=>v.Target==actor&&v.Status==SeatInviteStatus.Queued))i.Status=SeatInviteStatus.Cancelled;Version++;return true;}
            int seat=SeatOf(actor);if(seat<0)return false;Release(seat);Version++;return true;
        }
        private void Release(int seat)
        {occupants[seat]=null;disconnected[seat]=false;until[seat]=0;bot[seat]=Playing;}
        public bool Disconnect(string person,long now)
        {
            Tick(now);int seat=SeatOf(person);if(seat<0||disconnected[seat])return false;
            disconnected[seat]=true;until[seat]=checked(now+RejoinMilliseconds);Version++;return true;
        }
        public bool Reconnect(string person,long now)
        {
            Tick(now);int seat=SeatOf(person);if(seat<0||!disconnected[seat]||!present.Contains(person))return false;
            disconnected[seat]=false;until[seat]=0;Version++;return true;
        }
        public bool Tick(long now)
        {
            bool changed=false;
            foreach(var invite in invites.Where(i=>i.Status==SeatInviteStatus.Pending&&now>=i.ExpiresAt)){invite.Status=SeatInviteStatus.Expired;changed=true;}
            foreach(var invite in invites.Where(i=>i.Status==SeatInviteStatus.Pending&&(!IsPresent(i.Sender)||!IsPresent(i.Target)||!CanInvite(i.Sender)||TakenOccupant(i.Target)||(voice&&occupants[i.Seat]!=null)))){invite.Status=SeatInviteStatus.Cancelled;changed=true;}
            for(int i=0;i<Capacity;i++)if(disconnected[i]&&now>=until[i]){Release(i);changed=true;}
            if(changed)Version++;return changed;
        }
    }
}
