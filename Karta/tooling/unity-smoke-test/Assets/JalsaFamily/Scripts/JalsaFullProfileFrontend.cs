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
        public Action<string> Metric;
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
            if(!blocked){compactPortrait=FpPortrait(details,52);compact.Add(compactPortrait);compactPortrait.style.display=DisplayStyle.None;}
            compact.Add(Label(name,"fp-top-name"));
            top.Add(FpIconButton(actions.IsSelf?"pencil":"more",actions.IsSelf?actions.Edit:actions.More,
                actions.IsSelf?FpTr("Edit profile","Modifier le profil","تعديل البروفايل"):FpTr("More","Plus","المزيد"),"fp-more"));
            if(blocked)
            {
                var empty=Box("fp-empty");empty.Add(FpGlyph("ban",34,new Color32(104,109,123,255)));empty.Add(Label(FpTr("This profile is blocked.","Ce profil est bloqué.","هاد البروفايل محظور."),"fp-empty-title"));root.Add(empty);
                return root;
            }
            var scroll=new ScrollView(ScrollViewMode.Vertical){name="fp-scroll",horizontalScrollerVisibility=ScrollerVisibility.Hidden,verticalScrollerVisibility=ScrollerVisibility.Hidden};
            scroll.AddToClassList("fp-scroll");
            scroll.touchScrollBehavior=ScrollView.TouchScrollBehavior.Clamped;
            root.Add(scroll);
            // One identity stage; no fabricated cover or enlarged duplicate demo photo.
            var identity=Box("fp-identity");scroll.Add(identity);
            var line=Box("fp-identity-line");line.name="fp-gallery";identity.Add(line);
            line.Add(FpPortrait(details,146));
            var copy=Box("fp-copy");line.Add(copy);
            var nameplate=Box("fp-nameplate");nameplate.Add(FpArt("identity-backplate","fp-art-fill"));
            var nameLabel=Label(name,"fp-name");nameLabel.tooltip=name;nameplate.Add(nameLabel);copy.Add(nameplate);
            if(!string.IsNullOrEmpty(person))
            {
                var id=Button("",()=>GUIUtility.systemCopyBuffer=person,"fp-id","fp-copy-id");
                id.tooltip=FpTr("Copy ID","Copier l'identifiant","نسخ المعرّف");id.languageDirection=LanguageDirection.LTR;
                var idText=Label("ID: "+person,"fp-id-text");idText.languageDirection=LanguageDirection.LTR;idText.tooltip=person;
                id.Add(idText);id.Add(FpGlyph("copy",15,new Color32(104,109,123,255)));copy.Add(id);
            }
            if(!actions.IsSelf&&(actions.IsFriend||actions.IsFollowing))
                copy.Add(Label(actions.IsFriend?FpTr("Friends","Amis","أصدقاء"):FpTr("Following","Abonné","متابَع"),"fp-relation"));
            if(actions.IsSelf&&actions.AddPhoto!=null)
                copy.Add(FpAction(FpTr("Add photo","Ajouter une photo","زيد صورة"),actions.AddPhoto,"fp-add","fp-add-photo"));
            var chips=Box("fp-chips");identity.Add(chips);
            chips.Add(FpMetric("heart",details?.RelationshipCount,"relationships",L("miniProfileRelationships"),actions.Metric));
            chips.Add(FpMetric("gift",details?.GiftCount,"gifts",L("miniProfileGifts"),actions.Metric));
            chips.Add(FpMetric("award",details?.AchievementCount,"achievements",L("miniProfileAchievements"),actions.Metric));
            chips.Add(FpMetric("level",details?.Level,"level",L("level"),actions.Metric));
            chips.Add(FpMetric("crown",details?.VipTier,"vip",L("vipTitle"),actions.Metric));
            var inline=Box("fp-tabs");inline.name="fp-tabs-inline";scroll.Add(inline);
            var sticky=Box("fp-tabs fp-sticky");sticky.name="fp-tabs-sticky";sticky.style.display=DisplayStyle.None;
            var section=Box("fp-section");scroll.Add(section);
            var labels=new[]{FpTr("Profile","Profil","البروفايل"),FpTr("Honor","Honneurs","الإنجازات"),FpTr("Relations","Relations","العلاقات")};
            var keys=new[]{"profile","honor","relationships"};
            var buttons=new Button[3];var pinnedButtons=new Button[3];
            bool pinned=false;
            IVisualElementScheduledItem restoreTask=null;
            // Lifetime is this mounted profile snapshot; never share trees between people/routes.
            var tabContents=new VisualElement[3][];
            int mountedTab=-1;
            void Select(int index)
            {
                if(mountedTab==index)return;
                mountedTab=index;
                state.SelectedTab=index;
                for(int i=0;i<3;i++)
                {
                    buttons[i].EnableInClassList("fp-active",i==index);
                    pinnedButtons[i].EnableInClassList("fp-active",i==index);
                }
                section.Clear();
                if(tabContents[index]!=null)
                {
                    foreach(var element in tabContents[index])section.Add(element);
                }
                else
                {
                    if(index==0)
                    {
                        if(!string.IsNullOrWhiteSpace(actions.RoomTitle)&&actions.OpenRoom!=null)
                        {
                            var rail=Box("fp-content-rail");rail.Add(FpRoom(actions.RoomTitle,actions.OpenRoom));section.Add(rail);
                        }
                        var card=Box("fp-paper");var heading=Box("fp-section-heading");heading.Add(FpGlyph("user-round",18,new Color32(100,74,130,255)));heading.Add(Label(FpTr("About","À propos","نبذة"),"fp-heading"));card.Add(heading);
                        card.Add(Label(string.IsNullOrWhiteSpace(details?.Bio)?FpTr("No bio provided","Aucune bio renseignée","ما كايناش نبذة"):details.Bio,"fp-body"));
                        section.Add(card);
                    }
                    else if(index==1)
                    {
                        var shelves=Box("fp-honor-grid");section.Add(shelves);
                        shelves.Add(FpShelf(FpTr("Achievements","Récompenses","الإنجازات"),details?.AchievementCount,"gold","award"));
                        shelves.Add(FpShelf(FpTr("Gifts","Cadeaux","الهدايا"),details?.GiftCount,"lilac","gift"));
                    }
                    else
                    {
                        var card=Box("fp-relation-panel");card.Add(FpGlyph("users",32,new Color32(100,74,130,255)));card.Add(Label(FpTr("Relationships","Relations","العلاقات"),"fp-heading"));
                        var count=Label(MiniProfileValue(details?.RelationshipCount),"fp-count");count.languageDirection=LanguageDirection.LTR;card.Add(count);
                        card.Add(Label(actions.IsSelf?FpTr("Relationship details unavailable","Détails indisponibles","تفاصيل العلاقات غير متاحة"):
                            actions.IsFriend?FpTr("Mutual follow","Abonnement mutuel","متابعة متبادلة"):
                            actions.IsFollowing?FpTr("Following","Abonné","متابَع"):FpTr("Not following","Non abonné","ما متابعوش"),"fp-body"));section.Add(card);
                    }
                    tabContents[index]=new System.Collections.Generic.List<VisualElement>(section.Children()).ToArray();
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
                if(actions.Edit!=null)footer.Add(FpQuick(FpTr("Edit profile","Modifier le profil","تعديل البروفايل"),"pencil",actions.Edit,"fp-edit",true));
            }
            else
            {
                if(actions.Follow!=null)footer.Add(FpQuick(actions.IsFollowing?FpTr("Unfollow","Se désabonner","إلغاء المتابعة"):FpTr("Follow","Suivre","تابع"),actions.IsFollowing?"check":"plus",actions.Follow,"fp-follow",true));
                if(actions.Message!=null)
                {
                    var msg=FpQuick(FpTr("Message","Message","رسالة"),"message-circle",actions.Message,"fp-message");
                    if(!actions.CanMessage)msg.tooltip=FpTr("Mutual follow required","Abonnement mutuel requis","خاص متابعة متبادلة");
                    footer.Add(msg);
                }
                if(actions.IsFriend&&actions.Invite!=null)footer.Add(FpQuick(FpTr("Play","Jouer","لعب"),"game",actions.Invite,"fp-invite"));
            }
            if(footer.childCount>0)root.Add(footer);
            root.Add(sticky);return root;
        }

        private static Texture2D FpPhoto(PreviewProfileDetails details)
            =>string.IsNullOrEmpty(details?.PreviewAvatarAsset)?null:ProfileArt(details.PreviewAvatarAsset);

        private const string FpArtRoot="JalsaFullProfileArtV1/";
        private VisualElement FpPortrait(PreviewProfileDetails details,float outer)
        {
            var portrait=Box("fp-portrait");portrait.style.width=outer;portrait.style.height=outer;
            // Safe 0.44 photo aperture from ART108; contrasting backing disk fills the
            // larger visible opening without distorting the original overlay.
            float aperture=outer*.44f;
            var backing=Box("fp-portrait-backing");backing.pickingMode=PickingMode.Ignore;
            backing.style.width=outer*.60f;backing.style.height=outer*.60f;portrait.Add(backing);
            var tex=FpPhoto(details);
            if(tex!=null)
            {
                var image=Box("fp-avatar");image.pickingMode=PickingMode.Ignore;
                image.style.backgroundImage=new StyleBackground(tex);
                image.style.backgroundSize=new BackgroundSize(BackgroundSizeType.Cover);
                image.style.width=aperture;image.style.height=aperture;backing.Add(image);
            }
            else backing.Add(RoomAvatar(aperture));
            var frame=FpArt("portrait-tier"+ProfileArtTier(details?.Level),"fp-art-fill");frame.name="fp-original-frame";
            portrait.Add(frame);return portrait;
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
        private VisualElement FpMetric(string art,int? value,string kind,string title,Action<string> action)
        {
            string valueText=MiniProfileValue(value);
            float width=Mathf.Clamp(valueText.Length*7+30,60,100);
            var chip=Button("",()=>action?.Invoke(kind),"fp-chip","fp-metric-"+kind);chip.tooltip=title+": "+valueText;
            chip.style.width=width;
            var face=Box("fp-chip-face");face.style.width=width;face.style.height=width/3f;face.pickingMode=PickingMode.Ignore;chip.Add(face);
            face.Add(FpArt("metric-"+kind,"fp-art-fill"));
            Color ink=kind=="achievements"||kind=="vip"?(Color)new Color32(56,30,77,255):Color.white;
            face.Add(MiniSocialIcon(art,12,ink));
            var number=Label(valueText,"fp-chip-value");number.languageDirection=LanguageDirection.LTR;
            number.style.color=ink;number.tooltip=valueText;face.Add(number);return chip;
        }
        private static Image FpArt(string key,string cls)
        {
            var image=new Image{image=UiArtwork.Load<Texture2D>(FpArtRoot+key),scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};
            image.AddToClassList(cls);return image;
        }
        private static Image FpGlyph(string key,float size,Color ink)
        {
            var image=new Image{vectorImage=UiArtwork.Load<VectorImage>("JalsaLucide/"+key),scaleMode=ScaleMode.ScaleToFit,tintColor=ink,pickingMode=PickingMode.Ignore};
            image.style.width=size;image.style.height=size;image.style.flexShrink=0;return image;
        }
        private Button FpQuick(string title,string glyph,Action action,string id,bool accent=false)
        {
            var button=FpAction("",action,"fp-quick",id);button.tooltip=title;
            var ink=accent?new Color32(118,69,159,255):new Color32(83,91,107,255);
            if(glyph=="game")button.Add(MiniSocialIcon("game",22,ink));else button.Add(FpGlyph(glyph,22,ink));
            var label=Label(title,"fp-quick-label");label.style.color=(Color)ink;button.Add(label);return button;
        }
        private Button FpRoom(string title,Action open)
        {
            var room=FpAction("",open,"fp-room","fp-open-room");room.tooltip=title;
            room.Add(FpArt("room-entry","fp-art-fill"));
            room.Add(FpGlyph("users",22,new Color32(72,38,92,255)));
            var copy=Box("fp-room-copy");copy.Add(Label(title,"fp-room-title"));copy.Add(Label(FpTr("Enter room","Entrer dans le salon","دخل للروم"),"fp-room-sub"));room.Add(copy);
            room.Add(FpGlyph(Language==UiLanguage.Darija?"chevron-left":"chevron-right",18,new Color32(72,38,92,255)));
            return room;
        }
        private VisualElement FpShelf(string title,int? count,string tone,string art)
        {
            var shelf=Box("fp-shelf");
            var heading=Box("fp-honor-heading");
            var plaque=Box("fp-plaque");plaque.Add(FpArt("title-plaque","fp-art-fill"));plaque.Add(Label(title,"fp-plaque-title"));heading.Add(plaque);
            var num=Label(MiniProfileValue(count),"fp-shelf-count");num.languageDirection=LanguageDirection.LTR;heading.Add(num);shelf.Add(heading);
            var display=Box("fp-honor-display");display.Add(FpArt(tone=="gold"?"honor-surround-warm":"honor-surround-lilac","fp-art-fill"));
            var slots=Box("fp-slots");display.Add(slots);
            // These muted glyphs indicate unavailable/empty slots, not owned awards.
            for(int i=0;i<3;i++)
            {
                var slot=Box("fp-slot");slot.Add(MiniSocialIcon(art,18,new Color32(104,76,127,140)));
                slot.Add(FpArt("pedestal","fp-pedestal"));slots.Add(slot);
            }
            shelf.Add(display);
            shelf.Add(Label(count==0?FpTr("Nothing here yet","Aucun élément","ما كاين والو دابا"):
                FpTr("Collection details unavailable","Détails indisponibles","تفاصيل المجموعة غير متاحة"),"fp-shelf-note"));return shelf;
        }
        private VisualElement BuildUnavailableFullProfileFrontend(Action back)
        {
            var root=Box("full-profile");root.name="full-person-profile";root.EnableInClassList("fp-rtl",Language==UiLanguage.Darija);
            var style=Resources.Load<StyleSheet>("JalsaFullProfile");if(style!=null)root.styleSheets.Add(style);
            var top=Box("fp-top");top.Add(FpIconButton(Language==UiLanguage.Darija?"chevron-right":"chevron-left",back,FpTr("Back","Retour","رجوع"),"fp-back"));
            top.Add(Label(FpTr("Profile","Profil","البروفايل"),"fp-top-name"));top.Add(Box("fp-top-spacer"));root.Add(top);
            var empty=Box("fp-empty");empty.Add(FpGlyph("user-round",36,new Color32(104,109,123,255)));
            empty.Add(Label(FpTr("Profile unavailable","Profil indisponible","البروفايل غير متاح"),"fp-empty-title"));root.Add(empty);return root;
        }
    }
}
