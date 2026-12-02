using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        // Appearance only. Never use the profile level to grant room authority, VIP or ownership.
        internal static int ProfileArtTier(int? level)
        {
            int value=level.GetValueOrDefault(1);
            return value>=12?4:value>=8?3:value>=4?2:1;
        }
        private PreviewProfileDetails RoomProfileDetails(string person)
        {
            if(person=="P1")return social.SelfProfile;
            if(social.People.TryGetValue(person,out var contact))return contact.Profile;
            return social.Room.DemoViewers.TryGetValue(person,out var demo)?demo:null;
        }
        private static Texture2D ProfileArt(string asset)=>UiArtwork.Load<Texture2D>("JalsaProfileArt/"+asset);
        private static VisualElement ProfileArtImage(string asset,string cls)
        {
            var element=Box(cls);element.pickingMode=PickingMode.Ignore;
            var tex=ProfileArt(asset);if(tex!=null)element.style.backgroundImage=new StyleBackground(tex);
            return element;
        }
        private VisualElement RoomProfilePortrait(string person,float size)
        {
            var details=RoomProfileDetails(person);
            var texture=string.IsNullOrEmpty(details?.PreviewAvatarAsset)?null:ProfileArt(details.PreviewAvatarAsset);
            if(texture==null)return RoomAvatar(size);
            var image=new Image {image=texture,scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};
            image.style.width=size;image.style.height=size;image.style.flexShrink=0;return image;
        }
        // Identical canvas and aperture for every piece. Assembled PNG is kept as a static fallback.
        private void AddTierFrame(VisualElement avatar,int? level,float size,bool animated,string name=null)
        {
            int tier=ProfileArtTier(level);string key="tier"+tier+"-";
            var frame=Box("room-tier-frame");frame.name=name??"room-tier-frame";frame.pickingMode=PickingMode.Ignore;
            frame.style.width=size;frame.style.height=size;frame.style.left=Length.Percent(50);frame.style.top=Length.Percent(50);
            frame.style.translate=new Translate(Length.Percent(-50),Length.Percent(-50),0);
            avatar.Add(frame);
            var ring=ProfileArt(key+"ring");
            if(ring==null)
            {
                var fallback=ProfileArt(key+"assembled");if(fallback!=null)frame.style.backgroundImage=new StyleBackground(fallback);return;
            }
            var ornaments=new System.Collections.Generic.List<VisualElement>();
            var names=new[]{"ring","wing-left","wing-right","crown","gem","ribbon"};
            foreach(var part in names)
            {
                var texture=ProfileArt(key+part);if(texture==null)continue;
                var layer=Box("room-tier-layer");layer.name="room-tier-"+part;layer.pickingMode=PickingMode.Ignore;
                layer.style.backgroundImage=new StyleBackground(texture);frame.Add(layer);
                if(part!="ring")ornaments.Add(layer);
            }
            if(!animated||tier==1||ornaments.Count==0)return;
            // Animate ornaments only, with subpixel travel; no layout rebuild or touch target changes.
            // One scheduler per visible mini profile. Pause when detached (e.g. navigation / dismiss).
            IVisualElementScheduledItem motion=null;
            motion=frame.schedule.Execute(()=>
            {
                if(frame.panel==null){motion?.Pause();return;}
                float wave=Mathf.Sin((float)Time.realtimeSinceStartupAsDouble*1.7f);
                foreach(var part in ornaments)
                {
                    float dx=part.name.EndsWith("left")?-.85f*wave:part.name.EndsWith("right")?.85f*wave:0;
                    float dy=part.name.EndsWith("crown")?-.85f*wave:part.name.EndsWith("gem")?.85f*wave:0;
                    part.style.translate=new Translate(dx,dy,0);
                    part.style.opacity=part.name.EndsWith("gem")?.94f+.06f*Mathf.Sin((float)Time.realtimeSinceStartupAsDouble*2f):.985f+.015f*wave;
                }
            }).Every(50);
            frame.RegisterCallback<DetachFromPanelEvent>(e=>motion?.Pause());
        }
        private void ApplyTierProfileArt(VisualElement sheet,VisualElement banner,VisualElement stage,Button more,int? level)
        {
            int tier=ProfileArtTier(level);sheet.AddToClassList("room-profile-tier-"+tier);
            // Low level deliberately has only the copper avatar ring; no upper decoration.
            if(tier==1)return;
            // A soft patterned header behind the identity, not a nameplate behind the avatar.
            string key="tier"+tier+"-";
            var background=ProfileArt(key+"header-v2");
            if(background!=null)banner.style.backgroundImage=new StyleBackground(background);
            var edge=Box("room-tier-profile-top room-tier-edge-"+tier);edge.pickingMode=PickingMode.Ignore;
            // Each rank has its own full-width material/ornament artwork, split into mirrored sides.
            // The avatar remains independent and overlaps the edge. No nameplate or hit target change.
            edge.Add(ProfileArtImage(key+"edge-left-v2","room-tier-edge-art room-tier-edge-left"));
            edge.Add(ProfileArtImage(key+"edge-right-v2","room-tier-edge-art room-tier-edge-right"));
            stage.Insert(0,edge);
            // More remains an unpainted 44px hit target; no tier-specific circle.

        }
        private static void PaintRoomSocialSwitch(VisualElement toggle,bool on)
        {
            bool changed=toggle.ClassListContains("room-mic-switch-on")!=on;
            toggle.EnableInClassList("room-mic-switch-on",on);
            if(MicArtSkin(toggle,on?"switch-on":"switch-off"))
            {
                toggle.RemoveFromClassList("room-mic-switch-fallback");toggle.Clear();
            }
            else
            {
                toggle.AddToClassList("room-mic-switch-fallback");toggle.style.backgroundImage=new StyleBackground(StyleKeyword.None);
                if(toggle.childCount==0){var knob=Box("room-mic-switch-knob");knob.pickingMode=PickingMode.Ignore;toggle.Add(knob);}
            }
            if(changed&&toggle.panel!=null)FadeRoomElement(toggle,.72f,.14f);
        }
        private Button RoomSocialSwitchRow(string key,RoomIcon icon,string id,System.Func<bool> state,System.Func<bool> change,string onTooltip="roomMicUnlock",string offTooltip="roomMicLock")
        {
            var toggle=Box("room-mic-switch");toggle.name=id+"-switch";toggle.pickingMode=PickingMode.Ignore;
            Button row=null;
            void Sync(){bool on=state();PaintRoomSocialSwitch(toggle,on);row.tooltip=L(on?onTooltip:offTooltip);}
            row=MicSocialRow(key,icon,()=>{if(change())Sync();else Toast(L("seatUnavailable"));},id);
            row.Add(toggle);Sync();return row;
        }
        // Reusable header/surface for room management & utility sheets. The mic uses
        // its existing specialized ribbon/controls; the mini profile uses the tier art.
        private void DecorateSharedRoomDrawer(VisualElement sheet,string title)
        {
            var grip=sheet.Q("room-drawer-grip");if(grip==null||sheet.ClassListContains("room-premium-managed"))return;
            sheet.AddToClassList("room-premium-managed");
            var surface=Box("room-premium-surface");surface.pickingMode=PickingMode.Ignore;
            MicArtSkin(surface,"row-surface");
            sheet.Insert(0,surface);
            VisualElement crest;
            if(title=="tableGuestVoice")crest=MicArtElement("crest","room-premium-crest");
            else
            {
                string key=title=="changeGame"||title=="seatGameSeat"||title.StartsWith("table")||title.StartsWith("ronda")||title=="suit"?"cards":title=="roomManagementCenter"||title=="roomAuditTitle"||title=="roomSettings"||title=="roomBackgrounds"||title=="roomInfo"||title=="roomTools"||title=="roomRestrictions"||title=="roomExitOptions"?"settings":title=="roomDetailsTitle"||title=="dailyTasks"||title=="roomGiftPreview"?"royal":"people";
                crest=ProfileArtImage("crest-"+key,"room-premium-crest");
            }
            grip.Add(crest);
        }
    }
}
