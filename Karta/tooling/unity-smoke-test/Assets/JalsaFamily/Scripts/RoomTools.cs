using UnityEngine;
using Jalsa.Rules.Sessions;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private bool RoomMuted=>social.MutedRooms.Contains(social.ActiveRoom);
        private VisualElement RoomUtilitySheet(string title)
        {var sheet=Sheet(title);sheet.AddToClassList("room-utility-sheet");return sheet;}
        private void RoomToolsSheet()
        {
            var room=social.Room;var sheet=RoomManagementSheet("roomTools");sheet.AddToClassList("room-manage-tools");
            bool staff=ActiveRoomStaff(room);
            var body=RoomManagementScroll(sheet,staff?220f:164f);
            var tabs=Box("room-tools-tabs");var tools=Box("room-tool-grid room-manage-grid room-tools-compact-grid");
            Button management=null,basic=null;
            bool StillHere()=>sheet.parent==overlay&&room==social.Room&&room.CanRemain("P1",ModerationNow);
            bool CanLock()=>StillHere()&&ActiveRoomStaff(room)&&room.Owner=="P1";
            void Render(bool administrative,bool animate=false)
            {
                tools.Clear();if(staff){management.EnableInClassList("room-tools-tab-selected",administrative);basic.EnableInClassList("room-tools-tab-selected",!administrative);}
                if(administrative&&ActiveRoomStaff(room))
                {
                    if(CanChangeRoomBackground(room))tools.Add(RoomTool("roomBackgrounds",RoomIcon.Image,()=>{if(StillHere())RoomBackgroundSheet(room);},"room-tool-background"));
                    if(CanLock())
                    {
                        Button locked=null;locked=RoomTool(room.Private?"roomUnlockAction":"roomLockAction",room.Private?RoomIcon.LockOpen:RoomIcon.Lock,()=>
                        {
                            if(!CanLock()||!room.TrySetClosed("P1",!room.Private,ModerationNow))return;
                            privateRoom=room.Private;PaintRoomToolTile(locked,room.Private?"roomUnlockAction":"roomLockAction",room.Private?RoomIcon.LockOpen:RoomIcon.Lock,room.Private);
                        },"room-tool-lock");PaintRoomToolTile(locked,room.Private?"roomUnlockAction":"roomLockAction",room.Private?RoomIcon.LockOpen:RoomIcon.Lock,room.Private);tools.Add(locked);
                    }
                    if(CanEditRoomIdentity(room))tools.Add(RoomTool("roomWelcome",RoomIcon.Chat,()=>{if(StillHere())RoomWelcomeSheet(room);},"room-tool-welcome"));
                    // Owner/Super Admin already have restrictions in the single settings entry.
                    if(room.Rank("P1")==RoomRank.Admin)tools.Add(RoomTool("roomRestrictions",RoomIcon.Ban,()=>{if(StillHere()&&ActiveRoomStaff(room))RoomRestrictionsSheet();},"room-tools-restrictions"));
                }
                else
                {
                    Button listen=null;listen=RoomTool(RoomMuted?"unmuteRoom":"muteRoom",RoomMuted?RoomIcon.SpeakerMuted:RoomIcon.Speaker,()=>
                    {
                        if(!StillHere())return;
                        if(RoomMuted)social.MutedRooms.Remove(room.Id);else social.MutedRooms.Add(room.Id);
                        PaintRoomToolTile(listen,RoomMuted?"unmuteRoom":"muteRoom",RoomMuted?RoomIcon.SpeakerMuted:RoomIcon.Speaker,RoomMuted);
                        var status=app.Q<Label>("room-listening-status");if(status!=null){status.text=RoomMuted?L("roomMutedLocal"):"ID: "+room.Id;ApplyTextFont(status,status.text);if(!RoomMuted)status.languageDirection=LanguageDirection.LTR;}
                    },"room-tool-mute");PaintRoomToolTile(listen,RoomMuted?"unmuteRoom":"muteRoom",RoomMuted?RoomIcon.SpeakerMuted:RoomIcon.Speaker,RoomMuted);tools.Add(listen);
                    tools.Add(RoomTool("roomMusic",RoomIcon.Music,()=>{if(StillHere())RoomMusicSheet();},"room-tool-music"));
                }
                if(animate)FadeRoomElement(tools,.65f,.14f);
            }
            if(staff)
            {
                management=Button(L("roomToolsManagement"),()=>{if(StillHere())Render(true,true);},"room-tools-tab","room-tools-tab-management");
                basic=Button(L("roomToolsBasic"),()=>{if(StillHere())Render(false,true);},"room-tools-tab","room-tools-tab-basic");tabs.Add(management);tabs.Add(basic);body.Add(tabs);
            }
            body.Add(tools);body.Add(Label(L("roomToolsPreview"),"room-manage-note"));Render(staff);
        }
        private Button RoomTool(string key,RoomIcon symbol,System.Action action,string id)
        {
            var button=Button("",action,"room-tool-tile",id);PaintRoomToolTile(button,key,symbol);return button;
        }
        // One painter for all tool states; restore the approved purple skin and
        // white outline glyph on both initial creation and in-place toggles.
        private void PaintRoomToolTile(Button button,string key,RoomIcon symbol,bool active=false)
        {
            button.Clear();var circle=Box("room-tool-circle");circle.pickingMode=PickingMode.Ignore;
            circle.EnableInClassList("room-tool-active",active);
            circle.Add(new RoomGlyph(symbol,18){Ink=Color.white});button.Add(circle);
            var label=Label(L(key),"room-tool-label");label.pickingMode=PickingMode.Ignore;button.Add(label);button.tooltip=L(key);
        }
        private void RoomShareSheet()
        {
            var sheet=RoomUtilitySheet("shareRoom");var card=Box("room-share-card");card.name="room-share-preview";
            card.Add(RoomCover(social.Room,"room-editor-cover"));var copy=Box("room-share-copy");copy.Add(Label(PreviewRoomTitle(social.Room),"room-tool-title"));copy.Add(Label(L(social.Room.Private?"roomClosed":"roomOpen"),"room-tool-sub"));card.Add(copy);sheet.Add(card);
            sheet.Add(Label(L(social.Room.Private?"privateSharePreview":"shareRoomPreview"),"room-tool-note"));
            sheet.Add(ActionButton("share",()=>Toast(L("nativeSharePending")),"room-utility-primary","room-share-native"));
        }
        private void RoomMusicSheet()
        {
            var sheet=RoomUtilitySheet("roomMusic");var empty=Box("room-music-empty");empty.name="room-music-empty";
            empty.Add(new SymbolElement(UiSymbol.Music,42){Ink=new Color32(203,175,236,255)});empty.Add(Label(L("noMusicSelected"),"room-tool-title"));sheet.Add(empty);
            sheet.Add(Label(L("musicRoomAudience"),"room-tool-note"));
            sheet.Add(ActionButton("choosePhoneMusic",()=>Toast(L("musicPickerPending")),"room-utility-primary","room-music-choose"));
            sheet.Add(Label(L("musicPickerPending"),"room-tool-note"));
        }
    }
}
