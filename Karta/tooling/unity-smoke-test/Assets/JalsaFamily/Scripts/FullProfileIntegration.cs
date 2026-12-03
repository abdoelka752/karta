using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private UiRoute fullProfileReturn=UiRoute.Profile;
        private string fullProfileStatePerson;
        private FullProfileViewState fullProfileState=new FullProfileViewState();
        private static bool IsFullProfileRoute(UiRoute route)=>route==UiRoute.FullProfile||route==UiRoute.PersonProfile;
        private void RememberFullProfileNavigation(UiRoute route)
        {
            if(IsFullProfileRoute(CurrentRoute))
            {
                var previous=app?.Q<ScrollView>("fp-scroll");
                if(previous!=null)fullProfileState.Offsets[fullProfileState.SelectedTab]=previous.scrollOffset.y;
                fullProfileState.Suspended=true;
            }
            if(IsFullProfileRoute(route)&&!IsFullProfileRoute(CurrentRoute)&&CurrentRoute!=UiRoute.Conversation)
                fullProfileReturn=CurrentRoute;
        }
        internal void OpenFullProfile(string id)
        {
            if(id=="P1"){Show(UiRoute.FullProfile);return;}
            social.Person=id;Show(UiRoute.PersonProfile);
        }
        private void BuildIntegratedFullProfile()
        {
            string id=CurrentRoute==UiRoute.FullProfile?"P1":social.Person;
            bool self=id=="P1";
            social.People.TryGetValue(id??"",out var contact);
            var details=self?social.SelfProfile:contact?.Profile;
            if(details==null)
            {
                app.Add(BuildUnavailableFullProfileFrontend(()=>Show(fullProfileReturn)));return;
            }
            if(fullProfileStatePerson!=id){fullProfileStatePerson=id;fullProfileState=new FullProfileViewState();}
            var room=social.Rooms.Find(item=>item.Owner==id&&(id!="P1"||social.HasOwnRoom));
            var actions=new FullProfileFrontendActions
            {
                IsSelf=self,IsBlocked=contact?.Blocked==true,IsFriend=contact?.Friend==true,
                IsFollowing=contact?.Following==true,CanMessage=contact?.CanMessage==true,
                Back=()=>Show(fullProfileReturn),
                Metric=kind=>OpenFullProfileMetric(id,kind),
                Edit=self?(System.Action)EditLocalFullProfile:null,
                More=self?null:(System.Action)(()=>FullProfileMore(id)),
                RoomTitle=room==null?null:PreviewRoomTitle(room),
                OpenRoom=room==null?null:(System.Action)(()=>OpenPreviewRoom(room)),
                Follow=self?null:(System.Action)(()=>
                {
                    if(!social.People.TryGetValue(id,out var live)||live.Blocked)return;
                    live.Following=!live.Following;Show(CurrentRoute);
                }),
                Message=self?null:(System.Action)(()=>
                {
                    if(!social.People.TryGetValue(id,out var live)||live.Blocked)return;
                    OpenConversation(id);
                }),
                Invite=self?null:(System.Action)(()=>
                {
                    if(social.People.TryGetValue(id,out var live)&&live.CanMessage)InvitePlay(live);
                })
            };
            app.Add(BuildFullPersonProfileFrontend(id,details,actions,fullProfileState));
        }
        private void FullProfileMore(string id)
        {
            if(CurrentRoute!=UiRoute.PersonProfile||social.Person!=id||!social.People.TryGetValue(id,out var person))return;
            var sheet=Sheet("profile");sheet.AddToClassList("fp-more-sheet");
            PresentFullProfileSheet(sheet,FpTr("More","Plus","\u0627\u0644\u0645\u0632\u064a\u062f"));
            if(!person.Blocked)
            {
                var name=Label(string.IsNullOrWhiteSpace(person.Profile?.DisplayName)?id:person.Profile.DisplayName,"fp-more-name");
                name.name="fp-more-name";sheet.Add(name);
            }
            sheet.Add(ActionButton(person.Blocked?"unblock":"block",()=>
            {
                if(CurrentRoute!=UiRoute.PersonProfile||social.Person!=id||!social.People.TryGetValue(id,out var current))return;
                current.Blocked=!current.Blocked;Show(CurrentRoute);
            },"secondary","fp-block"));
            PanelNote(sheet,"previewSession");
        }
        private void PresentFullProfileSheet(VisualElement sheet,string heading)
        {
            sheet.AddToClassList("fp-profile-sheet");
            var profileStyle=Resources.Load<StyleSheet>("JalsaFullProfile");if(profileStyle!=null)sheet.styleSheets.Add(profileStyle);
            sheet.EnableInClassList("fp-edit-rtl",Language==UiLanguage.Darija);
            var grip=sheet.Q("app-drawer-grip");
            if(grip!=null){grip.Clear();grip.Add(Box("fp-edit-grip-bar"));}
            sheet.Q<Label>(className:"heading")?.RemoveFromHierarchy();
            var title=Box("fp-edit-title");title.Add(FpArt("title-plaque","fp-art-fill"));
            title.Add(Label(heading,"fp-edit-heading"));sheet.Add(title);
            var close=sheet.Q<Button>("sheet-close");
            if(close!=null){close.text="";close.tooltip=L("close");close.Add(FpGlyph("x",20,new Color32(72,38,92,255)));}

        }
        private void OpenFullProfileMetric(string id,string kind)
        {
            if(CurrentRoute!=UiRoute.FullProfile&&CurrentRoute!=UiRoute.PersonProfile)return;
            string current=CurrentRoute==UiRoute.FullProfile?"P1":social.Person;
            if(current!=id)return;
            social.People.TryGetValue(id??"",out var person);
            if(id!="P1"&&(person==null||person.Blocked))return;
            var details=id=="P1"?social.SelfProfile:person.Profile;
            if(details==null)return;
            int? value;string title;
            switch(kind)
            {
                case "relationships":value=details.RelationshipCount;title=L("miniProfileRelationships");break;
                case "gifts":value=details.GiftCount;title=L("miniProfileGifts");break;
                case "achievements":value=details.AchievementCount;title=L("miniProfileAchievements");break;
                case "level":value=details.Level;title=L("level");break;
                case "vip":value=details.VipTier;title=L("vipTitle");break;
                default:return;
            }
            var sheet=Sheet("profile");sheet.AddToClassList("fp-metric-sheet");PresentFullProfileSheet(sheet,title);
            var number=Label(MiniProfileValue(value),"fp-metric-exact");number.name="fp-metric-exact";number.languageDirection=LanguageDirection.LTR;sheet.Add(number);
            if(!value.HasValue||value.Value<0)sheet.Add(Label(FpTr("Not available yet","Pas encore disponible","\u0645\u0627\u0632\u0627\u0644 \u0645\u0627 \u0645\u062a\u0648\u0641\u0631\u0634"),"fp-metric-unavailable"));
            PanelNote(sheet,"previewSession");
        }
        private void EditLocalFullProfile()
        {
            if(CurrentRoute!=UiRoute.FullProfile)return;
            var sheet=Sheet("profile");sheet.AddToClassList("fp-edit-sheet");
            PresentFullProfileSheet(sheet,FpTr("Edit profile","Modifier le profil","\u062a\u0639\u062f\u064a\u0644 \u0627\u0644\u0628\u0631\u0648\u0641\u0627\u064a\u0644"));

            var name=new TextField(FpTr("Display name","Nom affiché","الاسم")){name="fp-edit-name",maxLength=40,value=social.SelfProfile.DisplayName??""};
            var bio=new TextField(FpTr("Bio","Bio","نبذة")){name="fp-edit-bio",maxLength=300,multiline=true,value=social.SelfProfile.Bio??""};
            BindInputDirection(name);BindInputDirection(bio);
            var nameHint=Label("","fp-edit-hint");nameHint.name="fp-edit-name-hint";
            var bioHint=Label("","fp-edit-hint");bioHint.name="fp-edit-bio-hint";
            sheet.Add(name);sheet.Add(nameHint);sheet.Add(bio);sheet.Add(bioHint);
            var save=ActionButton("roomSave",()=>
            {
                if(CurrentRoute!=UiRoute.FullProfile||string.IsNullOrWhiteSpace(name.value))return;
                social.SelfProfile.DisplayName=name.value.Trim();social.SelfProfile.Bio=bio.value.Trim();Show(UiRoute.FullProfile);
            },"primary","fp-edit-save");
            sheet.Add(save);
            void RefreshEditFeedback()
            {
                bool valid=!string.IsNullOrWhiteSpace(name.value);
                save.SetEnabled(valid);
                nameHint.text=valid?(name.value??"").Length+" / 40":FpTr("Enter a display name","Saisissez un nom", "\u062f\u062e\u0644 \u0627\u0644\u0627\u0633\u0645");
                nameHint.EnableInClassList("fp-edit-invalid",!valid);
                nameHint.languageDirection=valid?LanguageDirection.LTR:Language==UiLanguage.Darija?LanguageDirection.RTL:LanguageDirection.LTR;
                bioHint.text=(bio.value??"").Length+" / 300";bioHint.languageDirection=LanguageDirection.LTR;
            }
            name.RegisterValueChangedCallback(_=>RefreshEditFeedback());
            bio.RegisterValueChangedCallback(_=>RefreshEditFeedback());
            RefreshEditFeedback();
            PanelNote(sheet,"previewSession");
        }
    }
}
