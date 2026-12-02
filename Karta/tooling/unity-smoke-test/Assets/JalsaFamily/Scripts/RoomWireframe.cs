using System.Linq;
using Jalsa.Rules.Sessions;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private void BuildRoomWireframe(UiRoute route)
        {
            app.AddToClassList("room-wire");
            ApplyRoomSocialStyle();
            EnsureRoomSeats();
            app.Q(className:"header")?.RemoveFromHierarchy();BuildRoomToolbar();

            var table=Box("room-table");table.name="shared-room-table";app.Add(table);
            if(route==UiRoute.LiveRoom)BuildTableLobby(table);
            else if(route==UiRoute.Ronda&&!(social.Room.Lobby?.Playing==true&&social.Room.Lobby.Proposal.Players.Count==3))BuildRondaTable(table);
            else
            {
            var top=Box("room-table-top");top.Add(Label(L(GameKey(SelectedGame)),"wire-title"));
            table.Add(top);
            var stage=Box("room-stage");stage.name="room-game-stage";table.Add(stage);
            bool waiting=route==UiRoute.LiveRoom;
            if(waiting)
            {
                stage.Add(new SymbolElement(GameIcon(SelectedGame),48));
                stage.Add(Label(L("roomSub"),"wire-caption wire-wrap"));
                stage.Add(ActionButton("start",()=>Show(SelectedGame),"primary","room-start"));
            }
            else if(SelectedGame==UiRoute.Parchisi||SelectedGame==UiRoute.Chess||SelectedGame==UiRoute.Draughts)
            {
                var board=new BoardElement(SelectedGame==UiRoute.Parchisi?BoardKind.Parchisi:SelectedGame==UiRoute.Chess?BoardKind.Chess:BoardKind.Draughts);
                stage.AddToClassList("room-board-stage");
                stage.Add(board);
                bool parchisi=SelectedGame==UiRoute.Parchisi;
                stage.RegisterCallback<GeometryChangedEvent>(e=>
                {
                    float size=Mathf.Floor(Mathf.Max(0,Mathf.Min(stage.contentRect.width,stage.contentRect.height-(parchisi?36:4))));
                    board.style.width=size;
                });
                if(parchisi)stage.Add(Label(L("boardDraft"),"wire-caption wire-wrap"));
            }
            else
            {
                if(SelectedGame==UiRoute.Hez2){var piles=Box("card-row");piles.Add(Card(0,0,true));piles.Add(Card(2,2));stage.Add(piles);}
                else stage.Add(Hand(SelectedGame==UiRoute.Quinza?new[]{6,4,12,2}:new[]{6,7,10,12}));
                var caption=Label(SelectedGame==UiRoute.Quinza?"5 + 6 + 4 = 15":SelectedGame==UiRoute.Touti?L("bid")+" • 100":L("sample"),"wire-caption");
                if(SelectedGame==UiRoute.Quinza){caption.languageDirection=LanguageDirection.LTR;caption.name="quinza-formula-preview";}
                stage.Add(caption);
                stage.Add(Hand(SelectedGame==UiRoute.Touti?new[]{1,2,3,4,5,6,7,10,11,12}:new[]{5,3,11},false,true));
            }
            BuildPreviewCorners(table);
            var back=Button(L("tableBackLobby"),ReturnToTableLobby,"wire-mini","table-back-lobby");back.SetEnabled(social.Room.Staff("P1"));table.Add(back);
            }

            BuildGuestMicrophones();BuildRoomAudience();BuildRoomChat();AddIncomingSeatInvite();
            BuildRoomSwipeEdge();
            // Size the table against the actual available panel, not the remaining
            // flex space. The chat receives the reclaimed height. Reflow on resize.
            var roomView=app;
            float lastTableHeight=-1f;bool? lastCompact=null;
            roomView.RegisterCallback<GeometryChangedEvent>(e=>
            {
                float height=roomView.contentRect.height;if(height<=0)return;
                bool compact=height<760;
                float preferred=route==UiRoute.LiveRoom?420:route==UiRoute.Ronda?490:470;
                // Reserve ribbon (20), toolbar (54), guest mics (44/88), audience
                // (38), chat (80/100 minimum) and a 10px cushion. Short portraits
                // scroll the guest row horizontally rather than shrinking the table.
                float reserved=compact?246:310;
                if(lastCompact!=compact){lastCompact=compact;roomView.EnableInClassList("room-compact",compact);}
                float desired=Mathf.Min(preferred,Mathf.Max(0,height-reserved));
                if(Mathf.Abs(lastTableHeight-desired)>.5f){lastTableHeight=desired;table.style.height=desired;}
            });
        }

        // A short tap joins directly. Staff can still administer a vacant slot via
        // a deliberate hold on the actual microphone.
#if UNITY_EDITOR
        internal void OpenMicSettingsForReview(int index)=>TapRoomMic(index,true);
