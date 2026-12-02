using System.Linq;
using Jalsa.Rules.Sessions;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private static string RankKey(RoomRank rank)=>rank==RoomRank.Owner?"roomOwnerLabel":rank==RoomRank.SuperAdmin?"roomSuperAdmin":rank==RoomRank.Admin?"roomAdmin":rank==RoomRank.Member?"roomRankMember":"roomRankVisitor";
        private static string InviteRankKey(RoomRank rank)=>rank==RoomRank.SuperAdmin?"roomInviteSuper":rank==RoomRank.Admin?"roomInviteAdmin":"inviteMember";
        private static string InviteMessageKey(RoomRank rank)=>rank==RoomRank.SuperAdmin?"roomInvitedSuper":rank==RoomRank.Admin?"roomInvitedAdmin":"invitedYou";
        private bool ActiveRoomStaff(PreviewRoom room)=>room==social.Room&&room.Staff("P1")&&!room.AbsentParticipants.Contains("P1")&&!room.IsRestricted("P1",ModerationNow);
        private bool KnownRoomPerson(PreviewRoom room,string person)=>!string.IsNullOrEmpty(person)&&(person=="P1"||person==room.Owner||social.People.ContainsKey(person)||room.DemoViewers.ContainsKey(person)||room.Authority.MemberIds().Contains(person));
        private bool CanInviteRoomRole(PreviewRoom room,string person,RoomRank rank)=>ActiveRoomStaff(room)&&KnownRoomPerson(room,person)&&!room.IsRestricted(person,ModerationNow)&&rank>room.Rank(person)&&
            room.Authority.CanGrantFromProfile("P1",person,rank);
        private bool CanReviewRoleInvite(PreviewRoom room,RoleInvite invite)=>ActiveRoomStaff(room)&&(invite.Sender=="P1"||room.Rank("P1")==RoomRank.Owner)&&invite.State==RoleInviteState.Pending;
        private bool SendRoleInvite(PreviewRoom room,string person,RoomRank rank)
        {
            if(!CanInviteRoomRole(room,person,rank)||room.Authority.InviteFromProfile("P1",person,rank,ModerationNow)==0){Toast(L("seatUnavailable"));return false;}
            Toast(L("invitationPreview"));return true;
        }
        private static string RemoveRankKey(RoomRank rank)=>rank==RoomRank.SuperAdmin?"roomRemoveSuper":rank==RoomRank.Admin?"roomRemoveAdmin":"roomRemoveMember";
        private void AddRoleActions(VisualElement body,PreviewRoom room,string person,System.Action onChanged=null)
        {
            if(!ActiveRoomStaff(room)||!KnownRoomPerson(room,person)||person=="P1")return;
            var authority=room.Authority;
            var rows=Box("room-role-actions");body.Add(rows);
            string previous=null;
            void Refresh()
            {
                authority.Tick(ModerationNow);
                var current=room.Rank(person);
                var pending=authority.Invitations.Where(i=>i.Target==person&&i.State==RoleInviteState.Pending).ToArray();
                var choices=new[]{RoomRank.Member,RoomRank.Admin,RoomRank.SuperAdmin}.Where(rank=>CanInviteRoomRole(room,person,rank)).ToArray();
                bool removable=ActiveRoomStaff(room)&&authority.RankOf("P1")>=RoomRank.SuperAdmin&&CanModerate(room,person)&&current>RoomRank.Visitor;
                string signature=current+"|"+string.Join(",",choices)+"|"+string.Join(",",pending.Select(i=>i.Id))+"|"+removable;
                if(previous==signature)return;
                previous=signature;rows.Clear();
                foreach(var rank in choices)
                {
                    var chosen=rank;var offer=pending.FirstOrDefault(i=>i.Rank==chosen);
                    if(offer==null)
                        rows.Add(RoomManagementRow(InviteRankKey(chosen),()=>{SendRoleInvite(room,person,chosen);Refresh();},"room-role-invite-"+chosen,icon:RoomIcon.Shield,navigation:false));
                    else
                    {
                        // Only the local preview can simulate a recipient reply. A real recipient
                        // uses Notifications; the sender never gains a role by sending an offer.
                        var status=RoomManagementRow(InviteRankKey(chosen),()=>{if(CanReviewRoleInvite(room,offer))RoleReplyPreview(room,offer);},"room-role-preview-"+chosen,L("roomRolePending"),icon:RoomIcon.Clock,navigation:false);
                        status.SetEnabled(CanReviewRoleInvite(room,offer));status.tooltip=L("roomRoleLocalReply");rows.Add(status);
                    }
                }
                if(removable)
                {
                    var expected=current;
                    rows.Add(RoomManagementRow(RemoveRankKey(expected),()=>{
                        // Never let a stale row revoke a different rank after an intervening change.
                        if(!ActiveRoomStaff(room)||room.Rank(person)!=expected||!CanModerate(room,person)||!authority.Remove("P1",person,ModerationNow)){Toast(L("seatUnavailable"));Refresh();return;}
                        room.MicSeats?.CancelFor(person);room.GameSeats?.CancelFor(person);
                        EnsureRoomSeats();Toast(L("roomRoleRemoved"));Refresh();
                    },"room-remove-role",danger:true,icon:RoomIcon.Shield,navigation:false));
                }
                rows.style.display=rows.childCount==0?DisplayStyle.None:DisplayStyle.Flex;
                if(rows.childCount>0)rows.Children().Last().AddToClassList("room-manage-last");
                onChanged?.Invoke();
            }
            Refresh();rows.schedule.Execute(Refresh).Every(1000);
        }
        private void RoleReplyPreview(PreviewRoom room,RoleInvite invite)
        {
            var sheet=RoomManagementSheet("seatPreviewReply");sheet.Add(Label(invite.Target+" • "+L(InviteMessageKey(invite.Rank)),"room-manage-name"));sheet.Add(Label(L("seatLocalOnly"),"legal"));
            foreach(bool accept in new[]{true,false})
            {
                bool decision=accept;
                sheet.Add(ActionButton(decision?"accept":"decline",()=>{
                    if(!CanReviewRoleInvite(room,invite)||room.IsRestricted(invite.Target,ModerationNow)||room.IsRestricted(invite.Sender,ModerationNow)||!room.Authority.Respond(invite.Target,invite.Id,decision,ModerationNow)){Toast(L("seatUnavailable"));return;}
                    EnsureRoomSeats();Show(CurrentRoute);OpenRoomManagedPerson(room,invite.Target);
                },decision?"primary":"secondary","room-role-reply-"+(decision?"accept":"decline")));
            }
            sheet.Add(RoomManagementRow("seatCancelInvite",()=>{
                if(!CanReviewRoleInvite(room,invite)||!room.Authority.Cancel("P1",invite.Id,ModerationNow)){Toast(L("seatUnavailable"));return;}
                OpenRoomManagedPerson(room,invite.Target);
            },"room-role-cancel-"+invite.Rank,icon:RoomIcon.Close,navigation:false));
        }
        private void AddIncomingSeatInvite()
        {
            var room=social.Room;var root=app;
            var card=Box("room-incoming-invite");card.name="room-incoming-invite";card.style.display=DisplayStyle.None;root.Add(card);
            SeatInvite shown=null;SeatRoster shownRoster=null;
            void Refresh()
            {
                if(room!=social.Room||app!=root)return;
                var micRoster=room.MicSeats;var gameRoster=room.GameSeats;
                // Tick only a roster with an incoming pending offer; no global layout polling.
                if(micRoster.Invitations.Any(i=>i.Target=="P1"&&i.Status==SeatInviteStatus.Pending))micRoster.Tick(SeatNow);
                if(gameRoster.Invitations.Any(i=>i.Target=="P1"&&i.Status==SeatInviteStatus.Pending))gameRoster.Tick(SeatNow);
                var mic=micRoster.Invitations.FirstOrDefault(i=>i.Target=="P1"&&i.Status==SeatInviteStatus.Pending);
                var game=gameRoster.Invitations.FirstOrDefault(i=>i.Target=="P1"&&i.Status==SeatInviteStatus.Pending);
                var chosen=mic??game;bool isGame=mic==null;var roster=isGame?gameRoster:micRoster;
                if(chosen==null){if(shown!=null){shown=null;shownRoster=null;card.Clear();card.style.display=DisplayStyle.None;}return;}
                if(ReferenceEquals(shown,chosen)&&ReferenceEquals(shownRoster,roster))return;
                shown=chosen;shownRoster=roster;card.Clear();card.style.display=DisplayStyle.Flex;
                card.Add(Label(ChatAuthor(chosen.Sender)+" • "+L(isGame?"seatInviteGame":"seatInviteMic")+" "+(chosen.Seat+1),"room-manage-name"));
                var actions=Box("ref-invite-actions");
                foreach(bool accept in new[]{false,true})
                {
                    bool decision=accept;
                    actions.Add(ActionButton(decision?"accept":"decline",()=>{
                        if(room!=social.Room||app!=root||roster!=(isGame?room.GameSeats:room.MicSeats))return;
                        if((decision&&!isGame&&room.GameSeats.SeatOf("P1")>=0)||!roster.Respond("P1",chosen.Id,decision,SeatNow))
                        {Toast(L("seatUnavailable"));Refresh();return;}
                        if(!decision){Refresh();return;}
                        if(isGame&&!roster.Playing)room.MicSeats.Leave("P1",SeatNow);
                        social.SelfOnMic=room.MicSeats.SeatOf("P1")>=0;room.LocalMicMuted=true;
                        // Actual admission changes the seating tree; retain existing route behavior.
                        Show(CurrentRoute);
                    },decision?"ref-accept":"ref-decline","room-incoming-"+(decision?"accept":"decline")));
                }
                card.Add(actions);FadeRoomElement(card,.2f,.18f);
            }
            Refresh();root.schedule.Execute(Refresh).Every(500);
        }
    }
}
