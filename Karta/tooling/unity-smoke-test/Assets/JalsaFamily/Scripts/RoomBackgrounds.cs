using System;
using UnityEngine;
using UnityEngine.UIElements;
using Jalsa.Rules.Sessions;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        // Stable IDs, unlock levels and art paths are deliberately separate from profile tiers.
        private sealed class RoomBackgroundOption
        {
            public readonly string Id, Title, Path;
            public readonly int RequiredLevel;
            public RoomBackgroundOption(string id,string title,string path,int level)
            {Id=id;Title=title;Path=path;RequiredLevel=level;}
        }
        private static readonly RoomBackgroundOption[] RoomBackgroundCatalog={
            new RoomBackgroundOption("garden","roomBgGarden","JalsaRoomV1/garden",1),
            new RoomBackgroundOption("moon","roomBgMoon","JalsaRoomBackgrounds/moon",2),
            new RoomBackgroundOption("oasis","roomBgOasis","JalsaRoomBackgrounds/oasis",3),
            new RoomBackgroundOption("ocean","roomBgOcean","JalsaRoomBackgrounds/ocean",4),
            new RoomBackgroundOption("rose","roomBgRose","JalsaRoomBackgrounds/rose",5),
            new RoomBackgroundOption("royal","roomBgRoyal","JalsaRoomBackgrounds/royal",6)
        };
        private static int BackgroundRoomLevel(PreviewRoom room)=>Mathf.Max(1,room.RoomLevel);
        private bool CanChangeRoomBackground(PreviewRoom room)
        {
            if(room==null||!ActiveRoomStaff(room))return false;
            var rank=room.Rank("P1");
            return rank==RoomRank.Owner||rank==RoomRank.SuperAdmin;
        }
        private static RoomBackgroundOption SelectedRoomBackground(PreviewRoom room)
        {
            foreach(var option in RoomBackgroundCatalog)
                if(option.Id==room.BackgroundId&&option.RequiredLevel<=BackgroundRoomLevel(room))return option;
            return RoomBackgroundCatalog[0];
        }
        private void ApplyRoomBackground(PreviewRoom room)
        {
            var option=SelectedRoomBackground(room);
            var texture=UiArtwork.Load<Texture2D>(option.Path);
            if(texture==null){option=RoomBackgroundCatalog[0];texture=UiArtwork.Load<Texture2D>(option.Path);}
            room.BackgroundId=option.Id;
            app.style.backgroundImage=texture!=null?new StyleBackground(texture):new StyleBackground(StyleKeyword.None);
        }
        private void RoomBackgroundSheet(PreviewRoom room)
        {
            if(!CanChangeRoomBackground(room))return;
            var sheet=RoomManagementSheet("roomBackgrounds");sheet.AddToClassList("room-background-picker");
            var body=RoomManagementScroll(sheet);body.name="room-background-list";
            var buttons=new Button[RoomBackgroundCatalog.Length];
            var statuses=new VisualElement[buttons.Length];
            var textures=new Texture2D[buttons.Length];
            void RefreshSelection()
            {
                var selected=SelectedRoomBackground(room);
                for(int i=0;i<buttons.Length;i++)
                {
                    var option=RoomBackgroundCatalog[i];bool locked=option.RequiredLevel>BackgroundRoomLevel(room);
                    bool chosen=option.Id==selected.Id&&textures[i]!=null;
                    bool available=!locked&&textures[i]!=null&&CanChangeRoomBackground(room);
                    buttons[i].EnableInClassList("room-bg-locked",locked);
                    buttons[i].EnableInClassList("room-bg-selected",chosen);
                    buttons[i].SetEnabled(available);
                    var status=statuses[i];status.Clear();
                    status.EnableInClassList("room-bg-check",chosen);
                    status.style.display=chosen||locked?DisplayStyle.Flex:DisplayStyle.None;
                    if(chosen||locked)status.Add(new RoomGlyph(chosen?RoomIcon.Check:RoomIcon.Lock,18));
                    buttons[i].tooltip=textures[i]==null?L("roomBackgroundMissing"):chosen?L("roomBackgroundSelected"):locked?L("roomBackgroundUnlock")+" "+option.RequiredLevel:L("roomBackgroundAvailable");
                }
            }
            VisualElement row=null;
            for(int i=0;i<RoomBackgroundCatalog.Length;i++)
            {
                int index=i;var option=RoomBackgroundCatalog[i];textures[i]=UiArtwork.Load<Texture2D>(option.Path);
                if(i%3==0){row=Box("room-bg-row");body.Add(row);}
                var card=Button("",()=>
                {
                    if(sheet.parent!=overlay)return;
                    if(!CanChangeRoomBackground(room)||option.RequiredLevel>BackgroundRoomLevel(room)||textures[index]==null){RefreshSelection();return;}
                    if(room.BackgroundId!=option.Id){room.BackgroundId=option.Id;ApplyRoomBackground(room);}
                    RefreshSelection();
                },"room-bg-card","room-background-"+option.Id);buttons[i]=card;
                var preview=Box("room-bg-preview");preview.pickingMode=PickingMode.Ignore;
                if(textures[i]!=null)preview.style.backgroundImage=new StyleBackground(textures[i]);card.Add(preview);
                var status=Box("room-bg-status");status.pickingMode=PickingMode.Ignore;status.name="room-background-status-"+option.Id;statuses[i]=status;preview.Add(status);
                row.Add(card);
            }
            RefreshSelection();
        }
    }
}
