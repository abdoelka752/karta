using System.Linq;
using Jalsa.Rules.Sessions;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private static long SeatNow => (long)(Time.realtimeSinceStartupAsDouble*1000);
        private void ProvisionRoster(SeatRoster roster,bool game)
        {
            ProvisionRoomRoster(social.Room,roster);
        }
        private void ProvisionRoomRoster(PreviewRoom room,SeatRoster roster)
        {
            var present=social.People.Keys.Concat(room.AudienceIds).Concat(new[]{"P1",room.Owner}).Distinct().Where(p=>!room.AbsentParticipants.Contains(p)&&!room.IsRestricted(p,ModerationNow)).ToArray();
            roster.Provision(present,present.Where(p=>room.Rank(p)>=RoomRank.Member),present.Where(p=>room.Staff(p)));roster.Tick(SeatNow);
        }
        private SeatRoster NewGameRoster(int capacity,bool full,bool playing)
        {
            var ids=full?Enumerable.Range(1,capacity).Select(i=>"P"+i).ToArray():new[]{"P1","P2"};
            var roster=new SeatRoster(social.Room.Owner,capacity,ids);ProvisionRoster(roster,true);
            if(playing)roster.BeginRound(roster.Owner,SeatNow);return roster;
        }
        private void EnsureRoomSeats()
        {
            var room=social.Room;
            if(CurrentRoute==UiRoute.LiveRoom)EnsureLobby();
            if(room.GameSeats==null)
            {
                int count=CurrentRoute==UiRoute.Ronda?rondaPlayerCount:SelectedGame==UiRoute.Parchisi||SelectedGame==UiRoute.Touti?4:2;
                room.GameSeats=NewGameRoster(count,count==2,CurrentRoute==UiRoute.Ronda&&count==2);room.SeatGame=SelectedGame;
            }
            if(room.MicSeats==null)room.MicSeats=new SeatRoster(room.Owner,10,new[]{"P2","P3"},voice:true);
            ProvisionRoster(room.GameSeats,true);ProvisionRoster(room.MicSeats,false);
            // Seat roster is the source of truth; a legacy UI flag cannot grant voice admission.
            social.SelfOnMic=room.MicSeats.SeatOf("P1")>=0;
            // A table chair already has voice; don't show the same remote identity in a guest slot.
            for(int i=0;i<room.MicSeats.Capacity;i++)
            {
                var person=room.MicSeats.View(i).Person;
                if(person!=null&&room.GameSeats.SeatOf(person)>=0){room.MicSeats.Leave(person,SeatNow);if(person=="P1")social.SelfOnMic=false;}
            }
        }
        private SeatRoster RoomRoster(bool game){EnsureRoomSeats();return game?social.Room.GameSeats:social.Room.MicSeats;}
        private string RoomPersonStatus(PreviewRoom room,string person)
        {
            var status=L(room.GameSeats.SeatOf(person)>=0?"seat":room.MicSeats.SeatOf(person)>=0?"tableGuestVoice":"audience");
            return L(RankKey(room.Rank(person)))+" • "+status;
        }
        private void RoomParticipantSheet(string person)
        {
            EnsureRoomSeats();var room=social.Room;if(room.AbsentParticipants.Contains(person)||room.IsRestricted(person,ModerationNow))return;
            var sheet=RoomManagementSheet("profile");sheet.AddToClassList("room-mini-profile");
            sheet.Q(className:"heading")?.RemoveFromHierarchy();
            // Reserve space INSIDE the animated sheet for the part above the painted card.
            // This keeps the entire avatar clickable without relying on negative overflow.
            sheet.pickingMode=PickingMode.Ignore;
            var surface=Box("room-mini-surface");surface.name="room-person-surface";
            var banner=Box("room-mini-banner");banner.pickingMode=PickingMode.Ignore;surface.Add(banner);sheet.Insert(0,surface);
            var hero=Box("room-mini-hero");hero.pickingMode=PickingMode.Ignore;sheet.Add(hero);
            var stage=Box("room-mini-stage");stage.pickingMode=PickingMode.Ignore;hero.Add(stage);
            var more=Button("",()=>RoomParticipantActions(person),"room-mini-more","room-person-more");
            more.tooltip=L("roomPersonMore");more.Add(MiniSocialIcon("more",20,new Color32(80,85,99,255)));
            if(HasRoomPersonActions(room,person))stage.Add(more);
            bool self=person=="P1";
            social.People.TryGetValue(person,out var contact);
            bool hasProfile=self||contact!=null;
            var details=RoomProfileDetails(person);
            ApplyTierProfileArt(sheet,banner,stage,more,details?.Level);
            var avatar=Button("",()=>{if(self)Show(UiRoute.Profile);else if(social.People.ContainsKey(person)){social.Person=person;Show(UiRoute.PersonProfile);}},"room-mini-avatar","room-person-avatar");
            avatar.tooltip=L("viewProfile");avatar.Add(RoomProfilePortrait(person,64));
            AddTierFrame(avatar,details?.Level,144,true,"room-person-frame");
            avatar.SetEnabled(hasProfile);stage.Add(avatar);
            var name=Label(string.IsNullOrWhiteSpace(details?.DisplayName)?(self?L("you"):person):details.DisplayName,"room-mini-name");name.name="room-person-name";hero.Add(name);
            var idRow=Button("",()=>GUIUtility.systemCopyBuffer=person,"room-mini-id-row","room-person-copy-id");
            idRow.tooltip=Language==UiLanguage.Darija?"نسخ المعرّف":Language==UiLanguage.French?"Copier l’identifiant":"Copy ID";
            idRow.languageDirection=LanguageDirection.LTR;
            var id=Label("ID: "+person,"room-mini-id");id.languageDirection=LanguageDirection.LTR;idRow.Add(id);
            idRow.Add(MiniSocialIcon("copy",14,new Color32(147,151,161,255)));hero.Add(idRow);
            bool rtl=Language==UiLanguage.Darija;
            var metrics=Box("room-mini-metrics");metrics.name="room-person-metrics";
            // One locale mirror (USS), not both reversed insertion and reversed flex.
            metrics.Add(MiniProfileMetricChip("heart",details?.RelationshipCount,"relationships","miniProfileRelationships"));
            metrics.Add(MiniProfileMetricChip("gift",details?.GiftCount,"gifts","miniProfileGifts"));
            metrics.Add(MiniProfileMetricChip("award",details?.AchievementCount,"achievements","miniProfileAchievements"));
            metrics.Add(MiniProfileMetricChip("level",details?.Level,"level","level"));
            metrics.Add(MiniProfileMetricChip("crown",details?.VipTier,"vip","vipTitle"));hero.Add(metrics);
            if(contact!=null&&(contact.Following||contact.FollowsYou))hero.Add(Label(Relation(contact),"room-mini-relation"));
            var bio=Label(details?.Bio??"","room-mini-bio");bio.name="room-person-bio";hero.Add(bio);
            if(string.IsNullOrWhiteSpace(details?.Bio))bio.style.display=DisplayStyle.None;
            var tiles=new ScrollView(ScrollViewMode.Horizontal){name="room-person-tiles",horizontalScrollerVisibility=ScrollerVisibility.Hidden,verticalScrollerVisibility=ScrollerVisibility.Hidden};
            tiles.AddToClassList("room-mini-tiles");tiles.touchScrollBehavior=ScrollView.TouchScrollBehavior.Clamped;
            tiles.contentContainer.style.flexDirection=FlexDirection.Row;
            tiles.contentContainer.style.flexShrink=0;tiles.contentContainer.style.width=486; // 3 * (154 + 2 * 4)
            var cards=new[]{MiniProfileTile("miniProfileAchievements","award",details?.AchievementCount,"achievements"),MiniProfileTile("miniProfileGifts","gift",details?.GiftCount,"gifts"),MiniProfileTile("miniProfileRelationships","heart",details?.RelationshipCount,"relationships")};
            foreach(var card in rtl?cards.Reverse():cards)tiles.Add(card);
            hero.Add(tiles);ConfigureMiniProfileCarousel(tiles,rtl);
            if(!self)
            {
                var quick=Box("room-mini-actions");quick.name="room-person-quick-actions";
                var follow=MiniProfileAction(contact!=null&&contact.Following?"miniFollowing":"follow",RoomIcon.Heart,()=>{if(contact==null||contact.Blocked)return;contact.Following=!contact.Following;RoomParticipantSheet(person);},"room-person-follow",contact!=null&&!contact.Following);
                follow.SetEnabled(contact!=null&&!contact.Blocked);quick.Add(follow);
                var mention=MiniProfileAction("roomMention",RoomIcon.At,()=>MentionRoomPerson(room,person),"room-person-mention");
                mention.SetEnabled(CanMentionRoomPerson(room,person));quick.Add(Box("room-mini-action-divider"));quick.Add(mention);
                var chat=MiniProfileAction("miniPrivateMessage",RoomIcon.Chat,()=>OpenConversation(person),"room-person-chat");
                chat.SetEnabled(contact!=null&&!contact.Blocked);quick.Add(Box("room-mini-action-divider"));quick.Add(chat);
                var invite=MiniProfileAction("miniInviteGame",RoomIcon.Cards,()=>InviteRoomSeat(true,person,GameFreeSeat()),"seat-invite-game-"+person);
                invite.SetEnabled(CanInviteParticipant(true,person,GameFreeSeat()));quick.Add(Box("room-mini-action-divider"));quick.Add(invite);hero.Add(quick);
            }
            // The room already carries an offline-preview ribbon; do not repeat it in the action bar.
#if UNITY_EDITOR
            // Inspect resolved label styles after the drawer has laid out, not just Resources.Load.
            // Do not log profile names, bios, IDs or other user content.
            if(Application.isPlaying&&naskhUiFont!=null)sheet.schedule.Execute(()=>
            {
                if(sheet.panel==null)return;
                foreach(var cls in new[]{"room-mini-name","room-mini-id","room-mini-bio","room-mini-metric-value","room-mini-tile-label","room-mini-action-label"})
                {
                    var label=sheet.Q<Label>(className:cls);if(label==null)continue;
                    var style=label.resolvedStyle;
                    Debug.Log("JALSA_FONT_RENDER: "+cls+" font="+FontDescription(style.unityFontDefinition.fontAsset)+" size="+style.fontSize+" generator="+style.unityTextGenerator+" bounds="+label.layout.width+"x"+label.layout.height);
                }
            }).StartingIn(350);
#endif
        }
        private VisualElement MiniSocialIcon(string key,float size,Color ink)
        {
            var texture=UiArtwork.Load<Texture2D>("JalsaRoomV1/mini10-"+key);
            var image=new Image{image=texture,tintColor=ink,scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};
            image.style.width=size;image.style.height=size;image.style.flexShrink=0;return image;
        }
        private Button MiniProfileAction(string key,RoomIcon icon,System.Action action,string id,bool accent=false)
        {
            var button=Button("",action,"room-mini-action"+(accent?" room-mini-action-accent":""),id);
            button.tooltip=L(key);
            string art=icon==RoomIcon.Heart?(key=="miniFollowing"?"check":"plus"):icon==RoomIcon.Chat?"chat":"game";
            if(icon==RoomIcon.At)button.Add(new RoomGlyph(RoomIcon.At,18){Ink=new Color32(83,91,107,255)});
            else button.Add(MiniSocialIcon(art,18,new Color32(83,91,107,255)));
            button.Add(Label(L(key),"room-mini-action-label"));return button;
        }
        private static void ConfigureMiniProfileCarousel(ScrollView tiles,bool rtl)
        {
            // Native touch scrolling stays active. Mouse drag and wheel are explicit for Editor/desktop.
            var viewport=tiles.contentViewport;bool initialized=!rtl;
            var initial=tiles.schedule.Execute(()=>
            {
                if(initialized)return;
                float max=tiles.horizontalScroller.highValue;
                if(viewport.layout.width>0&&tiles.contentContainer.layout.width>=480&&max>0&&!float.IsNaN(max)&&!float.IsInfinity(max))
                {tiles.scrollOffset=new Vector2(max,0);initialized=true;}
            }).Every(16);
            tiles.schedule.Execute(()=>initial.Pause()).StartingIn(1000);
            int pointer=-1;float start=0,origin=0;
            void Cancel(int id){if(pointer!=id)return;pointer=-1;if(viewport.HasPointerCapture(id))viewport.ReleasePointer(id);}
            viewport.RegisterCallback<PointerDownEvent>(e=>
            {
                if(e.button!=0||pointer>=0)return;
                initialized=true;
                if(e.pointerType!=UnityEngine.UIElements.PointerType.mouse)return;
                pointer=e.pointerId;start=e.position.x;origin=tiles.scrollOffset.x;
                viewport.CapturePointer(pointer);e.StopImmediatePropagation();
            },TrickleDown.TrickleDown);
            viewport.RegisterCallback<PointerMoveEvent>(e=>
            {
                if(e.pointerId!=pointer)return;
                tiles.scrollOffset=new Vector2(Mathf.Clamp(origin+start-e.position.x,0,Mathf.Max(0,tiles.horizontalScroller.highValue)),0);e.StopImmediatePropagation();
            });
            viewport.RegisterCallback<PointerUpEvent>(e=>{if(e.pointerId==pointer){Cancel(e.pointerId);e.StopImmediatePropagation();}});
            viewport.RegisterCallback<PointerCancelEvent>(e=>Cancel(e.pointerId));
            viewport.RegisterCallback<PointerCaptureOutEvent>(e=>Cancel(e.pointerId));
            viewport.RegisterCallback<WheelEvent>(e=>
            {
                initialized=true;float delta=Mathf.Abs(e.delta.x)>Mathf.Abs(e.delta.y)?e.delta.x:e.delta.y;
                tiles.scrollOffset=new Vector2(Mathf.Clamp(tiles.scrollOffset.x+delta*18,0,Mathf.Max(0,tiles.horizontalScroller.highValue)),0);e.StopImmediatePropagation();
            },TrickleDown.TrickleDown);
        }
        private bool CanInviteParticipant(bool game,string person,int free)
        {
            var room=social.Room;var roster=game?room.GameSeats:room.MicSeats;
            return person!="P1"&&!room.AbsentParticipants.Contains(person)&&!room.IsRestricted(person,ModerationNow)&&roster.CanInvite("P1")&&free>=0&&free<roster.Capacity&&roster.View(free).Person==null&&roster.View(free).NextPerson==null&&roster.SeatOf(person)<0&&(game||room.GameSeats.SeatOf(person)<0)&&!roster.Invitations.Any(i=>i.Target==person&&(i.Status==SeatInviteStatus.Pending||i.Status==SeatInviteStatus.Queued));
        }
        private static string MiniProfileValue(int? value)=>value.HasValue&&value.Value>=0?value.Value.ToString(System.Globalization.CultureInfo.InvariantCulture):"—";
        private VisualElement MiniProfileMetricChip(string art,int? value,string kind,string title)
        {
            var chip=Box("room-mini-metric room-mini-metric-"+kind);chip.name="room-person-metric-"+kind;
            chip.tooltip=L(title);chip.Add(MiniSocialIcon(art,13,Color.white));
            var number=Label(MiniProfileValue(value),"room-mini-metric-value");
            number.name=chip.name+"-value";number.languageDirection=LanguageDirection.LTR;chip.Add(number);return chip;
        }
        private VisualElement RoomSocialMedallion(string art,string kind,float size=36,float iconSize=23)
        {
            var icon=Box("room-social-medallion room-social-medallion-"+kind);
            icon.style.width=size;icon.style.height=size;icon.pickingMode=PickingMode.Ignore;
            icon.Add(MiniSocialIcon(art,iconSize,Color.white));return icon;
        }
        private VisualElement MiniProfileTile(string key,string art,int? value,string kind)
        {
            var tile=Box("room-mini-tile room-mini-tile-"+kind);tile.name="room-person-"+kind;
            var icon=RoomSocialMedallion(art,kind);icon.AddToClassList("room-mini-tile-icon");tile.Add(icon);
            var copy=Box("room-mini-tile-copy");copy.Add(Label(L(key),"room-mini-tile-label"));
            var number=Label(MiniProfileValue(value),"room-mini-tile-value");number.name=tile.name+"-value";number.languageDirection=LanguageDirection.LTR;copy.Add(number);tile.Add(copy);return tile;
        }
        private bool HasRoomPersonActions(PreviewRoom room,string person)
        {
            if(!RoomPresent(room,person))return false;
            bool seated=room.MicSeats.SeatOf(person)>=0||room.GameSeats.SeatOf(person)>=0;
            if(person=="P1")return seated;
            if(seated||CanModerate(room,person)||CanInviteParticipant(false,person,room.MicSeats.FreeSeat(SeatNow)))return true;
            return new[]{room.GameSeats,room.MicSeats}.Any(roster=>roster.Invitations.Any(i=>i.Target==person&&i.Status==SeatInviteStatus.Pending&&(i.Sender=="P1"||room.Staff("P1")&&room.Rank("P1")>room.Rank(i.Sender))));
        }
        private void RoomParticipantActions(string person)
        {
            EnsureRoomSeats();var room=social.Room;if(room.AbsentParticipants.Contains(person)||room.IsRestricted(person,ModerationNow))return;
            var sheet=RoomManagementSheet("seatParticipant");sheet.AddToClassList("room-participant-sheet");
            var body=RoomManagementScroll(sheet);var hero=Box("room-manage-person");hero.Add(RoomProfilePortrait(person,36));
            var identity=Box("room-manage-copy");identity.Add(Label(person=="P1"?L("you"):RoomProfileDetails(person)?.DisplayName??person,"room-manage-name"));
            var roleStatus=Label(RoomPersonStatus(room,person),"room-manage-note");identity.Add(roleStatus);hero.Add(identity);body.Add(hero);
            var actions=Box("room-manage-group");
            if(person=="P1")
            {
                if(room.MicSeats.SeatOf(person)>=0||room.GameSeats.SeatOf(person)>=0)
                    actions.Add(RoomManagementRow("roomBecomeViewer",()=>{room.MicSeats.Leave("P1",SeatNow);room.GameSeats.Leave("P1",SeatNow);social.SelfOnMic=false;room.LocalMicMuted=true;Show(CurrentRoute);},room.MicSeats.SeatOf(person)>=0?"mic-leave-slot":"seat-demo-leave",icon:RoomIcon.Down,navigation:false));
                AddRoomManagementGroup(body,actions);AddGameSeatPreviewActions(body,room,person);SetParticipantDrawerBudget(sheet,body);return;
            }
            if(room.AbsentParticipants.Contains(person))return;
            foreach(bool game in new[]{true,false})
            {
                bool chosen=game;var roster=RoomRoster(game);
                if(!game&&CanInviteParticipant(false,person,roster.FreeSeat(SeatNow)))
                {
                    var invite=RoomManagementRow("seatInviteMic",()=>InviteRoomSeat(false,person,RoomRoster(false).FreeSeat(SeatNow)),"seat-invite-mic-"+person,icon:RoomIcon.Mic,navigation:false);
                    invite.SetEnabled(CanInviteParticipant(false,person,roster.FreeSeat(SeatNow)));actions.Add(invite);
                }
                var pending=roster.Invitations.FirstOrDefault(i=>i.Target==person&&i.Status==SeatInviteStatus.Pending);
                if(pending!=null&&(pending.Sender=="P1"||room.Staff("P1")&&room.Rank("P1")>room.Rank(pending.Sender)))
                {
                    int id=pending.Id;
                    actions.Add(RoomManagementRow("seatPreviewReply",()=>SeatReplyPreview(chosen,id),"seat-preview-"+(game?"game-":"mic-")+person,icon:RoomIcon.Chat));
                    actions.Add(RoomManagementRow("seatCancelInvite",()=>{if(RoomRoster(chosen).Cancel("P1",id,SeatNow))RoomParticipantActions(person);},"seat-cancel-"+(game?"game-":"mic-")+person,icon:RoomIcon.Close,navigation:false));
                }
            }
            if(room.MicSeats.SeatOf(person)>=0||room.GameSeats.SeatOf(person)>=0)
                actions.Add(RoomSocialSwitchRow("roomSilenceForMe",RoomIcon.Speaker,"room-local-listen-toggle",()=>room.LocallySilenced.Contains(person),()=>{
                    if(room!=social.Room||room.AbsentParticipants.Contains(person)||room.IsRestricted(person,ModerationNow)||
                        (room.MicSeats.SeatOf(person)<0&&room.GameSeats.SeatOf(person)<0))return false;
                    if(!room.LocallySilenced.Add(person))room.LocallySilenced.Remove(person);
                    RefreshRoomMicBadges(room,person);return true;
                },onTooltip:"roomListenAgain",offTooltip:"roomSilenceForMe"));
            AddRoleActions(actions,room,person,()=>roleStatus.text=RoomPersonStatus(room,person));
            AddRoomManagementGroup(body,actions);
            if(CanModerate(room,person))
            {
                var moderation=Box("room-manage-group");AddModerationActions(moderation,room,person);AddRoomManagementGroup(body,moderation);
            }
            AddGameSeatPreviewActions(body,room,person);
            body.Add(Label(L("roomInvitePreviewNote"),"room-manage-note room-manage-disclaimer"));
            SetParticipantDrawerBudget(sheet,body);
        }
        private void AddGameSeatPreviewActions(VisualElement body,PreviewRoom room,string person)
        {
            var roster=room.GameSeats;int seat=roster.SeatOf(person);
            if(seat<0||(person!="P1"&&!CanModerate(room,person)))return;
            var group=Box("room-manage-group");var view=roster.View(seat);
            if(person!="P1")group.Add(RoomManagementRow("seatDemoLeave",()=>{roster.Leave(person,SeatNow);Show(CurrentRoute);},"seat-demo-leave",icon:RoomIcon.Exit,navigation:false));
            group.Add(RoomManagementRow(view.Disconnected?"seatDemoReconnect":"seatDemoDisconnect",()=>{if(view.Disconnected)roster.Reconnect(person,SeatNow);else roster.Disconnect(person,SeatNow);Show(CurrentRoute);},"seat-demo-connection",icon:RoomIcon.Clock,navigation:false));
            AddRoomManagementGroup(body,group);
        }
        private void InviteRoomSeat(bool game,string person,int seat)
        {
            if((!game&&social.Room.GameSeats.SeatOf(person)>=0)||social.Room.AbsentParticipants.Contains(person)||social.Room.IsRestricted(person,ModerationNow)){Toast(L("seatUnavailable"));return;}
            if(game&&social.Room.Lobby!=null&&!social.Room.Lobby.Playing&&!social.Room.Lobby.OpenCorner(seat)){Toast(L("seatUnavailable"));return;}
            var roster=RoomRoster(game);int id=roster.Invite("P1",person,seat,SeatNow);
            if(id==0){Toast(L("seatUnavailable"));return;}
            RoomParticipantActions(person);
        }
        private void SeatReplyPreview(bool game,int id)
        {
            var room=social.Room;var roster=RoomRoster(game);var invite=roster.Invitations.FirstOrDefault(i=>i.Id==id);
            if(invite==null||invite.Status!=SeatInviteStatus.Pending||(invite.Sender!="P1"&&!(room.Staff("P1")&&room.Rank("P1")>room.Rank(invite.Sender)))){Toast(L("seatUnavailable"));return;}
            var sheet=Sheet("seatPreviewReply");sheet.Add(Label(invite.Target+" • "+L(game?"seatInviteGame":"seatInviteMic"),"sub"));
            sheet.Add(Label(L("seatLocalOnly"),"legal"));
            if(game&&roster.Playing)sheet.Add(Label(L("seatReplacementRule"),"sub"));
            sheet.Add(Button(L("accept"),()=>
            {
                ProvisionRoster(roster,game);
                if(social.Room!=room||!roster.CanInvite("P1")||(!game&&room.GameSeats.SeatOf(invite.Target)>=0)||!roster.Respond(invite.Target,id,true,SeatNow)){Toast(L("seatUnavailable"));return;}
                if(!game&&invite.Target=="P1"){social.SelfOnMic=true;room.LocalMicMuted=true;}
                if(game&&!roster.Playing){room.MicSeats.Leave(invite.Target,SeatNow);if(invite.Target=="P1")social.SelfOnMic=false;}
                if(!game&&room.GameSeats.SeatOf(invite.Target)>=0){room.MicSeats.Leave(invite.Target,SeatNow);if(invite.Target=="P1")social.SelfOnMic=false;}
                Show(CurrentRoute);
            },"primary","seat-accept-"+(game?"game":"mic")));
            sheet.Add(Button(L("decline"),()=>{roster.Respond(invite.Target,id,false,SeatNow);Show(CurrentRoute);},"secondary","seat-decline-"+(game?"game":"mic")));
        }
        private void GameSeatSheet(int seat)
        {
            var roster=RoomRoster(true);var view=roster.View(seat);
            if(view.Person!=null){RoomParticipantSheet(view.Person);return;}
            var sheet=RoomManagementSheet("seatGameSeat");sheet.AddToClassList("room-game-invite-sheet");
            var body=RoomManagementScroll(sheet);body.name="room-game-invite-list";
            if(view.Person==null)
            {
                bool open=social.Room.Lobby==null||social.Room.Lobby.Playing||social.Room.Lobby.OpenCorner(seat);
                if(!roster.Playing&&roster.SeatOf("P1")<0)
                {
                    var join=Button(L("tableTakeSeat"),()=>{if(open&&roster.TakeOpenSeat("P1",seat,social.MayTakeMic,SeatNow)){social.Room.MicSeats.Leave("P1",SeatNow);social.SelfOnMic=false;social.Room.LocalMicMuted=true;Show(CurrentRoute);}},"primary","table-take-seat");join.SetEnabled(open&&social.MayTakeMic);body.Add(join);
                }
                body.Add(Label(view.NextPerson!=null?view.NextPerson+" • "+L("seatNextRound"):view.BotUntilBoundary?L("seatBotFinishes"):L("seatEmpty"),"sub"));
                foreach(var person in social.Room.AudienceIds.Concat(Enumerable.Range(0,10).Select(i=>social.Room.MicSeats.View(i).Person)).Where(p=>p!=null&&!social.Room.AbsentParticipants.Contains(p)&&!social.Room.IsRestricted(p,ModerationNow)).Distinct())
                {
                    string target=person;
                    var row=BuildRoomInvitePerson(target,"game-viewer-"+target);
                    var b=Button(L("roomMicInviteAction"),()=>InviteRoomSeat(true,target,seat),"room-mic-invite-action","seat-picker-"+target);
                    b.SetEnabled(open&&roster.CanInvite("P1")&&roster.SeatOf(target)<0&&view.NextPerson==null&&view.InvitedPerson==null);
                    if(b.enabledSelf)MicArtSkin(b,"invite-button");row.Add(b);body.Add(row);
                }
                if(open&&!roster.Playing&&roster.CanManage("P1"))body.Add(Button(L("seatFillComputer"),()=>{if(roster.FillComputer("P1",seat,SeatNow))Show(CurrentRoute);},"secondary","seat-fill-computer"));
            }
            body.Add(Label(L("seatLocalOnly"),"legal"));
        }
        private void ToggleRoomMicrophone()
        {
            EnsureRoomSeats();
            if(!SeatedForVoice){return;}
            var room=social.Room;
            if(room.ForcedMuted.Contains("P1")){room.LocalMicMuted=true;Toast(L("roomForceMute"));}
            else room.LocalMicMuted=!room.LocalMicMuted;
            var button=app.Q<Button>("room-voice-toggle");if(button!=null)PaintPersonalMic(button,room);
            RefreshRoomMicBadges(room,"P1");
        }
        private int GameFreeSeat()
        {
            var roster=RoomRoster(true);var lobby=social.Room.Lobby;
            if(lobby==null||lobby.Playing)return roster.FreeSeat(SeatNow);
            for(int i=0;i<4;i++){var slot=roster.View(i);if(lobby.OpenCorner(i)&&slot.Person==null&&slot.NextPerson==null&&slot.InvitedPerson==null)return i;}return -1;
        }
        private static long ModerationNow => System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        private bool CanModerate(PreviewRoom room,string person)=>room==social.Room&&!room.AbsentParticipants.Contains("P1")&&!room.IsRestricted("P1",ModerationNow)&&room.CanModerate("P1",person);
        private VisualElement RoomManagementSheet(string title)
        {
            var sheet=Sheet(title);sheet.AddToClassList("room-manage-sheet");sheet.parent.AddToClassList("room-manage-overlay");
            return sheet;
        }
        private ScrollView RoomManagementScroll(VisualElement sheet,float? preferredHeight=null)
        {
            // The outer height is a design budget (or the USS percentage), never
            // derived from a ScrollView child geometry event. This breaks the
            // content -> sheet -> viewport -> content feedback cycle.
            if(preferredHeight.HasValue)sheet.style.height=preferredHeight.Value;
            var body=new ScrollView(ScrollViewMode.Vertical){horizontalScrollerVisibility=ScrollerVisibility.Hidden,verticalScrollerVisibility=ScrollerVisibility.Hidden};
            body.AddToClassList("room-manage-scroll");sheet.Add(body);
            body.contentContainer.style.flexGrow=0;body.contentContainer.style.flexShrink=0;
            return body;
        }
        private static void SetParticipantDrawerBudget(VisualElement sheet,ScrollView body)
        {
            // Count actions, not layout rectangles. Reserve two rows for pending
            // invite actions; further changes stay inside the scrolling viewport.
            int rows=body.Query<Button>(className:"room-manage-row").ToList().Count;
            sheet.style.height=Mathf.Clamp(210f+48f*(rows+2),250f,660f);
        }
        private void AddRoomManagementGroup(VisualElement body,VisualElement group)
        {
            if(group.childCount==0)return;
            group.AddToClassList("room-manage-group");
            group.Children().Last().AddToClassList("room-manage-last");body.Add(group);
        }
        private Button RoomManagementRow(string key,System.Action action,string id,string value=null,bool danger=false,RoomIcon? icon=null,bool navigation=true)
        {
            var row=Button("",action,"room-manage-row",id);
            if(icon.HasValue)row.Add(new RoomGlyph(icon.Value,18){Ink=danger?new Color32(185,53,67,255):new Color32(72,68,82,255)});
            row.Add(Label(L(key),"room-manage-label"));
            if(value!=null)row.Add(Label(value,"room-manage-value"));
            if(navigation)row.Add(new RoomGlyph(Language==UiLanguage.Darija?RoomIcon.ChevronLeft:RoomIcon.ChevronRight,14){Ink=new Color32(151,147,159,255)});
            row.EnableInClassList("room-manage-danger",danger);return row;
        }
        private void AddModerationActions(VisualElement body,PreviewRoom room,string person)
        {
            if(room.AbsentParticipants.Contains(person))return;
            if(room.MicSeats.SeatOf(person)>=0||room.GameSeats.SeatOf(person)>=0)
            {
                body.Add(RoomSocialSwitchRow("roomForceMute",RoomIcon.MicMuted,"room-force-mute",()=>room.ForcedMuted.Contains(person),()=>
                {
                    if(!CanModerate(room,person)||(room.MicSeats.SeatOf(person)<0&&room.GameSeats.SeatOf(person)<0))return false;
                    if(!room.ForcedMuted.Add(person))room.ForcedMuted.Remove(person);
                    room.Authority.Record("P1",person,room.ForcedMuted.Contains(person)?"mute":"allow-mic",ModerationNow);
                    RefreshRoomMicBadges(room,person);return true;
                },onTooltip:"roomAllowMic",offTooltip:"roomForceMute"));
                if(room.MicSeats.SeatOf(person)>=0)body.Add(RoomManagementRow("roomLowerMic",()=>
                {
                    if(!CanModerate(room,person))return;
                    room.MicSeats.Leave(person,SeatNow);room.Authority.Record("P1",person,"lower-mic",ModerationNow);if(!room.AudienceIds.Contains(person))room.AudienceIds.Add(person);Show(CurrentRoute);
                },"room-lower-mic",icon:RoomIcon.Down,navigation:false));
            }
            body.Add(RoomManagementRow("roomRemovePerson",()=>ConfirmModeration(room,person,"roomRemovePerson",0),"room-remove-person",null,true,RoomIcon.Exit));
            body.Add(RoomManagementRow("roomKickDay",()=>ConfirmModeration(room,person,"roomKickDay",86400),"room-kick-day",null,true,RoomIcon.Clock));
            body.Add(RoomManagementRow("roomBanPerson",()=>ConfirmModeration(room,person,"roomBanPerson",long.MaxValue),"room-ban-person",null,true,RoomIcon.Ban));
        }
        private void ConfirmModeration(PreviewRoom room,string person,string key,long seconds)
        {
            if(!CanModerate(room,person))return;
            var sheet=RoomManagementSheet(key);sheet.AddToClassList("room-manage-confirm");sheet.Add(Label(person,"room-manage-name"));sheet.Add(Label(L("roomModerationLocal"),"room-manage-note"));
            sheet.Add(ActionButton("confirm",()=>
            {
                if(!CanModerate(room,person)||room.AbsentParticipants.Contains(person))return;
                foreach(var roster in new[]{room.GameSeats,room.MicSeats})
                {
                    foreach(var invite in roster.Invitations.Where(i=>i.Target==person&&i.Status==SeatInviteStatus.Pending).ToArray())roster.Cancel("P1",invite.Id,SeatNow);
                    roster.Leave(person,SeatNow);
                }
                room.AbsentParticipants.Add(person);room.ForcedMuted.Remove(person);room.Authority.CancelFor(person,ModerationNow);room.MicSeats.CancelFor(person);room.GameSeats.CancelFor(person);
                if(seconds>0){room.RoomRestrictions[person]=seconds==long.MaxValue?long.MaxValue:ModerationNow+seconds;room.RestrictionRanks[person]=room.Rank("P1");}
                room.Authority.Record("P1",person,key,ModerationNow);
                Show(CurrentRoute);
            },"room-manage-confirm-button","room-confirm-moderation"));
        }
        private bool CanLiftRestriction(PreviewRoom room,string person)=>CanModerate(room,person)&&(!room.RestrictionRanks.TryGetValue(person,out var rank)||room.Rank("P1")>=rank);
        private void RoomRestrictionsSheet()
        {
            var room=social.Room;if(!room.Staff("P1"))return;
            var sheet=RoomManagementSheet("roomRestrictions");var body=RoomManagementScroll(sheet);
            foreach(var id in room.RoomRestrictions.Keys.ToArray())room.IsRestricted(id,ModerationNow);
            body.Add(Label(L("roomModerationLocal"),"room-manage-note"));
            foreach(var person in room.AbsentParticipants.OrderBy(p=>p).ToArray())
            {
                bool restricted=room.IsRestricted(person,ModerationNow);long until=restricted?room.RoomRestrictions[person]:0;
                var card=Box("room-manage-card");card.Add(Label(person,"room-manage-name"));
                string status=until==long.MaxValue?L("roomBanPerson"):restricted?L("roomKickDay")+" • "+System.TimeSpan.FromSeconds(System.Math.Max(0,until-ModerationNow)).ToString(@"hh\:mm\:ss"):L("roomCanReturn");
                card.Add(Label(status,"room-manage-note"));
                if(restricted&&CanLiftRestriction(room,person))card.Add(RoomManagementRow("roomLiftRestriction",()=>{if(!CanLiftRestriction(room,person))return;room.RoomRestrictions.Remove(person);room.RestrictionRanks.Remove(person);room.Authority.Record("P1",person,"lift-restriction",ModerationNow);RoomRestrictionsSheet();},"room-lift-"+person));
                else if(!restricted&&CanModerate(room,person))card.Add(RoomManagementRow("roomPreviewReturn",()=>{if(!CanModerate(room,person)||room.IsRestricted(person,ModerationNow))return;room.AbsentParticipants.Remove(person);room.Authority.Record("P1",person,"return-preview",ModerationNow);if(!room.AudienceIds.Contains(person))room.AudienceIds.Add(person);Show(CurrentRoute);RoomRestrictionsSheet();},"room-return-"+person));
                body.Add(card);
            }
            if(room.AbsentParticipants.Count==0)body.Add(Label(L("roomNoRestrictions"),"room-manage-note"));
        }
    }
}
