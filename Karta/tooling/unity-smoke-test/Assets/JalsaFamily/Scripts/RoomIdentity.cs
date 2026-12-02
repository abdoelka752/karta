using System.Linq;
using UnityEngine;
using Jalsa.Rules.Sessions;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private VisualElement RoomCover(PreviewRoom room,string cls)
        {
            var cover=Box("room-cover "+cls);cover.AddToClassList("room-cover-"+room.Cover);
            var chosen=RoomImage(room,false);if(chosen!=null){cover.Add(RoomPhotoView(chosen));return cover;}
            cover.Add(new SymbolElement(room.Cover==1?UiSymbol.Cards:room.Cover==2?UiSymbol.Chess:UiSymbol.Dice,30){Ink=new Color32(255,238,186,255)});return cover;
        }
        private void BuildRoomToolbar()
        {
            var room=social.Room;var toolbar=Box("room-identity-toolbar");
            var picture=Button("",RoomDetailsSheet,"room-picture-button","room-picture");picture.tooltip=L("roomInfo");var cover=Box("room-header-cover room-social-cover");var photo=RoomImage(room,false);cover.style.backgroundImage=new StyleBackground(photo??UiArtwork.Load<Texture2D>("JalsaRoomV1/garden"));if(photo==null)cover.Add(new RoomGlyph(RoomIcon.Cards,20));picture.Add(cover);toolbar.Add(picture);
            var copy=Box("room-toolbar-copy");copy.Add(Label(PreviewRoomTitle(room),"room-toolbar-name"));var id=Label(RoomMuted?L("roomMutedLocal"):"ID: "+room.Id,"room-toolbar-id");id.name="room-listening-status";if(!RoomMuted)id.languageDirection=LanguageDirection.LTR;copy.Add(id);toolbar.Add(copy);
            if(room.Owner!="P1")
            {
                var follow=RoomIconButton(RoomIcon.Heart,()=>{room.Following=!room.Following;Show(CurrentRoute);},"room-follow-current",L(room.Following?"unfollow":"follow"));follow.AddToClassList("room-toolbar-action");follow.AddToClassList("room-heart-action");if(room.Following)follow.AddToClassList("room-is-followed");toolbar.Add(follow);
            }
            var calendar=RoomIconButton(RoomIcon.Calendar,DailyTasksSheet,"room-daily-tasks",L("dailyTasks"));calendar.AddToClassList("room-toolbar-action");toolbar.Add(calendar);
            if(room.Rank("P1")>=RoomRank.SuperAdmin)
            {var settings=RoomIconButton(RoomIcon.Settings,RoomSettingsMenu,"room-settings",L("roomSettings"));settings.AddToClassList("room-toolbar-action");toolbar.Add(settings);}
            var back=RoomIconButton(RoomIcon.Power,RoomExitSheet,"room-exit",L("leaveRoom"));back.AddToClassList("room-toolbar-action");toolbar.Add(back);app.Add(toolbar);
        }
        private bool CanEditRoomIdentity(PreviewRoom room)=>IsRoomScreen(CurrentRoute)&&ActiveRoomStaff(room)&&room.Rank("P1")>=RoomRank.SuperAdmin;
        // A native TextField with one visible prompt, not Field() plus an external duplicate label.
        private TextField CompactRoomField(VisualElement parent,string key,string value,string id,int limit,bool multiline=false)
        {
            var field=new TextField {name=id,value=value??"",maxLength=limit,multiline=multiline,tooltip=L(key)};
            field.AddToClassList("room-compact-input");
            if(multiline)field.AddToClassList("room-compact-multiline");
            field.textEdition.placeholder=L(key);field.textEdition.hidePlaceholderOnFocus=false;
            BindInputDirection(field);parent.Add(field);return field;
        }
        private void RoomWelcomeSheet(PreviewRoom room)
        {
            if(!CanEditRoomIdentity(room))return;
            var sheet=RoomManagementSheet("roomWelcome");sheet.AddToClassList("room-identity-sheet");
            var body=RoomManagementScroll(sheet,238f);
            var welcome=CompactRoomField(body,"roomWelcome",room.Welcome,"room-edit-welcome",200,true);
            body.Add(ActionButton("roomSave",()=>
            {
                if(sheet.parent!=overlay||!CanEditRoomIdentity(room))return;
                room.Welcome=(welcome.value??"").Trim();
                var live=app.Q<Label>("room-chat-welcome");if(live!=null){live.text=string.IsNullOrWhiteSpace(room.Welcome)?L("welcome"):room.Welcome;ApplyTextFont(live,live.text);}
                RequestRoomDrawerClose(sheet.parent);
            },"primary room-save-button","room-save-welcome"));
        }
        private void RoomDetailsSheet()
        {
            EnsureRoomSeats();var room=social.Room;var sheet=RoomManagementSheet("roomDetailsTitle");sheet.AddToClassList("room-details-sheet");
            var body=RoomManagementScroll(sheet);
            var banner=RoomImage(room,true);if(banner!=null){var preview=Box("room-details-banner");preview.Add(RoomPhotoView(banner));body.Add(preview);}
            var hero=Box("room-editor-hero room-details-hero");hero.Add(RoomCover(room,"room-editor-cover"));
            var copy=Box("room-manage-copy");copy.Add(Label(PreviewRoomTitle(room),"room-manage-name"));
            var id=Label("ID: "+room.Id,"room-manage-note");id.languageDirection=LanguageDirection.LTR;copy.Add(id);hero.Add(copy);
            var level=Box("room-details-level");level.Add(RoomSocialMedallion("level","level",38,24));level.Add(Label(L("level")+" —","room-details-level-label"));hero.Add(level);body.Add(hero);
            var achievements=Box("room-details-section room-details-achievements");achievements.Add(Label(L("roomDetailsAchievements"),"room-details-section-title"));
            var art=Box("room-details-awards");art.Add(RoomSocialMedallion("award","achievements",38,24));art.Add(RoomSocialMedallion("crown","vip",38,24));art.Add(RoomSocialMedallion("level","level",38,24));achievements.Add(art);
            achievements.Add(Label(L("roomDetailsUnavailable"),"room-manage-note"));body.Add(achievements);
            var members=RegisteredRoomMembers(room);var audience=Box("room-details-section");
            audience.Add(RoomManagementRow("members",RoomMembersSheet,"room-details-members",members.Length.ToString()));
            var faces=Box("room-details-faces");foreach(var person in members.Take(6))
            {
                // Plain portraits, no cosmetic frame, crown, rank label or spectator status.
                var face=Box("room-details-member-face");face.name="room-details-member-face-"+person;
                face.tooltip=RoomProfileDetails(person)?.DisplayName??person;face.Add(RoomProfilePortrait(person,30));faces.Add(face);
            }
            audience.Add(faces);body.Add(audience);
            var info=Box("room-details-section");info.Add(Label(L("roomBio"),"room-details-section-title"));
            info.Add(Label(string.IsNullOrWhiteSpace(room.Bio)?L("roomBioEmpty"):room.Bio,"room-manage-note"));body.Add(info);
            var footer=Box("room-details-footer");var share=Button("",RoomShareSheet,"room-details-share","room-details-share");
            share.Add(new RoomGlyph(RoomIcon.Share,19){Ink=Color.white});share.Add(Label(L("shareRoom"),"room-details-share-label"));footer.Add(share);sheet.Add(footer);
        }
        private static string[] RegisteredRoomMembers(PreviewRoom room)
        {
            // Joined is the existing compatibility flag for the local account only.
            return room.Authority.MemberIds().Concat(room.Joined?new[]{"P1"}:new string[0])
                .Distinct(System.StringComparer.Ordinal).Where(id=>room.Rank(id)>=RoomRank.Member)
                .OrderByDescending(id=>room.Rank(id)).ThenBy(id=>id,System.StringComparer.Ordinal).ToArray();
        }
        private void RoomMembersSheet()
        {
            var members=RegisteredRoomMembers(social.Room);var sheet=RoomManagementSheet("members");
            sheet.AddToClassList("room-member-list-sheet");
            var body=RoomManagementScroll(sheet);body.name="room-member-list";
            // Membership can outlive presence. Do not make offline members look like live spectators.
            foreach(var person in members)
            {
                var room=social.Room;
                VisualElement row;
                if(ActiveRoomStaff(room)&&room.Authority.CanModerate("P1",person))
                    row=Button("",()=>OpenRoomManagedPerson(room,person),"room-audience-row room-manage-person room-registered-member","room-registered-member-"+person);
                else {row=Box("room-manage-person room-registered-member");row.name="room-registered-member-"+person;}
                row.Add(RoomProfilePortrait(person,34));var copy=Box("room-manage-copy");
                copy.Add(Label(RoomProfileDetails(person)?.DisplayName??(person=="P1"?L("you"):person),"room-manage-name"));
                row.Add(copy);body.Add(row);
            }
        }
        private void RoomSettingsMenu()=>OpenRoomSettingsDraft(null,null);
        private void OpenRoomSettingsDraft(string draftName,string draftBio)
        {
            var room=social.Room;if(!CanEditRoomIdentity(room))return;
            var sheet=RoomManagementSheet("roomSettings");sheet.AddToClassList("room-settings-sheet");sheet.AddToClassList("room-identity-sheet");
            var body=RoomManagementScroll(sheet,436f);
            var hero=Box("room-editor-hero room-settings-hero");hero.Add(RoomCover(room,"room-editor-cover"));
            var identity=Box("room-manage-copy");identity.Add(Label(PreviewRoomTitle(room),"room-manage-name room-settings-name"));
            var copyId=Button("",()=>GUIUtility.systemCopyBuffer=room.Id,"room-settings-id-copy","room-settings-copy-id");
            copyId.tooltip=L("copyRoomId");var idLabel=Label("ID: "+room.Id,"room-settings-id-text");idLabel.languageDirection=LanguageDirection.LTR;
            copyId.Add(idLabel);copyId.Add(new RoomGlyph(RoomIcon.Copy,14){Ink=new Color32(126,92,155,255)});identity.Add(copyId);hero.Add(identity);body.Add(hero);
            var cover=Box("room-settings-photo-group");var coverRow=RoomManagementRow("changeRoomPicture",()=>{if(sheet.parent==overlay&&CanEditRoomIdentity(room))PickRoomImage(room,false);},"room-settings-cover");
            coverRow.Insert(1,RoomCover(room,"room-settings-cover-art"));cover.Add(coverRow);
            var bannerRow=RoomManagementRow("roomChangeBanner",()=>{if(sheet.parent==overlay&&CanEditRoomIdentity(room))PickRoomImage(room,true);},"room-settings-banner");
            var bannerThumb=Box("room-settings-banner-art");var banner=RoomImage(room,true);if(banner!=null)bannerThumb.Add(RoomPhotoView(banner));else bannerThumb.Add(new RoomGlyph(RoomIcon.Image,20){Ink=new Color32(110,78,153,255)});bannerRow.Insert(1,bannerThumb);cover.Add(bannerRow);body.Add(cover);
            var name=CompactRoomField(body,"roomName",draftName??PreviewRoomTitle(room),"room-edit-name",32);
            var bio=CompactRoomField(body,"roomBio",draftBio??room.Bio,"room-edit-bio",160,true);
            foreach(var id in new System.Collections.Generic.List<string>(room.RoomRestrictions.Keys))room.IsRestricted(id,ModerationNow);
            body.Add(RoomManagementRow("roomRestrictions",()=>{if(sheet.parent==overlay&&CanEditRoomIdentity(room))RoomRestrictionsSheet();},"room-settings-restrictions",room.RoomRestrictions.Count.ToString(),icon:RoomIcon.Ban));
            var error=Label("","room-edit-error");error.name="room-edit-error";error.style.display=DisplayStyle.None;body.Add(error);
            body.Add(ActionButton("roomSave",()=>
            {
                if(sheet.parent!=overlay||!CanEditRoomIdentity(room))return;
                if(string.IsNullOrWhiteSpace(name.value)){error.text=L("roomNameRequired");error.style.display=DisplayStyle.Flex;return;}
                room.Name=name.value.Trim();room.Bio=(bio.value??"").Trim();
                if(room.Owner=="P1")roomName=room.Name;
                Show(CurrentRoute);
            },"primary room-save-button","room-save-details"));
        }
    }
}
