using System;
using System.Collections.Generic;
using System.Linq;

namespace Jalsa.Rules.Sessions
{
    public enum RoomRank { Visitor, Member, Admin, SuperAdmin, Owner }
    public enum RoleInviteState { Pending, Accepted, Declined, Expired, Cancelled, Unavailable }
    public sealed class RoleInvite
    {
        public int Id { get; internal set; }
        public string Sender { get; internal set; }
        public string Target { get; internal set; }
        public RoomRank Rank { get; internal set; }
        public long CreatedAt { get; internal set; }
        public long ExpiresAt { get; internal set; }
        public RoleInviteState State { get; internal set; }
    }
    public sealed class RoomAuditEntry
    {
        public long At { get; }
        public string Actor { get; }
        public RoomRank ActorRank { get; }
        public string Target { get; }
        public string Action { get; }
        internal RoomAuditEntry(long at,string actor,RoomRank rank,string target,string action)
        {At=at;Actor=actor;ActorRank=rank;Target=target;Action=action;}
    }
    // Session-only aggregate; commands must execute on one authoritative thread/transaction.
    // Room levels are deliberately not implemented. Limits are configurable per room.
    public sealed class RoomAuthority
    {
        public const int MaxAdmins=6, MaxSuperAdmins=4;
        private readonly Dictionary<string,RoomRank> ranks=new Dictionary<string,RoomRank>();
        private readonly HashSet<string> membership=new HashSet<string>();
        private readonly List<RoleInvite> invites=new List<RoleInvite>();
        private int serial;
        public string Owner { get; }
        public int AdminCapacity { get; }
        public int SuperAdminCapacity { get; }
        public long RoleLifetime { get; }
        public IReadOnlyList<RoleInvite> Invitations => invites.AsReadOnly();
        private readonly List<RoomAuditEntry> auditEntries=new List<RoomAuditEntry>();
        public IReadOnlyList<RoomAuditEntry> AuditEntries => auditEntries.AsReadOnly();
        public IReadOnlyList<string> Audit => auditEntries.Select(e=>e.At+" | "+e.Actor+" | "+e.ActorRank+" | "+e.Target+" | "+e.Action).ToArray();
        public void Record(string actor,string target,string action,long now)
        {if(auditEntries.Count>=200)auditEntries.RemoveAt(0);auditEntries.Add(new RoomAuditEntry(now,actor,RankOf(actor),target,action));}
        public int Remaining(RoomRank rank)=>rank==RoomRank.Admin?Math.Max(0,AdminCapacity-Count(rank)):rank==RoomRank.SuperAdmin?Math.Max(0,SuperAdminCapacity-Count(rank)):0;
        public RoomAuthority(string owner,int admins=MaxAdmins,int supers=MaxSuperAdmins,long roleLifetime=300)
        {
            if(string.IsNullOrWhiteSpace(owner)||admins<0||admins>MaxAdmins||supers<0||supers>MaxSuperAdmins||roleLifetime<180||roleLifetime>600)throw new ArgumentException("Invalid room policy");
            Owner=owner;AdminCapacity=admins;SuperAdminCapacity=supers;RoleLifetime=roleLifetime;
        }
        public RoomRank RankOf(string id)=>id==Owner?RoomRank.Owner:id!=null&&ranks.TryGetValue(id,out var rank)?rank:id!=null&&membership.Contains(id)?RoomRank.Member:RoomRank.Visitor;
        // Read-only snapshot of registered room members, including the owner and accepted staff.
        public string[] MemberIds()=>new[]{Owner}.Concat(ranks.Keys).Concat(membership)
            .Distinct(StringComparer.Ordinal).OrderByDescending(id=>RankOf(id)).ThenBy(id=>id,StringComparer.Ordinal).ToArray();
        public bool Staff(string id)=>RankOf(id)>=RoomRank.Admin;
        public bool MayTakeMic(string id)=>RankOf(id)>=RoomRank.Member;
        public bool CanModerate(string actor,string target)=>Staff(actor)&&!string.IsNullOrWhiteSpace(target)&&!target.StartsWith("computer-",StringComparison.Ordinal)&&RankOf(actor)>RankOf(target);
        public int Count(RoomRank rank)=>rank==RoomRank.Member?membership.Count(id=>RankOf(id)==rank):ranks.Values.Count(r=>r==rank);
        public bool HasCapacity(RoomRank rank)=>rank==RoomRank.Admin?Count(rank)<AdminCapacity:rank==RoomRank.SuperAdmin?Count(rank)<SuperAdminCapacity:rank==RoomRank.Member;
        public bool CanGrant(string actor,string target,RoomRank rank)=>(rank==RoomRank.Member||rank==RoomRank.Admin||rank==RoomRank.SuperAdmin)&&CanModerate(actor,target)&&RankOf(actor)>=RoomRank.SuperAdmin&&rank>RankOf(target)&&rank<RankOf(actor)&&HasCapacity(rank);
        // Compact person-menu flow: membership is accepted before a staff promotion.
        // The general Invite API remains for existing incoming/legacy preview fixtures.
        public bool CanGrantFromProfile(string actor,string target,RoomRank rank)=>
            (rank==RoomRank.Member||RankOf(target)>=RoomRank.Member)&&CanGrant(actor,target,rank);
        public int InviteFromProfile(string actor,string target,RoomRank rank,long now)=>
            CanGrantFromProfile(actor,target,rank)?Invite(actor,target,rank,now):0;
        public int Invite(string actor,string target,RoomRank rank,long now)
        {
            Tick(now);if(!CanGrant(actor,target,rank)||invites.Any(i=>i.State==RoleInviteState.Pending&&i.Target==target&&i.Rank==rank))return 0;
            if(invites.Count>=200){var old=invites.FirstOrDefault(i=>i.State!=RoleInviteState.Pending);if(old==null)return 0;invites.Remove(old);}
            var item=new RoleInvite{Id=++serial,Sender=actor,Target=target,Rank=rank,CreatedAt=now,ExpiresAt=checked(now+RoleLifetime),State=RoleInviteState.Pending};invites.Add(item);Record(actor,target,"invite:"+rank,now);return item.Id;
        }
        public bool Respond(string actor,int id,bool accept,long now)
        {
            Tick(now);var i=invites.Find(v=>v.Id==id);if(i==null||i.Target!=actor||i.State!=RoleInviteState.Pending)return false;
            if(!accept){i.State=RoleInviteState.Declined;Record(actor,i.Sender,"decline:"+i.Rank,now);return true;}
            if(!CanGrant(i.Sender,actor,i.Rank)){i.State=RoleInviteState.Unavailable;return false;}
            if(i.Rank==RoomRank.Member)membership.Add(actor);else ranks[actor]=i.Rank;i.State=RoleInviteState.Accepted;Record(i.Sender,actor,"grant:"+i.Rank,now);Tick(now);return true;
        }
        public bool Remove(string actor,string target,long now)
        {
            if(!CanModerate(actor,target)||RankOf(actor)<RoomRank.SuperAdmin||RankOf(target)==RoomRank.Visitor)return false;
            var previous=RankOf(target);if(previous==RoomRank.Member)membership.Remove(target);else ranks.Remove(target);Record(actor,target,"remove:"+previous,now);CancelFor(target,now);Tick(now);return true;
        }
        public bool Cancel(string actor,int id,long now)
        {
            Tick(now);var i=invites.Find(v=>v.Id==id);
            if(i==null||i.State!=RoleInviteState.Pending||(actor!=i.Sender&&actor!=Owner))return false;
            i.State=RoleInviteState.Cancelled;Record(actor,i.Target,"cancel:"+i.Rank,now);return true;
        }
        public void CancelFor(string target,long now)
        {
            foreach(var i in invites.Where(i=>i.State==RoleInviteState.Pending&&(i.Target==target||i.Sender==target)))
            {i.State=RoleInviteState.Cancelled;Record(i.Sender,i.Target,"cancel:"+i.Rank,now);}
        }
        public void Tick(long now)
        {
            foreach(var i in invites.Where(i=>i.State==RoleInviteState.Pending))
            {
                if(now>=i.ExpiresAt){i.State=RoleInviteState.Expired;Record(i.Sender,i.Target,"expire:"+i.Rank,now);}
                else if(!CanGrant(i.Sender,i.Target,i.Rank)){i.State=RoleInviteState.Unavailable;Record(i.Sender,i.Target,"unavailable:"+i.Rank,now);}
            }
        }
    }
}