#endif
        private void TapRoomMic(int index,bool manage=false)
        {
            EnsureRoomSeats();var room=social.Room;var roster=room.MicSeats;
            if(index<0||index>=roster.Capacity||!roster.IsPresent("P1"))return;
            var slot=roster.View(index);
            if(manage){if(CanManageMicSettings(room,index))MicWireSheet(index);return;}
            if(slot.Person!=null){RoomParticipantSheet(slot.Person);return;}
            if(social.MayTakeMic&&room.GameSeats.SeatOf("P1")<0&&roster.SeatOf("P1")<0&&!roster.IsLocked(index)
                &&roster.TakeOpenSeat("P1",index,true,SeatNow))
            {social.SelfOnMic=true;room.LocalMicMuted=true;Show(CurrentRoute);return;}
            if(CanManageEmptyMic(room,index))MicWireSheet(index);
        }

        private bool CanManageEmptyMic(PreviewRoom room,int index)
        {
            return social.Room==room&&room.Staff("P1")&&!room.AbsentParticipants.Contains("P1")&&!room.IsRestricted("P1",ModerationNow)&&room.MicSeats!=null&&index>=0&&index<room.MicSeats.Capacity&&room.MicSeats.View(index).Person==null;
        }

        private bool CanManageMicSettings(PreviewRoom room,int index)
        {
            if(!ActiveRoomStaff(room)||room.MicSeats==null||index<0||index>=room.MicSeats.Capacity)return false;
            string occupant=room.MicSeats.View(index).Person;
            return occupant==null||occupant=="P1"||CanModerate(room,occupant);
        }
        private void MicWireSheet(int index)
        {
            EnsureRoomSeats();var room=social.Room;var roster=room.MicSeats;
            if(!CanManageMicSettings(room,index))return;
            var sheet=RoomManagementSheet("roomMicSettings");sheet.AddToClassList("room-mic-settings-sheet");
            DecorateMicSheet(sheet);
            var body=RoomManagementScroll(sheet,CanManageEmptyMic(room,index)?214f:166f);
            var settings=Box("room-mic-settings-group");body.Add(settings);
            // A lock switch is a local state update, not navigation. Keep this exact
            // drawer, its focus, scroll, and animation instance alive.
            var toggle=Box("room-mic-switch");toggle.name="room-mic-lock-switch";toggle.pickingMode=PickingMode.Ignore;
            Button lockRow=null;
            void SyncLock()
            {
                bool locked=roster.IsLocked(index);
                PaintRoomSocialSwitch(toggle,locked);
                lockRow.tooltip=L(locked?"roomMicUnlock":"roomMicLock");
            }
            lockRow=MicSocialRow("roomMicLock",RoomIcon.Lock,()=>
            {
                if(sheet.parent!=overlay||!CanManageMicSettings(room,index)||room.MicSeats!=roster){Toast(L("seatUnavailable"));return;}
                ProvisionRoster(roster,false);
                if(!CanManageMicSettings(room,index)||!SetManagedMicLock(room,index))
                {Toast(L("seatUnavailable"));return;}
                SyncLock();RefreshGuestMicLock(index);
            },"mic-lock-slot");
            lockRow.Add(toggle);settings.Add(lockRow);SyncLock();
            if(!CanManageEmptyMic(room,index))return;
            var ribbon=Box("room-mic-ribbon-row");
            ribbon.Add(MicArtElement("ribbon-left","room-mic-ribbon-side"));
            var invite=Button(L("roomMicInviteTitle"),()=>{if(sheet.parent==overlay&&CanManageEmptyMic(room,index)&&room.MicSeats==roster)MicInviteSheet(index);else Toast(L("seatUnavailable"));},"room-mic-ribbon-button","mic-open-invite");
            MicArtSkin(invite,"ribbon-center");invite.Add(MicArtElement("mic-plus","room-mic-plus"));ribbon.Add(invite);
            ribbon.Add(MicArtElement("ribbon-right","room-mic-ribbon-side"));settings.Add(ribbon);
        }

        private Button MicSocialRow(string key,RoomIcon icon,System.Action action,string id)
        {
            var row=Button("",action,"room-mic-setting-row",id);row.tooltip=L(key);MicArtSkin(row,"row-surface");
            row.Add(new RoomGlyph(icon,18){Ink=new Color32(110,78,153,255)});
            var label=Label(L(key),"room-mic-setting-label");label.pickingMode=PickingMode.Ignore;row.Add(label);return row;
        }

        // Paint only the decorative surface. Localized text and input remain native UI Toolkit.
        private static bool MicArtSkin(VisualElement element,string asset)
        {
            var texture=UiArtwork.Load<Texture2D>("JalsaMicArt/"+asset);
            if(texture==null)return false;
            element.style.backgroundImage=new StyleBackground(texture);return true;
        }
        private static VisualElement MicArtElement(string asset,string cls)
        {
            var element=Box(cls);element.pickingMode=PickingMode.Ignore;MicArtSkin(element,asset);return element;
        }
        private void DecorateMicSheet(VisualElement sheet)
        {
            // Reserve crest space inside the animated drawer, then paint the panel
            // behind it. No negative overflow, clipping or stretching the crest.
            var surface=Box("room-mic-drawer-surface");surface.pickingMode=PickingMode.Ignore;
            if(MicArtSkin(surface,"row-surface"))surface.style.backgroundColor=Color.clear;
            sheet.Insert(0,surface);
            // The grip remains as an invisible gesture target; no painted swipe line.
            sheet.Insert(1,MicArtElement("crest","room-mic-crest"));
            var heading=sheet.Q<Label>(className:"heading");
            if(heading==null)return;
            heading.RemoveFromHierarchy();heading.AddToClassList("room-mic-art-title");
            var title=Box("room-mic-art-title-row");title.Add(MicArtElement("wave-left","room-mic-wave"));
            title.Add(heading);title.Add(MicArtElement("wave-right","room-mic-wave"));sheet.Insert(3,title);
        }

        private VisualElement BuildRoomInvitePerson(string target,string rowName)
        {
            var details=RoomProfileDetails(target);
            var row=Box("room-mic-invite-person");row.name=rowName;MicArtSkin(row,"row-surface");
            row.tooltip=RoomPersonStatus(social.Room,target)+" • ID: "+target;
            var avatar=Box("room-mic-invite-avatar");avatar.Add(RoomProfilePortrait(target,30));AddTierFrame(avatar,details?.Level,64,false);row.Add(avatar);
            var copy=Box("room-mic-invite-copy");row.Add(copy);
            var name=Label(string.IsNullOrWhiteSpace(details?.DisplayName)?target:details.DisplayName,"room-mic-invite-name");name.tooltip=name.text;copy.Add(name);
            var info=Box("room-mic-invite-info");copy.Add(info);
            var id=Label("ID: "+target,"room-mic-invite-id");id.languageDirection=LanguageDirection.LTR;info.Add(id);
            if(details?.Level!=null){var chip=MiniProfileMetricChip("level",details.Level,"level","level");chip.name=rowName+"-level";chip[1].name=chip.name+"-value";info.Add(chip);}
            if(details?.VipTier!=null&&details.VipTier.Value>0){var chip=MiniProfileMetricChip("crown",details.VipTier,"vip","vipTitle");chip.name=rowName+"-vip";chip[1].name=chip.name+"-value";info.Add(chip);}
            return row;
        }

        private void MicInviteSheet(int index)
        {
            EnsureRoomSeats();var room=social.Room;var roster=room.MicSeats;
            if(!CanManageEmptyMic(room,index)){Toast(L("seatUnavailable"));return;}
            var sheet=RoomManagementSheet("roomMicInviteTitle");sheet.AddToClassList("room-mic-invite-sheet");DecorateMicSheet(sheet);
            var back=Button("",()=>MicWireSheet(index),"room-mic-invite-back","mic-invite-back");back.tooltip=L("back");
            back.Add(new RoomGlyph(Language==UiLanguage.Darija?RoomIcon.ChevronRight:RoomIcon.ChevronLeft,16){Ink=new Color32(86,65,115,255)});sheet.Add(back);
            var body=RoomManagementScroll(sheet);body.name="room-mic-invite-list";
            var viewers=RoomViewerIds().Where(p=>p!="P1").ToArray();
            if(viewers.Length==0)body.Add(Label(L("roomMicNoViewers"),"room-mic-empty"));
            foreach(var target in viewers)
            {
                var row=BuildRoomInvitePerson(target,"mic-viewer-"+target);
                bool pending=roster.Invitations.Any(i=>i.Target==target&&i.Status==SeatInviteStatus.Pending);
                var action=Button(L(pending?"roomMicInviteSent":"roomMicInviteAction"),()=>
                {
                    // Check the current room, permissions, spectator status and exact slot again.
                    if(!CanManageEmptyMic(room,index)||room.MicSeats!=roster||!RoomViewerIds().Contains(target)||!CanInviteParticipant(false,target,index))
                    {Toast(L("seatUnavailable"));return;}
                    int invitation=roster.Invite("P1",target,index,SeatNow);
                    if(invitation==0){Toast(L("seatUnavailable"));return;}
                    // Keep the list open and its scroll position: an invitation never reserves a mic.
                    var sent=row.Q<Button>("mic-invite-"+target);
                    if(sent!=null){sent.text=L("roomMicInviteSent");ApplyTextFont(sent,sent.text);sent.SetEnabled(false);sent.style.backgroundImage=new StyleBackground(StyleKeyword.None);sent.Q(className:"room-mic-plus")?.RemoveFromHierarchy();}
                },"room-mic-invite-action","mic-invite-"+target);
                action.SetEnabled(!pending&&CanInviteParticipant(false,target,index));if(action.enabledSelf){MicArtSkin(action,"invite-button");action.Add(MicArtElement("mic-plus","room-mic-plus"));}row.Add(action);body.Add(row);
            }
            body.Add(Label(L("roomInvitePreviewNote"),"room-mic-preview-note"));
        }
    }
}
