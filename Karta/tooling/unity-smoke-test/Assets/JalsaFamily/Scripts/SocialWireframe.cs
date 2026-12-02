using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private SocialPreviewState social=new SocialPreviewState();
        
        internal SocialPreviewState Preview=>social;
        internal void ResetSocialPreview(){social=new SocialPreviewState();roomName="";privateRoom=false;homeEventIndex=0;roomApplicationPaused=false;roomRefreshAfterPause=false;}
        private UiRoute conversationReturn=UiRoute.Messages;
        private bool IsSocialRoute(UiRoute route)=>route==UiRoute.Home||route==UiRoute.Rooms||route==UiRoute.Profile||route==UiRoute.PersonProfile||route==UiRoute.Friends||route==UiRoute.Messages||route==UiRoute.Conversation||route==UiRoute.Requests;
        private string PreviewRoomTitle(PreviewRoom room)=>!string.IsNullOrWhiteSpace(room.Name)?room.Name:room.Owner=="P1"?(string.IsNullOrWhiteSpace(roomName)?L("myRoom"):roomName):L("roomOf")+" "+room.Owner;
        private void OpenPreviewRoom(PreviewRoom room,System.Action opened=null)
        {
            if(!CanEnterRoomSession(room)){Toast(L(RoomEntryFailure(room)));return;}
            if(!string.IsNullOrEmpty(social.ListeningRoom)&&social.ListeningRoom!=room.Id)
            {
                string previous=social.ListeningRoom;
                var sheet=Sheet("switchRoomSession");sheet.Add(Label(L("oneRoomSession"),"sub"));
                sheet.Add(ActionButton("confirm",()=>
                {
                    // A stale confirmation cannot leave a newer session or a now restricted target.
                    if(sheet.parent!=overlay||social.ListeningRoom!=previous)return;
                    if(!CanEnterRoomSession(room)){Toast(L(RoomEntryFailure(room)));return;}
                    EndRoomSession(false);OpenPreviewRoom(room,opened);
                },"primary wide-button","room-switch-confirm"));return;
            }
            if(social.ListeningRoom==room.Id)
            {
                if(social.RoomMinimized||!IsRoomScreen(CurrentRoute)||social.ActiveRoom!=room.Id)RestoreRoomSession();
                if(social.ListeningRoom==room.Id&&IsRoomScreen(CurrentRoute))opened?.Invoke();
                return;
            }
            social.SelfOnMic=false;social.MicGranted=false;
            // Explicit re-entry after a voluntary leave; bans are checked above.
            room.AbsentParticipants.Remove(LocalRoomPerson);
            social.ActiveRoom=room.Id;SelectedGame=room.Game;host=room.Owner==LocalRoomPerson;
            hasSeat=room.GameSeats?.SeatOf(LocalRoomPerson)>=0;
            social.ListeningRoom=room.Id;social.RoomMinimized=false;social.RoomResumeRoute=RoomEntryRoute(room);
            TickRoomSession(room);
            social.RecentRooms.Remove(room.Id);social.RecentRooms.Insert(0,room.Id);
            Show(social.RoomResumeRoute);
            opened?.Invoke();
        }
        private VisualElement SocialPanel(string title,string note=null)
        {
            var panel=Box("social-panel");panel.Add(Label(title,"social-title"));
            if(note!=null)panel.Add(Label(note,"social-note"));return panel;
        }
        private Button SocialAction(string key,System.Action action,string id="",bool primary=false)=>ActionButton(key,action,primary?"primary social-action":"secondary social-action",id);

        private void HomeWire(VisualElement page)
        {
            app.AddToClassList("home-polish");
            app.AddToClassList("home-star");
            app.AddToClassList("home-art");
            BuildHomeEvents(page);
            page.Add(Label(L("games"),"home-section-title"));
            var grid=Box("grid");
            foreach(var game in Games)
            {
                var selected=game;var tile=Button("",()=>{SelectedGame=selected;Show(UiRoute.GameSetup);},"social-game","game-"+GameKey(game));
                tile.AddToClassList("home-game-banner");tile.style.backgroundImage=HomeTexture(GameKey(game));tile.tooltip=L(GameKey(game));
                tile.Add(Label(game==UiRoute.Draughts?L("shortDraughts"):L(GameKey(game)),"social-game-name"));grid.Add(tile);
            }
            page.Add(grid);
            page.Add(Label(L("previewShort"),"home-preview-note"));
        }

        private void DailyTasksSheet()
        {
            var sheet=Sheet("dailyTasks");sheet.AddToClassList("tasks-reference");
            var scroll=new ScrollView(ScrollViewMode.Vertical){verticalScrollerVisibility=ScrollerVisibility.Hidden};sheet.Add(scroll);
            var panel=Box("tasks-paper");scroll.Add(panel);
            panel.Add(Label(L("dailyTasksSummary"),"tasks-summary"));
            var reset=Box("tasks-reset");reset.Add(new SymbolElement(UiSymbol.Bell,16){Ink=new Color32(111,125,224,255)});reset.Add(Label(L("dailyReset"),"tasks-reset-copy"));panel.Add(reset);
            var tasks=Box();tasks.name="daily-task-list";
            foreach(var key in new[]{"taskPlayOne","taskPlayTwo","taskWinOne"})
            {
                var task=Button("",()=>{overlay?.RemoveFromHierarchy();overlay=null;Show(UiRoute.Home);},"tasks-row","task-"+key);
                var icon=Box("tasks-icon");icon.Add(new SymbolElement(key=="taskWinOne"?UiSymbol.Trophy:UiSymbol.Dice,23){Ink=new Color32(116,130,232,255)});task.Add(icon);
                var copy=Box("tasks-copy");copy.Add(Label(L(key),"tasks-name"));copy.Add(Label("\u20660 / 1\u2069 • "+L("sample"),"tasks-progress"));task.Add(copy);
                var reward=Box("tasks-reward");reward.Add(new SymbolElement(UiSymbol.Coin,15){Ink=new Color32(223,170,42,255)});reward.Add(Label("+50","tasks-coins"));task.Add(reward);task.Add(Label(Language==UiLanguage.Darija?"‹":"›","tasks-chevron"));tasks.Add(task);
            }
            panel.Add(tasks);scroll.Add(Label(L("dailyTasksPreview"),"tasks-disclaimer"));
        }

        private void EventsSheet()
        {
            var sheet=Sheet("events");sheet.AddToClassList("home-detail-sheet");
            var empty=Box("home-event-empty");empty.name="events-placeholder";
            empty.Add(new SymbolElement(UiSymbol.Trophy,34){Ink=new Color32(150,115,181,255)});
            empty.Add(Label(L(HomeEventKeys[homeEventIndex]),"social-title"));
            empty.Add(Label(L(HomeEventKeys[homeEventIndex]+"Info"),"social-note"));
            empty.Add(Label(L("eventsPreview"),"social-note"));sheet.Add(empty);
        }

        private void ProfileWire(VisualElement page)
        {
            AccountReference(page);
        }

        private string Relation(PreviewPerson person)=>person.Blocked?L("blocked"):person.Friend?L("mutualFollow"):person.Following?L("followingPerson"):person.FollowsYou?L("followsYou"):L("noRelation");
        private void PersonWire(VisualElement page)
        {
            var person=social.Contact;var identity=SocialPanel(person.Id,L("sampleIdentity"));
            var portrait=Box("unified-profile-portrait");portrait.Add(RoomProfilePortrait(person.Id,48));
            AddTierFrame(portrait,person.Profile?.Level,72,false);identity.Insert(0,portrait);page.Add(identity);
            page.Add(Label(Relation(person),"social-status"));
            var follow=SocialAction(person.Following?"unfollow":"follow",()=>{if(person.Blocked)return;person.Following=!person.Following;Show(CurrentRoute);},"person-follow",true);follow.SetEnabled(!person.Blocked);page.Add(follow);
            if(person.Friend&&!person.Blocked)page.Add(SocialAction("invitePlay",()=>InvitePlay(person),"person-invite-play"));
            page.Add(SocialAction("privateText",()=>OpenConversation(person.Id),"person-chat"));
            var room=social.Rooms.Find(r=>r.Owner==person.Id);
            if(room!=null){var panel=SocialPanel(PreviewRoomTitle(room));panel.Add(SocialAction("enterRoom",()=>OpenPreviewRoom(room),"person-room"));page.Add(panel);}
            page.Add(SocialAction(person.Blocked?"unblock":"block",()=>{person.Blocked=!person.Blocked;Show(CurrentRoute);},"person-block"));
            page.Add(Label(L("dmRule"),"social-note"));
        }

        private void FriendsWire(VisualElement page)
        {
            var tabs=Box("chips social-tabs");foreach(var tab in new[]{"friends","followingCount","followers"})
            {var value=tab;tabs.Add(ActionButton(tab,()=>{social.FriendTab=value;Show(UiRoute.Friends);},social.FriendTab==tab?"selected":"","friends-tab-"+tab));}page.Add(tabs);
            page.Add(Label(L("sampleIdentity"),"social-note"));int count=0;
            foreach(var person in social.People.Values)
            {
                if(social.FriendTab=="friends"&&!person.Friend||social.FriendTab=="followingCount"&&!person.Following||social.FriendTab=="followers"&&!person.FollowsYou)continue;
                count++;var contact=person;var panel=SocialPanel(person.Id,Relation(person));panel.name="friend-"+person.Id;
                var row=Actions(panel);row.Add(SocialAction("viewProfile",()=>{social.Person=contact.Id;Show(UiRoute.PersonProfile);},"friend-profile-"+person.Id));
                var follow=SocialAction(person.Following?"unfollow":"follow",()=>{if(contact.Blocked)return;contact.Following=!contact.Following;Show(CurrentRoute);},"friend-follow-"+person.Id,true);follow.SetEnabled(!person.Blocked);row.Add(follow);
                if(person.CanMessage){panel.Add(SocialAction("privateText",()=>OpenConversation(contact.Id),"friend-chat-"+person.Id));panel.Add(SocialAction("invitePlay",()=>InvitePlay(contact),"friend-invite-"+person.Id));}
                page.Add(panel);
            }
            if(count==0)page.Add(Label(L("emptyRelations"),"social-note"));
        }

        private void InvitePlay(PreviewPerson person)
        {
            if(!person.Friend||person.Blocked){Toast(L("dmLocked"));return;}
            var sheet=Sheet("invitePlay");sheet.Add(Label(person.Id+" • "+PreviewRoomTitle(social.Rooms[0]),"social-note"));
            sheet.Add(ActionButton("confirm",()=>Toast(L("invitationPreview")),"primary","confirm-game-invite"));PanelNote(sheet,"previewSession");
        }

        private void OpenConversation(string id)
        {conversationReturn=CurrentRoute;social.Person=id;social.Contact.Unread=false;Show(UiRoute.Conversation);}

        private void ConversationWire(VisualElement page)
        {
            var person=social.Contact;
            page.Add(SocialAction("back",()=>Show(conversationReturn),"conversation-back"));
            page.Add(Label(Relation(person),"social-status"));
            page.Add(Label(L("localConversation"),"social-note"));
            var bubbles=Box("conversation-history");bubbles.name="conversation-history";
            if(person.DraftMessages.Count==0)
            {
                bubbles.Add(Label(L("noMessages"),"social-note"));
                if(person.CanMessage)bubbles.Add(Label(L("sampleMessage"),"message-bubble"));
            }
            foreach(var text in person.DraftMessages)bubbles.Add(Label(text,"message-bubble"));page.Add(bubbles);
            if(!person.CanMessage)
            {
                var locked=SocialPanel(L("dmLocked"),L("dmRule"));locked.name="dm-locked";
                locked.Add(SocialAction("viewProfile",()=>Show(UiRoute.PersonProfile),"dm-view-profile"));page.Add(locked);return;
            }
            var composer=Box("social-composer");var input=new TextField {name="dm-input",maxLength=300};BindInputDirection(input);composer.Add(input);
            composer.Add(ActionButton("send",()=>
            {
                // Recheck at submission, including after a permission change while the view is open.
                if(!person.CanMessage){Show(UiRoute.Conversation);return;}
                if(string.IsNullOrWhiteSpace(input.value))return;
                if(person.DraftMessages.Count>=20)person.DraftMessages.RemoveAt(0);
                person.DraftMessages.Add(input.value.Trim());Show(UiRoute.Conversation);
            },"primary","dm-send"));page.Add(composer);
        }

        private void RoomMessagesSheet()
        {
            var sheet=RoomManagementSheet("messages");sheet.AddToClassList("reference-sheet");sheet.AddToClassList("room-messages-sheet");
            var body=RoomManagementScroll(sheet);
            body.Add(ReferenceMessageRow(L("interactionNotifications"),L("invitationSummary"),UiSymbol.Bell,()=>Show(UiRoute.Requests),"room-notifications",PendingInvitations));
            RenderContactRows(body,false);body.Add(Label(L("previewShort"),"ref-footnote"));
        }
    }
}
