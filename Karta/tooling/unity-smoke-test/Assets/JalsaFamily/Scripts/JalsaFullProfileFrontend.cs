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
                var empty=Box("fp-empty");empty.Add(FpLucide("ban",42,new Color32(118,99,129,255)));
                empty.Add(Label(FpTr("This profile is blocked.","Ce profil est bloqué.","هاد البروفايل محظور."),"fp-empty-title"));root.Add(empty);
                return root;
            }
            var scroll=new ScrollView(ScrollViewMode.Vertical){name="fp-scroll",horizontalScrollerVisibility=ScrollerVisibility.Hidden,verticalScrollerVisibility=ScrollerVisibility.Hidden};
            scroll.AddToClassList("fp-scroll");
            scroll.touchScrollBehavior=ScrollView.TouchScrollBehavior.Clamped;
            root.Add(scroll);
            // One stage, one portrait. Existing circular demo avatars are not gallery photos.
            // Use the very same tier art as the accepted room Mini Profile.
            var identity=Box("fp-identity");scroll.Add(identity);
            var line=Box("fp-identity-line");identity.Add(line);
            var gallery=Box("fp-gallery");gallery.name="fp-gallery";line.Add(gallery);
            int tier=ProfileArtTier(details?.Level);
            if(tier>1)
            {
                gallery.Add(FpTexture("JalsaProfileArt/tier"+tier+"-header-v2","fp-stage-material",true));
                gallery.Add(FpTexture("JalsaProfileArt/tier"+tier+"-edge-left-v2","fp-edge fp-edge-left",true));
                gallery.Add(FpTexture("JalsaProfileArt/tier"+tier+"-edge-right-v2","fp-edge fp-edge-right",true));
            }
            else
            {
                gallery.Add(FpTexture("JalsaProfileArt/tier1-background","fp-stage-material fp-stage-neutral",true));
            }
            gallery.Add(FpPortrait(details,64,144));
            if(actions.IsSelf&&actions.AddPhoto!=null)
                gallery.Add(FpAction(FpTr("Add photo","Ajouter une photo","زيد صورة"),actions.AddPhoto,"fp-add","fp-add-photo"));
            var copy=Box("fp-copy");line.Add(copy);copy.Add(Label(name,"fp-name"));
            if(!string.IsNullOrEmpty(person))
            {
                var id=Button("",()=>GUIUtility.systemCopyBuffer=person,"fp-id","fp-copy-id");
                id.tooltip=FpTr("Copy ID","Copier l'identifiant","نسخ المعرّف");
                id.languageDirection=LanguageDirection.LTR;
                var idText=Label("ID: "+person,"fp-id-text");idText.languageDirection=LanguageDirection.LTR;
                id.Add(idText);id.Add(MiniSocialIcon("copy",14,new Color32(104,109,123,255)));copy.Add(id);
            }
            if(!actions.IsSelf&&(actions.IsFriend||actions.IsFollowing))
                copy.Add(Label(actions.IsFriend?FpTr("Friends","Amis","أصدقاء"):FpTr("Following","Abonné","متابَع"),"fp-relation"));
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
                        section.Add(FpRoom(actions.RoomTitle,actions.OpenRoom));
                    var card=Box("fp-paper");card.Add(FpSectionHeading(FpTr("About","À propos","نبذة"),"user-round"));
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
                    var card=Box("fp-relation-panel");
                    card.Add(FpTexture("JalsaProfileArt/crest-people","fp-relation-crest"));
                    card.Add(Label(FpTr("Relationships","Relations","العلاقات"),"fp-relation-title"));
                    var relationCount=Label(MiniProfileValue(details?.RelationshipCount),"fp-count");relationCount.languageDirection=LanguageDirection.LTR;card.Add(relationCount);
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
                if(actions.Edit!=null)footer.Add(FpFooterAction(FpTr("Edit profile","Modifier le profil","تعديل البروفايل"),"pencil",actions.Edit,"fp-edit",true));
            }
            else
            {
                if(actions.Follow!=null)footer.Add(FpFooterAction(actions.IsFollowing?FpTr("Unfollow","Se désabonner","إلغاء المتابعة"):FpTr("Follow","Suivre","تابع"),actions.IsFollowing?"check":"plus",actions.Follow,"fp-follow",true));
                if(actions.Message!=null)
                {
                    var msg=FpFooterAction(FpTr("Message","Message","رسالة"),"chat",actions.Message,"fp-message");
                    if(!actions.CanMessage)msg.tooltip=FpTr("Mutual follow required","Abonnement mutuel requis","خاص متابعة متبادلة");
                    footer.Add(msg);
                }
                if(actions.IsFriend&&actions.Invite!=null)footer.Add(FpFooterAction(FpTr("Play","Jouer","لعب"),"game",actions.Invite,"fp-invite"));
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
            FpPaint(chip,"JalsaMicArt/social-chip-"+kind);chip.Add(MiniSocialIcon(art,13,Color.white));
            var number=Label(MiniProfileValue(value),"fp-chip-value");number.languageDirection=LanguageDirection.LTR;chip.Add(number);return chip;
        }
        private static void FpPaint(VisualElement target,string key)
        {
            var texture=UiArtwork.Load<Texture2D>(key);
            if(texture!=null)target.style.backgroundImage=new StyleBackground(texture);
        }
        private static Image FpTexture(string key,string cls,bool stretch=false)
        {
            var image=new Image{image=UiArtwork.Load<Texture2D>(key),scaleMode=stretch?ScaleMode.StretchToFill:ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};
            foreach(var name in cls.Split(' '))image.AddToClassList(name);return image;
        }
        private static Image FpLucide(string key,float size,Color ink)
        {
            var image=new Image{vectorImage=UiArtwork.Load<VectorImage>("JalsaLucide/"+key),scaleMode=ScaleMode.ScaleToFit,tintColor=ink,pickingMode=PickingMode.Ignore};
            image.style.width=size;image.style.height=size;image.style.flexShrink=0;return image;
        }
        private Button FpFooterAction(string label,string icon,Action action,string id,bool accent=false)
        {
            var button=FpAction("",action,"fp-quick"+(accent?" fp-quick-accent":""),id);
            button.tooltip=label;
            var ink=accent?new Color32(118,69,159,255):new Color32(83,91,107,255);
            if(icon=="pencil")button.Add(FpLucide(icon,21,ink));
            else button.Add(MiniSocialIcon(icon,21,ink));
            button.Add(Label(label,"fp-quick-label"));return button;
        }
        private VisualElement FpSectionHeading(string title,string icon)
        {
            var row=Box("fp-section-heading");
            row.Add(FpLucide(icon,18,new Color32(100,74,130,255)));
            row.Add(Label(title,"fp-heading"));return row;
        }
        private Button FpRoom(string title,Action open)
        {
            var room=FpAction("",open,"fp-room","fp-open-room");room.tooltip=title;
            FpPaint(room,"JalsaMicArt/social-card-gifts");
            var badge=Box("fp-room-medallion");FpPaint(badge,"JalsaMicArt/social-chip-gifts");
            badge.Add(MiniSocialIcon("game",23,Color.white));room.Add(badge);
            var text=Box("fp-room-copy");text.Add(Label(title,"fp-room-title"));
            text.Add(Label(FpTr("Enter room","Entrer dans le salon","دخل للروم"),"fp-room-sub"));room.Add(text);
            room.Add(FpLucide(Language==UiLanguage.Darija?"chevron-left":"chevron-right",20,new Color32(100,74,130,255)));
            return room;
        }
        private VisualElement FpShelf(string title,int? count,string tone,string art)
        {
            // Room materials, ribbon and existing metric art; no fabricated trophies.
            var kind=art=="award"?"achievements":"gifts";
            var shelf=Box("fp-shelf fp-shelf-"+tone);
            var material=Box("fp-shelf-material");FpPaint(material,"JalsaMicArt/social-card-"+kind);shelf.Add(material);
            var banner=Box("fp-shelf-banner");
            banner.Add(FpTexture("JalsaMicArt/ribbon-left","fp-banner-edge"));
            var plaque=Box("fp-plaque");FpPaint(plaque,"JalsaMicArt/ribbon-center");plaque.Add(Label(title,"fp-plaque-title"));banner.Add(plaque);
            banner.Add(FpTexture("JalsaMicArt/ribbon-right","fp-banner-edge"));shelf.Add(banner);
            var num=Label(MiniProfileValue(count),"fp-shelf-count");num.languageDirection=LanguageDirection.LTR;shelf.Add(num);
            var slots=Box("fp-slots");
            for(int i=0;i<3;i++)
            {
                var pedestal=Box("fp-pedestal");
                var slot=Box("fp-slot");FpPaint(slot,"JalsaMicArt/social-chip-"+kind);
                slot.Add(MiniSocialIcon(art,25,Color.white));pedestal.Add(slot);
                pedestal.Add(FpTexture("JalsaMicArt/level-"+(tone=="gold"?"gold":"lilac"),"fp-pedestal-base",true));
                slots.Add(pedestal);
            }
            shelf.Add(slots);
            shelf.Add(Label(count==0?FpTr("Nothing here yet","Aucun élément","ما كاين والو دابا"):
                FpTr("Collection details unavailable","Détails indisponibles","تفاصيل المجموعة غير متاحة"),"fp-shelf-note"));
            return shelf;
        }
        private VisualElement BuildUnavailableFullProfileFrontend(Action back)
        {
            var root=Box("full-profile");root.name="full-person-profile";root.EnableInClassList("fp-rtl",Language==UiLanguage.Darija);
            var style=Resources.Load<StyleSheet>("JalsaFullProfile");if(style!=null)root.styleSheets.Add(style);
            var top=Box("fp-top");top.Add(FpIconButton(Language==UiLanguage.Darija?"chevron-right":"chevron-left",back,FpTr("Back","Retour","رجوع"),"fp-back"));
            top.Add(Label(FpTr("Profile","Profil","البروفايل"),"fp-top-name"));top.Add(Box("fp-top-spacer"));root.Add(top);
            var empty=Box("fp-empty");empty.Add(FpTexture("JalsaProfileArt/crest-people","fp-empty-crest"));
            empty.Add(Label(FpTr("Profile unavailable","Profil indisponible","البروفايل غير متاح"),"fp-empty-title"));
            root.Add(empty);return root;
        }
    }
}
