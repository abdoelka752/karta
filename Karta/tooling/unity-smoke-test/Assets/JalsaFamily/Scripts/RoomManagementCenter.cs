using System;
using System.Collections.Generic;
using System.Linq;
using Jalsa.Rules.Sessions;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        // Local fixture presence, not a connection service. Use the same provisioned roster
        // as the seat commands; registered membership is independent of presence.
        private bool RoomPresent(PreviewRoom room,string id)=>!room.AbsentParticipants.Contains(id)&&!room.IsRestricted(id,ModerationNow)&&
            (room.MicSeats?.IsPresent(id)==true||room.GameSeats?.IsPresent(id)==true);
        private string RoomDirectoryName(string id)=>id=="P1"?L("you"):RoomProfileDetails(id)?.DisplayName??id;
        private bool SetManagedMicLock(PreviewRoom room,int seat)
        {
            if(!CanManageMicSettings(room,seat))return false;
            var roster=room.MicSeats;ProvisionRoster(roster,false);if(!CanManageMicSettings(room,seat))return false;bool locked=!roster.IsLocked(seat);
            if(!roster.SetLocked("P1",seat,locked,SeatNow))return false;
            room.Authority.Record("P1","mic-"+(seat+1),locked?"lock-mic":"unlock-mic",ModerationNow);return true;
        }
        private void OpenRoomManagedPerson(PreviewRoom room,string id)
        {
            if(!ActiveRoomStaff(room))return;
            EnsureRoomSeats();
            if(RoomPresent(room,id)){RoomParticipantActions(id);return;}
            if(!KnownRoomPerson(room,id))return;
            // An offline registered member can still be demoted. Do not expose live
            // seat actions or simulate their presence by opening the participant sheet.
            var sheet=RoomManagementSheet("seatParticipant");sheet.AddToClassList("room-directory-sheet");
            var body=RoomManagementScroll(sheet);
            var hero=Box("room-manage-person");hero.Add(RoomProfilePortrait(id,34));var copy=Box("room-manage-copy");
            copy.Add(Label(RoomDirectoryName(id),"room-manage-name"));var rankStatus=Label(L(RankKey(room.Rank(id)))+" • "+L("roomNotPresent"),"room-manage-note");copy.Add(rankStatus);hero.Add(copy);body.Add(hero);
            var group=Box("room-manage-group");AddRoleActions(group,room,id,()=>rankStatus.text=L(RankKey(room.Rank(id)))+" • "+L("roomNotPresent"));AddRoomManagementGroup(body,group);
        }
        private void RoomManagementCenter()
        {
            var room=social.Room;if(!ActiveRoomStaff(room))return;EnsureRoomSeats();var authority=room.Authority;authority.Tick(ModerationNow);
            var sheet=RoomManagementSheet("roomManagementCenter");sheet.AddToClassList("room-directory-sheet");
            var body=RoomManagementScroll(sheet);
            var capacity=Box("room-manage-card");capacity.Add(Label(L("roomCapacityTitle"),"room-manage-name"));
            foreach(var rank in new[]{RoomRank.SuperAdmin,RoomRank.Admin})
            {
                int max=rank==RoomRank.SuperAdmin?authority.SuperAdminCapacity:authority.AdminCapacity;
                var chosen=rank;var count=authority.Count(rank);
                capacity.Add(RoomManagementRow(RankKey(rank),()=>RoomDirectorySheet(chosen==RoomRank.Admin?3:4),"room-capacity-"+rank,count+" / "+max,icon:RoomIcon.Shield));
                capacity.Add(Label(L("roomFreePositions")+": "+authority.Remaining(rank),"room-manage-note"));
            }
            body.Add(capacity);
            var links=Box("room-manage-group");links.Add(RoomManagementRow("roomParticipantsTitle",()=>RoomDirectorySheet(0),"room-management-participants",icon:RoomIcon.People));
            links.Add(RoomManagementRow("members",()=>RoomDirectorySheet(1),"room-management-members",RegisteredRoomMembers(room).Length.ToString(),icon:RoomIcon.People));
            links.Add(RoomManagementRow("roomAllViewers",()=>RoomDirectorySheet(2),"room-management-viewers",RoomViewerIds().Length.ToString(),icon:RoomIcon.People));
            links.Add(RoomManagementRow("roomRoleInvites",RoomOutgoingRoleInvites,"room-management-invites",icon:RoomIcon.Chat));
            links.Add(RoomManagementRow("roomRestrictions",RoomRestrictionsSheet,"room-management-restrictions",icon:RoomIcon.Ban));
            links.Add(RoomManagementRow("roomAuditTitle",RoomAuditSheet,"room-management-audit",icon:RoomIcon.Clock));
            AddRoomManagementGroup(body,links);body.Add(Label(L("roomModerationLocal"),"room-manage-note"));
        }
        // Recycle UI Toolkit containers. The callback reads the current bound ID rather
        // than closing over the original list index, which can change after search/scroll.
        private ListView RoomDirectoryList<T>(List<T> source,Func<VisualElement> make,Action<VisualElement,T> bind,float height)
        {
            var list=new ListView {makeItem=make,bindItem=(element,index)=>{if(index>=0&&index<source.Count)bind(element,source[index]);},
                unbindItem=(element,index)=>{element.userData=null;element.Clear();},fixedItemHeight=height,
                virtualizationMethod=CollectionVirtualizationMethod.FixedHeight,selectionType=SelectionType.None};
            list.itemsSource=source;list.AddToClassList("room-directory-list");return list;
        }
        private string[] RoomDirectoryIds(PreviewRoom room,int filter)
        {
            var present=social.People.Keys.Concat(room.AudienceIds).Concat(new[]{"P1",room.Owner}).Distinct().Where(id=>RoomPresent(room,id));
            IEnumerable<string> ids;
            switch(filter)
            {
                case 1: ids=RegisteredRoomMembers(room);break;
                case 2: ids=RoomViewerIds();break;
                case 3: ids=RegisteredRoomMembers(room).Where(id=>room.Rank(id)==RoomRank.Admin);break;
                case 4: ids=RegisteredRoomMembers(room).Where(id=>room.Rank(id)==RoomRank.SuperAdmin);break;
                default: ids=present;break;
            }
            return ids.Where(id=>!string.IsNullOrEmpty(id)&&!id.StartsWith("computer-",StringComparison.Ordinal)).Distinct(StringComparer.Ordinal)
                .OrderByDescending(id=>room.Rank(id)).ThenByDescending(id=>RoomPresent(room,id)).ThenBy(id=>RoomDirectoryName(id),StringComparer.OrdinalIgnoreCase).ThenBy(id=>id,StringComparer.Ordinal).ToArray();
        }
        private void RoomDirectorySheet(int filter)
        {
            var room=social.Room;if(!ActiveRoomStaff(room))return;EnsureRoomSeats();
            var sheet=RoomManagementSheet("roomParticipantsTitle");sheet.AddToClassList("room-directory-sheet");
            var keys=new[]{"roomParticipantsTitle","members","roomMicSpectator","roomAdmin","roomSuperAdmin"};
            var choices=keys.Select(k=>L(k)).ToList();
            var drop=new DropdownField(choices,filter){name="room-directory-filter"};drop.AddToClassList("room-directory-filter");sheet.Add(drop);
            sheet.Add(Label(L("roomSearchPeople"),"room-manage-note"));
            var search=new TextField{name="room-directory-search",maxLength=64};BindInputDirection(search);sheet.Add(search);
            var total=Label("","room-manage-note");total.name="room-directory-count";sheet.Add(total);
            var source=new List<string>();
            ListView list=RoomDirectoryList(source,()=>{
                Button button=null;button=Button("",()=>{if(button.userData is string id&&ActiveRoomStaff(room))OpenRoomManagedPerson(room,id);},"room-audience-row room-directory-row");return button;
            },(element,id)=>{
                element.Clear();element.userData=id;element.name="room-directory-person-"+id;
                element.Add(RoomProfilePortrait(id,34));var copy=Box("room-manage-copy");
                copy.Add(Label(RoomDirectoryName(id),"room-manage-name room-directory-line"));
                var status=RoomPresent(room,id)?RoomPersonStatus(room,id):L(RankKey(room.Rank(id)))+" • "+L("roomNotPresent");
                copy.Add(Label(id+" • "+status,"room-manage-note room-directory-line"));element.Add(copy);
                element.Add(new RoomGlyph(Language==UiLanguage.Darija?RoomIcon.ChevronLeft:RoomIcon.ChevronRight,15){Ink=new Color(0.48f,0.31f,0.62f)});
            },64f);list.name="room-directory-list";sheet.Add(list);
            var back=RoomManagementRow("roomManagementCenter",RoomManagementCenter,"room-directory-back",icon:RoomIcon.Shield);sheet.Add(back);
            void Refresh()
            {
                var query=(search.value??"").Trim();source.Clear();source.AddRange(RoomDirectoryIds(room,drop.index).Where(id=>query.Length==0||id.IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0||RoomDirectoryName(id).IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0));
                total.text=L("roomResults")+": "+source.Count;list.RefreshItems();
            }
            drop.RegisterValueChangedCallback(_=>Refresh());search.RegisterValueChangedCallback(_=>Refresh());Refresh();
        }
        private void RoomOutgoingRoleInvites()
        {
            var room=social.Room;if(!ActiveRoomStaff(room))return;var authority=room.Authority;
            var sheet=RoomManagementSheet("roomRoleInvites");sheet.AddToClassList("room-directory-sheet");
            var note=Label("","room-manage-note");sheet.Add(note);var source=new List<RoleInvite>();
            var list=RoomDirectoryList(source,()=>{
                Button b=null;b=Button("",()=>{if(b.userData is RoleInvite i&&CanReviewRoleInvite(room,i))OpenRoomManagedPerson(room,i.Target);},"room-audience-row room-directory-row");return b;
            },(element,invite)=>{
                element.Clear();element.userData=invite;element.name="room-outgoing-role-"+invite.Id;
                element.Add(RoomProfilePortrait(invite.Target,32));var copy=Box("room-manage-copy");copy.Add(Label(RoomDirectoryName(invite.Target)+" • "+L(RankKey(invite.Rank)),"room-manage-name room-directory-line"));
                copy.Add(Label(L("pending")+" • "+DateTimeOffset.FromUnixTimeSeconds(invite.ExpiresAt).ToLocalTime().ToString("HH:mm:ss"),"room-manage-note room-directory-line"));element.Add(copy);
            },64f);sheet.Add(list);sheet.Add(RoomManagementRow("roomManagementCenter",RoomManagementCenter,"room-invites-back",icon:RoomIcon.Shield));
            void Refresh()
            {
                if(!ActiveRoomStaff(room))return;authority.Tick(ModerationNow);
                var next=authority.Invitations.Where(i=>CanReviewRoleInvite(room,i)).OrderByDescending(i=>i.Id).ToArray();
                if(!source.SequenceEqual(next)){source.Clear();source.AddRange(next);list.RefreshItems();}
                note.text=L("pending")+": "+source.Count;
            }
            Refresh();sheet.schedule.Execute(Refresh).Every(1000);
        }
        private string AuditActionLabel(string action)
        {
            var parts=action.Split(':');if(parts.Length==2&&Enum.TryParse<RoomRank>(parts[1],out var rank))
            {
                var key="roomAuditRole"+parts[0];return L(key)+" • "+L(RankKey(rank));
            }
            switch(action)
            {
                case "mute":return L("roomForceMute");case "allow-mic":return L("roomAllowMic");case "lower-mic":return L("roomLowerMic");
                case "lock-mic":return L("roomMicLock");case "unlock-mic":return L("roomMicUnlock");case "lift-restriction":return L("roomLiftRestriction");case "return-preview":return L("roomPreviewReturn");
                case "roomRemovePerson":case "roomKickDay":case "roomBanPerson":return L(action);default:return action;
            }
        }
        private void RoomAuditSheet()
        {
            var room=social.Room;if(!ActiveRoomStaff(room))return;room.Authority.Tick(ModerationNow);
            var sheet=RoomManagementSheet("roomAuditTitle");sheet.AddToClassList("room-directory-sheet");
            var source=room.Authority.AuditEntries.Reverse().ToList();sheet.Add(Label(L("roomAuditLocal")+" • "+source.Count,"room-manage-note"));
            var list=RoomDirectoryList(source,()=>Box("room-manage-card room-audit-row"),(element,entry)=>{
                element.Clear();element.Add(Label(AuditActionLabel(entry.Action),"room-manage-name room-directory-line"));
                element.Add(Label(entry.Actor+" ("+L(RankKey(entry.ActorRank))+") → "+entry.Target,"room-manage-note room-directory-line"));
                element.Add(Label(DateTimeOffset.FromUnixTimeSeconds(entry.At).ToLocalTime().ToString("dd-MM-yyyy HH:mm:ss"),"room-manage-note room-directory-line"));
            },86f);list.name="room-audit-list";sheet.Add(list);sheet.Add(RoomManagementRow("roomManagementCenter",RoomManagementCenter,"room-audit-back",icon:RoomIcon.Shield));
        }
    }
}
