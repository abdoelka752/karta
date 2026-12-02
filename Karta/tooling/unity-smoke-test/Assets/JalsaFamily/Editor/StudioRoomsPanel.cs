using System;
using System.Collections.Generic;
using System.Linq;
using Jalsa.Family.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.Editor
{
    // Editor fixtures only: no coupling to runtime RoomAuthority or account moderation.
    internal sealed class StudioRoomMember
    {
        public string id, name, role;
        public int mic;
        public bool present;
    }
    internal sealed class StudioDemoRoom
    {
        public string id,name,ownerId,background,cover;
        public int level;
        public bool closed;
        public readonly List<StudioRoomMember> members=new List<StudioRoomMember>();
        public readonly List<StudioUserAction> history=new List<StudioUserAction>();
        public int Occupied=>members.Count(m=>m.present&&m.mic>0);
        public int Present=>members.Count(m=>m.present);
        public int Members=>members.Count(m=>m.role!="Visitor");
        public bool OwnerPresent=>members.Any(m=>m.id==ownerId&&m.present);
        public string Status=>Present>0?"Live":"Idle";
        public string Privacy=>closed?"Closed":"Open";
    }
    internal sealed class StudioRoomsPanel : VisualElement
    {
        private readonly List<StudioDemoRoom> rooms=new List<StudioDemoRoom>();
        private readonly List<StudioDemoRoom> visible=new List<StudioDemoRoom>();
        internal int DemoCount=>rooms.Count;
        internal int LiveCount=>rooms.Count(r=>r.Present>0);
        private readonly VisualElement browser,detail,toolbar,footer;
        private readonly ScrollView scroll;
        private readonly ListView list;
        private readonly TextField search;
        private readonly Label count,empty,message;
        private StudioDemoRoom selected;
        private Image backgroundPreview;
        private bool narrow;
        private string activity="All activity",privacy="All privacy";
        public StudioRoomsPanel()
        {
            name="studio-rooms";AddToClassList("studio-page");AddToClassList("rooms-page");
            rooms.Add(Create("ROOM-DEMO-01","Garden Lounge","DEMO-1001",8,"JalsaRoomV1/garden",false,
                Person("DEMO-1001","Player 001","Owner",1,true),
                Person("DEMO-1002","Player 002","Super Admin",2,true),
                Person("DEMO-1004","Player 004","Admin",3,true),
                Person("ROOM-GUEST-01","Guest 01","Member",0,true),
                Person("ROOM-GUEST-02","Guest 02","Visitor",0,true)));
            rooms.Add(Create("ROOM-DEMO-02","Moon Lounge","DEMO-1002",12,"JalsaRoomBackgrounds/moon",true,
                Person("DEMO-1002","Player 002","Owner",0,false),
                Person("DEMO-1004","Player 004","Super Admin",1,true),
                Person("DEMO-1001","Player 001","Member",2,true)));
            rooms.Add(Create("ROOM-DEMO-03","Ocean Lounge","DEMO-1004",4,"JalsaRoomBackgrounds/ocean",false,
                Person("DEMO-1004","Player 004","Owner",0,false)));
            rooms[1].history.Add(new StudioUserAction{action="Close admission",reason="Sample owner action",utc="Demo fixture"});
            var header=new VisualElement();header.AddToClassList("dashboard-heading");Add(header);
            var title=new VisualElement();title.style.flexGrow=1;header.Add(title);
            title.Add(new Label("Voice Rooms"){name="dashboard-title"});
            var hint=new Label("Mock rooms · no live audio or server access");hint.AddToClassList("dashboard-hint");title.Add(hint);
            toolbar=new VisualElement();toolbar.AddToClassList("store-toolbar");Add(toolbar);
            search=new TextField{name="rooms-search"};search.textEdition.placeholder="Search room, ID or owner";search.AddToClassList("studio-search");toolbar.Add(search);
            search.RegisterValueChangedCallback(e=>Refresh());
            var activities=new DropdownField(new List<string>{"All activity","Live","Idle"},0){name="rooms-activity-filter"};
            toolbar.Add(activities);activities.RegisterValueChangedCallback(e=>{activity=e.newValue;Refresh();});
            var privacyField=new DropdownField(new List<string>{"All privacy","Open","Closed"},0){name="rooms-privacy-filter"};
            toolbar.Add(privacyField);privacyField.RegisterValueChangedCallback(e=>{privacy=e.newValue;Refresh();});
            count=new Label();count.AddToClassList("store-count");toolbar.Add(count);
            var body=new VisualElement();body.AddToClassList("store-body");Add(body);
            browser=new VisualElement();browser.AddToClassList("store-browser");body.Add(browser);
            list=new ListView(visible,80,()=>new VisualElement(),BindRow){name="rooms-list",selectionType=SelectionType.None,reorderable=false};
            list.virtualizationMethod=CollectionVirtualizationMethod.FixedHeight;list.AddToClassList("store-grid");browser.Add(list);
            empty=Line("No rooms match these filters.","store-empty");browser.Add(empty);
            detail=new VisualElement();detail.AddToClassList("store-inspector");body.Add(detail);
            scroll=new ScrollView(ScrollViewMode.Vertical);scroll.AddToClassList("studio-inspector-scroll");detail.Add(scroll);
            footer=new VisualElement();footer.AddToClassList("studio-inspector-actions");detail.Add(footer);
            message=Line("Room fixtures reset when the editor is rebuilt or closed. No runtime state changes.","store-message");Add(message);
            Refresh();ShowDetail();ApplyLayout();
        }
        private static StudioRoomMember Person(string id,string name,string role,int mic,bool present)
            =>new StudioRoomMember{id=id,name=name,role=role,mic=mic,present=present};
        private static StudioDemoRoom Create(string id,string name,string owner,int level,string background,bool closed,params StudioRoomMember[] people)
        {
            var room=new StudioDemoRoom{id=id,name=name,ownerId=owner,level=level,background=background,cover=background,closed=closed};
            room.members.AddRange(people);return room;
        }
        private static Label Line(string value,string cls)
        {
            var label=new Label(value){pickingMode=PickingMode.Ignore};label.AddToClassList(cls);return label;
        }
        private static Button ActionButton(string text,Action action,string name)
        {
            var button=new Button(action){text=text,name=name};button.AddToClassList("dashboard-button");return button;
        }
        private static Image Art(string key,string cls)
        {
            var image=new Image{scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore,image=UiArtwork.Load<Texture2D>(key)};
            image.AddToClassList(cls);return image;
        }
        private static string OwnerName(StudioDemoRoom room)=>room.members.Find(m=>m.id==room.ownerId)?.name??room.ownerId;
        private void Refresh()
        {
            string query=(search.value??"").Trim();
            visible.Clear();
            visible.AddRange(rooms.Where(r=>(activity=="All activity"||r.Status==activity)&&(privacy=="All privacy"||r.Privacy==privacy)&&
                (r.name+" "+r.id+" "+r.ownerId+" "+OwnerName(r)).IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0));
            count.text=visible.Count+" / "+rooms.Count+" rooms";
            list.style.display=visible.Count==0?DisplayStyle.None:DisplayStyle.Flex;
            empty.style.display=visible.Count==0?DisplayStyle.Flex:DisplayStyle.None;
            list.RefreshItems();
        }
        private void BindRow(VisualElement row,int index)
        {
            row.Clear();if(index<0||index>=visible.Count)return;
            var room=visible[index];
            var button=new Button(()=>{selected=room;ShowDetail();scroll.scrollOffset=Vector2.zero;ApplyLayout();list.RefreshItems();}){name="rooms-row-"+room.id,tooltip=room.id};
            button.AddToClassList("rooms-row");button.EnableInClassList("selected",selected==room);
            button.Add(Art(room.cover,"rooms-cover"));
            var identity=new VisualElement{pickingMode=PickingMode.Ignore};identity.AddToClassList("rooms-identity");
            identity.Add(Line(room.name,"users-name"));identity.Add(Line(room.id+" · "+OwnerName(room),"users-meta"));
            identity.Add(Line("Lv "+room.level+" · "+room.Members+" members · "+room.Occupied+"/10 mics","users-meta"));button.Add(identity);
            var states=new VisualElement{pickingMode=PickingMode.Ignore};states.AddToClassList("rooms-states");
            states.Add(RoomState(room.Status,room.Present>0));states.Add(RoomState(room.Privacy,!room.closed));button.Add(states);row.Add(button);
        }
        private static Label RoomState(string text,bool positive)
        {
            var label=Line(text,"studio-state");label.AddToClassList(positive?"studio-state-active":"studio-state-muted");return label;
        }
        public void SetNarrow(bool value){if(narrow==value)return;narrow=value;ApplyLayout();}
        private void ApplyLayout()
        {
            EnableInClassList("store-narrow",narrow);
            bool show=narrow&&selected!=null;
            toolbar.style.display=show?DisplayStyle.None:DisplayStyle.Flex;
            browser.style.display=show?DisplayStyle.None:DisplayStyle.Flex;
            detail.style.display=!narrow||show?DisplayStyle.Flex:DisplayStyle.None;
            var back=scroll.Q<Button>("rooms-back");if(back!=null)back.style.display=narrow?DisplayStyle.Flex:DisplayStyle.None;
        }
        public void RefreshArtwork()
        {
            list.RefreshItems();
            if(selected!=null&&backgroundPreview!=null)backgroundPreview.image=UiArtwork.Load<Texture2D>(selected.background);
        }
        private static VisualElement Section(VisualElement parent,string title)
        {
            var group=new VisualElement();group.AddToClassList("studio-form-group");group.Add(Line(title,"studio-section-title"));parent.Add(group);return group;
        }
        private void ShowDetail()
        {
            scroll.Clear();footer.Clear();backgroundPreview=null;
            if(selected==null){scroll.Add(Line("Select a room to view details.","store-empty"));return;}
            var room=selected;
            scroll.Add(ActionButton("Back to rooms",()=>{selected=null;ShowDetail();ApplyLayout();list.RefreshItems();search.Focus();},"rooms-back"));
            scroll.Add(Line(room.name,"inspector-title"));scroll.Add(Line(room.id,"inspector-key"));
            var states=new VisualElement();states.AddToClassList("rooms-detail-states");states.Add(RoomState(room.Status,room.Present>0));states.Add(RoomState(room.Privacy,!room.closed));scroll.Add(states);
            var art=Section(scroll,"Background preview");backgroundPreview=Art(room.background,"rooms-background");art.Add(backgroundPreview);
            if(room.background.StartsWith("JalsaRoomBackgrounds/"))art.Add(Line("Existing background resource; some original options are flat-color placeholders.","store-message"));
            var summary=Section(scroll,"Room details");
            summary.Add(Line("Owner: "+OwnerName(room)+" ("+room.ownerId+")","users-detail-line"));
            summary.Add(Line("Owner "+(room.OwnerPresent?"present":"away")+" · Room level "+room.level,"users-detail-line"));
            var counts=new VisualElement();counts.AddToClassList("studio-detail-metrics");summary.Add(counts);
            StudioUsersPanel.DetailMetric(counts,"Members",room.Members.ToString());
            StudioUsersPanel.DetailMetric(counts,"Present",room.Present.ToString());
            var seats=Section(scroll,"Microphones · "+room.Occupied+"/10 occupied");
            var grid=new VisualElement();grid.AddToClassList("rooms-mic-grid");seats.Add(grid);
            for(int i=1;i<=10;i++)
            {
                var occupant=room.members.Find(m=>m.present&&m.mic==i);
                var slot=new VisualElement();slot.AddToClassList("rooms-mic-slot");
                slot.EnableInClassList("occupied",occupant!=null);
                slot.Add(Line(i.ToString(),"rooms-mic-number"));
                slot.Add(Line(occupant==null?"Empty":occupant.name,"rooms-mic-caption"));
                slot.tooltip=occupant==null?"Empty microphone":occupant.name+" · "+occupant.role;grid.Add(slot);
            }
            var roster=Section(scroll,"Room roles & presence");
            foreach(var member in room.members)
            {
                var row=new VisualElement();row.AddToClassList("rooms-member-row");
                var identity=new VisualElement();identity.AddToClassList("rooms-member-identity");row.Add(identity);
                identity.Add(Line(member.name,"rooms-member-name"));
                identity.Add(Line(member.id+" · "+(member.present?(member.mic>0?"Mic "+member.mic:"Audience"):"Away"),"users-meta"));
                row.Add(Line(member.role,"rooms-member-role"));roster.Add(row);
            }
            var history=Section(scroll,"Room moderation history");
            if(room.history.Count==0)history.Add(Line("No actions in this session.","store-message"));
            foreach(var record in room.history.AsEnumerable().Reverse())
            {
                var entry=new VisualElement();entry.AddToClassList("users-history-entry");
                entry.Add(Line(record.action+" · "+record.utc,"users-name"));entry.Add(Line(record.reason,"store-message"));history.Add(entry);
            }
            // Demonstrate owner-only admission without evicting any current occupant.
            footer.Add(Line("Act as demo room owner (admission only).","store-message"));
            var reason=new TextField("Reason"){name="rooms-action-reason",maxLength=240};
            reason.textEdition.placeholder="Required for this action";footer.Add(reason);
            bool close=!room.closed;
            var action=ActionButton(close?"Close admission (demo)":"Reopen admission (demo)",()=>
            {
                string why=(reason.value??"").Trim();
                if(selected!=room||!CanChange(room,room.ownerId,close,why))return;
                if(!EditorUtility.DisplayDialog(close?"Close new admissions?":"Reopen admissions?",
                    room.name+"\n"+why+"\nCurrent occupants and roles remain unchanged.","Confirm","Cancel"))return;
                if(!ChangeAdmission(room,room.ownerId,close,why,DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss 'UTC'")))return;
                message.text=room.id+" · "+room.Privacy+" · local preview only";
                Refresh();ShowDetail();ApplyLayout();
            },"rooms-admission-action");
            action.AddToClassList("primary");action.SetEnabled(false);
            reason.SetEnabled(room.OwnerPresent);
            reason.RegisterValueChangedCallback(e=>action.SetEnabled(CanChange(room,room.ownerId,close,e.newValue)));
            footer.Add(action);
            if(!room.OwnerPresent)footer.Add(Line("Owner is away. Admission action unavailable; the room can remain live.","store-message"));
            ApplyLayout();
        }
        private static bool CanChange(StudioDemoRoom room,string actor,bool closed,string reason)
        {
            reason=(reason??"").Trim();
            return room!=null&&actor==room.ownerId&&room.OwnerPresent&&room.closed!=closed&&reason.Length>0&&reason.Length<=240;
        }
        private static bool ChangeAdmission(StudioDemoRoom room,string actor,bool closed,string reason,string utc)
        {
            if(!CanChange(room,actor,closed,reason))return false;
            room.closed=closed;
            room.history.Add(new StudioUserAction{action=(closed?"Close admission":"Reopen admission")+" by "+actor,reason=reason.Trim(),utc=utc});return true;
        }
        internal static bool ValidateModelProbe()
        {
            var room=Create("probe","Probe","owner",1,"",false,Person("owner","Owner","Owner",1,true),Person("admin","Admin","Admin",2,true));
            var other=Create("other","Other","away",1,"",false,Person("away","Away","Owner",0,false),Person("member","Member","Member",1,true));
            return !ChangeAdmission(room,"admin",true,"reason","test")&&!ChangeAdmission(room,"owner",true," ","test")&&
                ChangeAdmission(room,"owner",true,"reason","test")&&room.Present==2&&room.Occupied==2&&room.Members==2&&room.Status=="Live"&&
                !ChangeAdmission(room,"owner",true,"duplicate","test")&&ChangeAdmission(room,"owner",false,"reopen","test")&&
                !room.closed&&room.history.Count==2&&room.members[1].role=="Admin"&&!other.closed&&other.Status=="Live"&&
                !ChangeAdmission(other,"away",true,"reason","test");
        }
    }
}
