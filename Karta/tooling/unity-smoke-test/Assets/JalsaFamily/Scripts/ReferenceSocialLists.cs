using System.Linq;
using Jalsa.Rules.Sessions;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private int PendingInvitations
        {
            get {foreach(var room in social.Rooms)room.Authority.Tick(ModerationNow);return social.Rooms.Sum(r=>r.Authority.Invitations.Count(i=>i.Target=="P1"&&i.State==RoleInviteState.Pending));}
        }
        private void OpenOwnRoom(){if(social.HasOwnRoom)OpenPreviewRoom(social.Rooms[0]);else Show(UiRoute.CreateRoom);}

        private VisualElement ReferenceCover(string text,bool circular=false)
        {
            var cover=Label(text,circular?"ref-avatar":"ref-cover");cover.languageDirection=LanguageDirection.LTR;return cover;
        }

        private void RoomsReference(VisualElement page)
        {
            page.AddToClassList("rooms-directory");
            var mine=Button("",OpenOwnRoom,"ref-own-room",social.HasOwnRoom?"rooms-my-room":"rooms-create");
            mine.Add(ReferenceCover(social.HasOwnRoom?"P1":"+"));
            var ownCopy=Box("ref-copy");ownCopy.Add(Label(L(social.HasOwnRoom?"myRoom":"create"),"ref-title"));
            ownCopy.Add(Label(L(social.HasOwnRoom?"yourRoomReady":"createRoomHint"),"ref-sub"));mine.Add(ownCopy);
            mine.Add(new SymbolElement(UiSymbol.Back,16){Mirror=Language!=UiLanguage.Darija,Ink=new Color32(150,145,159,255)});page.Add(mine);

            page.Add(Label(L("followingInRooms"),"ref-section-title"));var people=Box("ref-people");
            foreach(var person in social.People.Values)
            {
                if(!person.Following)continue;var room=social.Rooms.Find(r=>r.Owner==person.Id);if(room==null)continue;
                var target=room;var card=Button("",()=>OpenPreviewRoom(target),"ref-person","active-person-"+person.Id);
                card.Add(ReferenceCover(person.Id,true));card.Add(Label(person.Id,"ref-person-name"));people.Add(card);
            }
            page.Add(people);
            var list=Box();list.name="room-list";
            var tabs=Box("ref-tabs");
            foreach(var tab in new[]{"joined","followed","recents"})
            {string value=tab;tabs.Add(ActionButton(tab,()=>{SelectRoomTab(value);},social.RoomTab==tab?"ref-pill active":"ref-pill","rooms-tab-"+tab));}
            page.Add(tabs);
            var tools=Box("ref-tools");tools.Add(ActionButton("discover",()=>{SelectRoomTab("discover");},social.RoomTab=="discover"?"ref-link active":"ref-link","rooms-tab-discover"));
            tools.Add(ActionButton("joinCode",JoinByCode,"ref-link","rooms-code"));page.Add(tools);
            page.Add(list);
            void SelectRoomTab(string value)
            {
                if(social.RoomTab==value)return;
                social.RoomTab=value;RenderRooms();
            }
            void RenderRooms()
            {
                foreach(var value in new[]{"joined","followed","recents","discover"})
                    page.Q<Button>("rooms-tab-"+value)?.EnableInClassList("active",social.RoomTab==value);
                list.Clear();
                var rooms=social.RoomTab=="recents"?social.RecentRooms.Select(id=>social.Rooms.Find(r=>r.Id==id)).Where(r=>r!=null):social.Rooms.AsEnumerable();
                int count=0;
                foreach(var room in rooms)
                {
                    if(room.Owner=="P1"||social.RoomTab=="followed"&&!room.Following||social.RoomTab=="joined"&&room.Rank("P1")<RoomRank.Member)continue;
                    var target=room;var card=Box("ref-room-card");card.name="room-card-"+room.Id;
                    var enter=Button("",()=>OpenPreviewRoom(target),"ref-room-entry","room-enter-"+room.Id);
                    enter.tooltip=PreviewRoomTitle(room);
                    enter.Add(ReferenceCover(room.Owner));var copy=Box("ref-copy");copy.Add(Label(PreviewRoomTitle(room),"ref-title"));
                    copy.Add(Label(L(room.Private?"roomClosed":"roomPreviewSub"),"ref-sub"));copy.Add(Label(L(GameKey(room.Game)),"ref-tag"));enter.Add(copy);card.Add(enter);
                    var side=Box("ref-room-side");side.Add(ActionButton(room.Following?"unfollow":"follow",()=>{target.Following=!target.Following;RenderRooms();},"ref-follow","room-follow-"+room.Id));
                    side.Add(Label(L("sample"),"ref-time"));card.Add(side);list.Add(card);count++;
                }
                if(count==0){var empty=Label(L("emptyRoomList"),"social-empty");empty.name="rooms-empty";list.Add(empty);}
            }
            RenderRooms();
            page.Add(Label(L("previewShort"),"ref-footnote"));
        }

        private Button ReferenceMessageRow(string title,string subtitle,UiSymbol icon,System.Action action,string id,int badge=0)
        {
            var button=Button("",action,"ref-message-row",id);var circle=Box("ref-system-avatar");circle.Add(new SymbolElement(icon,25){Ink=Color.white});button.Add(circle);
            var copy=Box("ref-copy");copy.Add(Label(title,"ref-title"));copy.Add(Label(subtitle,"ref-sub"));button.Add(copy);
            if(badge>0)button.Add(Label(badge.ToString(),"ref-count"));return button;
        }

        private void MessagesReference(VisualElement page)
        {
            var tabs=Box("ref-message-tabs");foreach(var tab in new[]{"messages","contacts"})
            {string value=tab;tabs.Add(ActionButton(tab,()=>{social.MessageTab=value;Show(UiRoute.Messages);},social.MessageTab==tab?"ref-tab-label active":"ref-tab-label","messages-tab-"+tab));}page.Add(tabs);
            var filters=Box("ref-tabs");foreach(var filter in new[]{"allMessages","unread","friends"})
            {string value=filter;filters.Add(ActionButton(filter,()=>{social.MessageFilter=value;Show(UiRoute.Messages);},social.MessageFilter==filter?"ref-pill active":"ref-pill","messages-filter-"+filter));}page.Add(filters);
            if(social.MessageTab=="messages")
            {
                page.Add(ReferenceMessageRow(L("interactionNotifications"),L("invitationSummary"),UiSymbol.Bell,()=>Show(UiRoute.Requests),"messages-requests",PendingInvitations));
                page.Add(ReferenceMessageRow(L("myChatRooms"),L("followedRoomsSummary"),UiSymbol.Home,()=>Show(UiRoute.Rooms),"messages-rooms"));
            }
            RenderContactRows(page,social.MessageTab=="contacts");
            page.Add(Label(L("previewShort"),"ref-footnote"));
        }

        private void RenderContactRows(VisualElement target,bool contacts)
        {
            int count=0;
            foreach(var person in social.People.Values)
            {
                if(!contacts&&!person.CanMessage&&person.DraftMessages.Count==0)continue;
                if(social.MessageFilter=="unread"&&!person.Unread||social.MessageFilter=="friends"&&!person.Friend)continue;
                var contact=person;var row=Button("",()=>{if(contacts){social.Person=contact.Id;Show(UiRoute.PersonProfile);}else OpenConversation(contact.Id);},"ref-message-row","conversation-"+person.Id);
                row.Add(ReferenceCover(person.Id,true));var copy=Box("ref-copy");copy.Add(Label(person.Id,"ref-title"));
                copy.Add(Label(contacts?Relation(person):person.DraftMessages.Count>0?L("draftLabel")+": "+person.DraftMessages[person.DraftMessages.Count-1]:L("sampleMessage"),"ref-sub"));row.Add(copy);
                var meta=Box("ref-message-meta");meta.Add(Label(L("sample"),"ref-time"));if(person.Unread)meta.Add(Label("1","ref-count"));row.Add(meta);target.Add(row);count++;
            }
            if(count==0)target.Add(Label(L("noMessages"),"social-empty"));
        }

        private void RequestsReference(VisualElement page)
        {
            page.Add(Label(L("allMessages"),"ref-section-title"));
            foreach(var room in social.Rooms)
            {
                var target=room;room.Authority.Tick(ModerationNow);
                foreach(var invite in room.Authority.Invitations.Where(i=>i.Target=="P1").OrderByDescending(i=>i.CreatedAt))
                {
                    var item=Box("ref-notification");string suffix=invite.Rank==RoomRank.Member?room.Id:room.Id+"-"+invite.Rank;
                    item.name="membership-invite-"+suffix;
                    var row=Box("ref-invite-header");row.Add(ReferenceCover(invite.Sender,true));var copy=Box("ref-copy");
                    copy.Add(Label(invite.Sender,"ref-title"));copy.Add(Label(L(InviteMessageKey(invite.Rank)),"ref-sub"));
                    copy.Add(Label(System.DateTimeOffset.FromUnixTimeSeconds(invite.CreatedAt).ToLocalTime().ToString("dd-MM HH:mm"),"ref-time"));row.Add(copy);
                    var cover=RoomCover(room,"ref-cover ref-game-cover");row.Add(cover);item.Add(row);
                    var actions=Box("ref-invite-actions");item.Add(actions);
                    void Refresh()
                    {
                        target.Authority.Tick(ModerationNow);actions.Clear();
                        if(invite.State==RoleInviteState.Pending)
                        {
                            foreach(bool accept in new[]{false,true})
                            {
                                bool decision=accept;actions.Add(ActionButton(decision?"accept":"decline",()=>{
                                    bool ok=!target.IsRestricted("P1",ModerationNow)&&!target.IsRestricted(invite.Sender,ModerationNow)&&target.Authority.Respond("P1",invite.Id,decision,ModerationNow);
                                    if(ok&&decision&&invite.Rank==RoomRank.Member)target.Joined=true;
                                    if(invite.Rank==RoomRank.Member)target.Invitation=ok?(decision?"accepted":"declined"):"expired";
                                    if(!ok)Toast(L("roomInviteUnavailable"));
                                    Refresh();
                                },decision?"ref-accept":"ref-decline","membership-"+(decision?"accept-":"decline-")+suffix));
                            }
                        }
                        else actions.Add(Label(L(invite.State==RoleInviteState.Expired?"expired":invite.State==RoleInviteState.Unavailable||invite.State==RoleInviteState.Cancelled?"roomInviteUnavailable":"processed"),"ref-processed"));
                    }
                    Refresh();var last=invite.State;item.schedule.Execute(()=>{target.Authority.Tick(ModerationNow);if(last!=invite.State){last=invite.State;Refresh();}}).Every(1000);
                    page.Add(item);
                }
                if(!room.Authority.Invitations.Any(i=>i.Target=="P1"&&i.Rank==RoomRank.Member)&&room.Invitation!="none")
                {
                    var item=Box("ref-notification");item.name="membership-invite-"+room.Id;
                    var row=Box("ref-invite-header");row.Add(ReferenceCover(room.Owner,true));var copy=Box("ref-copy");copy.Add(Label(room.Owner,"ref-title"));copy.Add(Label(L("invitedYou"),"ref-sub"));copy.Add(Label(L("sampleTime"),"ref-time"));row.Add(copy);item.Add(row);
                    item.Add(Label(L(room.Invitation=="expired"?"expired":"processed"),"ref-processed"));page.Add(item);
                }
            }
            page.Add(Label(L("previewShort"),"ref-footnote"));
        }
    }
}
