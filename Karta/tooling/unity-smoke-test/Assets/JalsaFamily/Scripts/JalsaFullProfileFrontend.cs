using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    // Presentation snapshot and callbacks only. Engineering must recheck permissions at execution.
    public sealed class FullProfileViewState
    {
        public int SelectedTab;
        public bool Suspended;
        public readonly float[] Offsets=new float[3];
    }
    public sealed class FullProfileFrontendActions
    {
        public bool IsSelf, IsBlocked, IsFriend, IsFollowing, CanMessage;
        public string RoomTitle;
        public Action Back, Edit, More, Follow, Message, Invite, OpenRoom, AddPhoto;
    }

    public sealed partial class JalsaApp
    {
        private string FpTr(string en,string fr,string ar)
            => Language==UiLanguage.Darija?ar:Language==UiLanguage.French?fr:en;

        // Mount in a bounded flex column, never inside the generic page ScrollView.
        // No route or state mutations except calling supplied callbacks.
        internal VisualElement BuildFullPersonProfileFrontend(string person,PreviewProfileDetails details,FullProfileFrontendActions actions,FullProfileViewState state=null)
        {
            if(actions==null)throw new ArgumentNullException(nameof(actions));
            state=state??new FullProfileViewState();
            state.Suspended=false;
            bool restoring=false;
            bool rtl=Language==UiLanguage.Darija;
            var root=Box("full-profile");root.name="full-person-profile";
            root.EnableInClassList("fp-rtl",rtl);
            var style=Resources.Load<StyleSheet>("JalsaFullProfile");
            if(style!=null)root.styleSheets.Add(style);
            bool blocked=!actions.IsSelf&&actions.IsBlocked;
            var name=blocked?FpTr("Blocked player","Joueur bloqué","لاعب محظور"):
                string.IsNullOrWhiteSpace(details?.DisplayName)?(actions.IsSelf?L("you"):person??FpTr("Player","Joueur","لاعب")):details.DisplayName;
            var top=Box("fp-top");root.Add(top);
            top.Add(FpIconButton(rtl?"chevron-right":"chevron-left",actions.Back,FpTr("Back","Retour","رجوع"),"fp-back"));
            var compact=Box("fp-compact");top.Add(compact);
            VisualElement compactPortrait=null;
            if(!blocked){compactPortrait=FpPortrait(details,36,54);compact.Add(compactPortrait);compactPortrait.style.display=DisplayStyle.None;}
            compact.Add(Label(name,"fp-top-name"));
            top.Add(FpIconButton(actions.IsSelf?"pencil":"more",actions.IsSelf?actions.Edit:actions.More,
                actions.IsSelf?FpTr("Edit profile","Modifier le profil","تعديل البروفايل"):FpTr("More","Plus","المزيد"),"fp-more"));
            if(blocked)
            {
                root.Add(Label(FpTr("This profile is blocked.","Ce profil est bloqué.","هاد البروفايل محظور."),"fp-blocked"));
                return root;
            }
            var scroll=new ScrollView(ScrollViewMode.Vertical){name="fp-scroll",horizontalScrollerVisibility=ScrollerVisibility.Hidden,verticalScrollerVisibility=ScrollerVisibility.Hidden};
            scroll.AddToClassList("fp-scroll");
            scroll.touchScrollBehavior=ScrollView.TouchScrollBehavior.Clamped;
            root.Add(scroll);
            var gallery=Box("fp-gallery");gallery.name="fp-gallery";scroll.Add(gallery);
            var tex=FpPhoto(details);
            if(tex!=null)
            {
                var cover=new Image{image=tex,scaleMode=ScaleMode.ScaleAndCrop,pickingMode=PickingMode.Ignore};
                cover.AddToClassList("fp-cover");gallery.Add(cover);
            }
            else
            {
                var fallback=Box("fp-fallback");fallback.Add(FpPortrait(details,92,140));
                fallback.Add(Label(FpTr("No photo yet","Aucune photo","ما كايناش صورة"),"fp-muted"));gallery.Add(fallback);
            }
            if(actions.IsSelf&&actions.AddPhoto!=null)gallery.Add(FpAction(FpTr("Add photo","Ajouter une photo","زيد صورة"),actions.AddPhoto,"fp-add","fp-add-photo"));
            var identity=Box("fp-identity");scroll.Add(identity);
            var line=Box("fp-identity-line");identity.Add(line);
            line.Add(FpPortrait(details,58,88));
            var copy=Box("fp-copy");line.Add(copy);copy.Add(Label(name,"fp-name"));
            if(!string.IsNullOrEmpty(person))
            {
                var id=Button("ID: "+person,()=>GUIUtility.systemCopyBuffer=person,"fp-id","fp-copy-id");
                id.languageDirection=LanguageDirection.LTR;copy.Add(id);
            }
            if(!actions.IsSelf&&(actions.IsFriend||actions.IsFollowing))
                copy.Add(Label(actions.IsFriend?FpTr("Friends","Amis","أصدقاء"):FpTr("Following","Abonné","متابَع"),"fp-muted"));
            var chips=Box("fp-chips");identity.Add(chips);
            chips.Add(FpMetric("heart",details?.RelationshipCount,"relationships",L("miniProfileRelationships")));
            chips.Add(FpMetric("gift",details?.GiftCount,"gifts",L("miniProfileGifts")));
            chips.Add(FpMetric("award",details?.AchievementCount,"achievements",L("miniProfileAchievements")));
            chips.Add(FpMetric("level",details?.Level,"level",L("level")));
            chips.Add(FpMetric("crown",details?.VipTier,"vip",L("vipTitle")));
            var inline=Box("fp-tabs");inline.name="fp-tabs-inline";scroll.Add(inline);
            var sticky=Box("fp-tabs fp-sticky");sticky.name="fp-tabs-sticky";sticky.style.display=DisplayStyle.None;
            var section=Box("fp-section");scroll.Add(section);
            var labels=new[]{FpTr("Profile","Profil","البروفايل"),FpTr("Honor","Honneurs","الإنجازات"),FpTr("Relations","Relations","العلاقات")};
            var keys=new[]{"profile","honor","relationships"};
            var buttons=new Button[3];var pinnedButtons=new Button[3];
            bool pinned=false;
            IVisualElementScheduledItem restoreTask=null;
            void Select(int index)
            {
                state.SelectedTab=index;
                for(int i=0;i<3;i++)
                {
                    buttons[i].EnableInClassList("fp-active",i==index);
                    pinnedButtons[i].EnableInClassList("fp-active",i==index);
                }
                section.Clear();
                if(index==0)
                {
                    if(!string.IsNullOrWhiteSpace(actions.RoomTitle)&&actions.OpenRoom!=null)
                        section.Add(FpAction(actions.RoomTitle,actions.OpenRoom,"fp-room","fp-open-room"));
                    var card=Box("fp-paper");card.Add(Label(FpTr("About","À propos","نبذة"),"fp-heading"));
                    card.Add(Label(string.IsNullOrWhiteSpace(details?.Bio)?FpTr("No bio provided","Aucune bio renseignée","ما كايناش نبذة"):details.Bio,"fp-body"));
                    section.Add(card);
                }
                else if(index==1)
                {
                    section.Add(FpShelf(FpTr("Achievements","Récompenses","الإنجازات"),details?.AchievementCount,"gold","award"));
                    section.Add(FpShelf(FpTr("Gifts","Cadeaux","الهدايا"),details?.GiftCount,"lilac","gift"));
                }
                else
                {
                    var card=Box("fp-paper");card.Add(Label(FpTr("Relationships","Relations","العلاقات"),"fp-heading"));
                    card.Add(Label(MiniProfileValue(details?.RelationshipCount),"fp-count"));
                    card.Add(Label(actions.IsSelf?FpTr("Relationship details unavailable","Détails indisponibles","تفاصيل العلاقات غير متاحة"):
                        actions.IsFriend?FpTr("Mutual follow","Abonnement mutuel","متابعة متبادلة"):
                        actions.IsFollowing?FpTr("Following","Abonné","متابَع"):FpTr("Not following","Non abonné","ما متابعوش"),"fp-body"));section.Add(card);
                }
                restoring=true;restoreTask?.Pause();
                float requestedOffset=state.Offsets[index];
                int stableTicks=0;float previousHeight=-1;
                restoreTask=scroll.schedule.Execute(()=>
                {
                    float height=scroll.contentContainer.layout.height;
                    if(scroll.panel==null||scroll.contentViewport.layout.height<=0||section.layout.height+1<scroll.contentViewport.layout.height-46)return;
                    stableTicks=Mathf.Abs(height-previousHeight)<.5f?stableTicks+1:0;previousHeight=height;
                    if(stableTicks<2)return;
                    scroll.scrollOffset=new Vector2(0,requestedOffset);
                    restoring=false;Sync();restoreTask.Pause();
                }).Every(16);
            }
            for(int i=0;i<3;i++)
            {
                int n=i;buttons[i]=Button(labels[i],()=>Select(n),"fp-tab","fp-tab-"+keys[i]);
                pinnedButtons[i]=Button(labels[i],()=>Select(n),"fp-tab","fp-pinned-"+keys[i]);
                inline.Add(buttons[i]);sticky.Add(pinnedButtons[i]);
            }
            void Sync()
            {
                if(float.IsNaN(inline.layout.y)||inline.layout.y<=0)return;
                pinned=scroll.scrollOffset.y>=inline.layout.y;
                sticky.style.display=pinned?DisplayStyle.Flex:DisplayStyle.None;
                inline.style.visibility=pinned?Visibility.Hidden:Visibility.Visible;
                if(compactPortrait!=null)compactPortrait.style.display=pinned?DisplayStyle.Flex:DisplayStyle.None;
            }
            // Overlay does not alter the scroll geometry. Avoid nested vertical scrolls.
            Action<float> changed=value=>{if(!restoring&&!state.Suspended)state.Offsets[state.SelectedTab]=value;Sync();};
            scroll.verticalScroller.valueChanged+=changed;
            root.RegisterCallback<DetachFromPanelEvent>(_=>{scroll.verticalScroller.valueChanged-=changed;restoreTask?.Pause();});
            scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(e=>{section.style.minHeight=Mathf.Max(0,e.newRect.height-46);Sync();});
            inline.RegisterCallback<GeometryChangedEvent>(_=>Sync());
            Select(Mathf.Clamp(state.SelectedTab,0,2));
            var footer=Box("fp-footer");
            if(actions.IsSelf)
            {
                if(actions.Edit!=null)footer.Add(FpAction(FpTr("Edit profile","Modifier le profil","تعديل البروفايل"),actions.Edit,"fp-primary","fp-edit"));
            }
            else
            {
                if(actions.Follow!=null)footer.Add(FpAction(actions.IsFollowing?FpTr("Unfollow","Se désabonner","إلغاء المتابعة"):FpTr("Follow","Suivre","تابع"),actions.Follow,"fp-primary","fp-follow"));
                if(actions.Message!=null)
                {
                    var msg=FpAction(FpTr("Message","Message","رسالة"),actions.Message,"fp-secondary","fp-message");
                    if(!actions.CanMessage)msg.tooltip=FpTr("Mutual follow required","Abonnement mutuel requis","خاص متابعة متبادلة");
                    footer.Add(msg);
                }
                if(actions.IsFriend&&actions.Invite!=null)footer.Add(FpAction(FpTr("Play","Jouer","لعب"),actions.Invite,"fp-secondary","fp-invite"));
            }
            if(footer.childCount>0)root.Add(footer);
            root.Add(sticky);return root;
        }

        private static Texture2D FpPhoto(PreviewProfileDetails details)
            =>string.IsNullOrEmpty(details?.PreviewAvatarAsset)?null:ProfileArt(details.PreviewAvatarAsset);

        private VisualElement FpPortrait(PreviewProfileDetails details,float aperture,float outer)
        {
            var portrait=Box("fp-portrait");portrait.style.width=outer;portrait.style.height=outer;
            var tex=FpPhoto(details);
            if(tex!=null)
            {
                // Rounded background avoids native Image/overflow clipping turning the aperture white.
                var image=Box("fp-avatar");image.pickingMode=PickingMode.Ignore;
                image.style.backgroundImage=new StyleBackground(tex);
                image.style.backgroundSize=new BackgroundSize(BackgroundSizeType.Cover);
                image.style.width=aperture;image.style.height=aperture;portrait.Add(image);
            }
            else portrait.Add(RoomAvatar(aperture));
            AddTierFrame(portrait,details?.Level,outer,false);return portrait;
        }
        private Button FpAction(string title,Action action,string cls,string id)
        {var b=Button(title,()=>action?.Invoke(),"fp-action "+cls,id);b.SetEnabled(action!=null);return b;}
        private Button FpIconButton(string key,Action action,string title,string id)
        {
            var b=FpAction("",action,"fp-icon-button",id);b.tooltip=title;
            if(key=="more")b.Add(MiniSocialIcon("more",20,new Color32(56,30,77,255)));
            else
            {
                var tex=UiArtwork.Load<VectorImage>("JalsaLucide/"+key);
                if(tex!=null)
                {
                    var icon=new Image{vectorImage=tex,tintColor=new Color32(56,30,77,255),scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};
                    icon.AddToClassList("fp-icon");b.Add(icon);
                }
                else b.text=key=="pencil"?title:key=="chevron-right"?"›":"‹";
            }
            return b;
        }
        private VisualElement FpMetric(string art,int? value,string kind,string title)
        {
            var chip=Box("fp-chip fp-chip-"+kind);chip.name="fp-metric-"+kind;chip.tooltip=title;
            chip.Add(MiniSocialIcon(art,14,Color.white));
            var number=Label(MiniProfileValue(value),"fp-chip-value");number.languageDirection=LanguageDirection.LTR;chip.Add(number);return chip;
        }
        private static VisualElement FpArt(string key,string cls)
        {
            var image=new Image{vectorImage=UiArtwork.Load<VectorImage>("JalsaProfileArt/"+key),scaleMode=ScaleMode.StretchToFill,pickingMode=PickingMode.Ignore};
            image.AddToClassList(cls);return image;
        }
        private VisualElement FpShelf(string title,int? count,string tone,string art)
        {
            var shelf=Box("fp-shelf fp-shelf-"+tone);
            shelf.Add(FpArt("honor-shelf-"+tone,"fp-shelf-art"));
            var plaque=Box("fp-plaque");plaque.Add(FpArt("honor-plaque-"+tone,"fp-plaque-art"));plaque.Add(Label(title,"fp-plaque-title"));shelf.Add(plaque);
            var num=Label(MiniProfileValue(count),"fp-shelf-count");num.languageDirection=LanguageDirection.LTR;shelf.Add(num);
            var slots=Box("fp-slots");
            for(int i=0;i<3;i++)
            {
                var slot=Box("fp-slot");slot.Add(FpArt("honor-slot","fp-slot-art"));
                slot.Add(MiniSocialIcon(art,24,new Color32(123,91,145,150)));slots.Add(slot);
            }
            shelf.Add(slots);shelf.Add(Label(count==0?FpTr("Nothing here yet","Aucun élément","ما كاين والو دابا"):
                FpTr("Collection details unavailable","Détails indisponibles","تفاصيل المجموعة غير متاحة"),"fp-shelf-note"));return shelf;
        }
    }
}
