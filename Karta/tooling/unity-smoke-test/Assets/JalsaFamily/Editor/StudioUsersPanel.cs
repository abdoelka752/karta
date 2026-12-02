using System;
using System.Collections.Generic;
using System.Linq;
using Jalsa.Family.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.Editor
{
    // Fictional session fixtures. No connection to runtime people, entitlements or accounts.
    internal sealed class StudioDemoUser
    {
        public string id,name,avatar;
        public int level,vip,coins,diamonds;
        public bool suspended;
        public readonly List<string> inventory=new List<string>();
        public readonly List<StudioUserAction> history=new List<StudioUserAction>();
        public string Status=>suspended?"Suspended":"Active";
    }
    internal sealed class StudioUserAction
    {
        public string action,reason,utc;
    }
    internal sealed class StudioUsersPanel : VisualElement
    {
        private readonly List<StudioDemoUser> users=new List<StudioDemoUser>();
        private readonly List<StudioDemoUser> visible=new List<StudioDemoUser>();
        private readonly ListView list;
        private readonly VisualElement browser,detail,toolbar,footer,tableHeader;
        private bool compactTable=true;
        internal int DemoCount=>users.Count;
        internal int ActiveCount=>users.Count(u=>!u.suspended);
        internal long TotalCoins=>users.Sum(u=>(long)u.coins);
        internal long TotalDiamonds=>users.Sum(u=>(long)u.diamonds);
        private readonly ScrollView scroll;
        private readonly Label count,empty,message;
        private readonly TextField search;
        private StudioDemoUser selected;
        private bool narrow;
        private string filter="All statuses",sort="Name (A–Z)";
        public StudioUsersPanel()
        {
            name="studio-users";AddToClassList("studio-page");AddToClassList("users-page");
            users.Add(Create("DEMO-1001","Player 001","JalsaProfileArt/demo-avatar-1",12,2,12500,320,false,"Royal Frame","Garden Room"));
            users.Add(Create("DEMO-1002","Player 002","JalsaProfileArt/demo-avatar-2",24,4,8700,150,false,"Golden Frame"));
            users.Add(Create("DEMO-1003","Player 003","JalsaProfileArt/demo-avatar-3",5,0,1200,0,true));
            users.Add(Create("DEMO-1004","Player 004","JalsaProfileArt/demo-avatar-4",9,1,4500,80,false,"Royal Frame"));
            users[2].history.Add(new StudioUserAction{action="Suspend",reason="Sample moderation record",utc="Demo fixture"});
            var header=new VisualElement();header.AddToClassList("dashboard-heading");Add(header);
            var title=new VisualElement();title.style.flexGrow=1;header.Add(title);
            title.Add(new Label("Users"){name="dashboard-title"});
            var hint=new Label("Mock accounts · session only · no real access changes");hint.AddToClassList("dashboard-hint");title.Add(hint);
            toolbar=new VisualElement();toolbar.AddToClassList("store-toolbar");Add(toolbar);
            search=new TextField{name="users-search"};search.textEdition.placeholder="Search name or user ID";search.AddToClassList("studio-search");toolbar.Add(search);
            search.RegisterValueChangedCallback(e=>Refresh());
            var statuses=new DropdownField(new List<string>{"All statuses","Active","Suspended"},0){name="users-status-filter"};toolbar.Add(statuses);
            statuses.RegisterValueChangedCallback(e=>{filter=e.newValue;Refresh();});
            var sorts=new DropdownField(new List<string>{"Name (A–Z)","Level (high)","Coins (high)"},0){name="users-sort"};toolbar.Add(sorts);
            sorts.RegisterValueChangedCallback(e=>{sort=e.newValue;Refresh();});
            count=new Label();count.AddToClassList("store-count");toolbar.Add(count);
            var body=new VisualElement();body.AddToClassList("store-body");Add(body);
            browser=new VisualElement();browser.AddToClassList("store-browser");body.Add(browser);
            tableHeader=new VisualElement();tableHeader.AddToClassList("users-table-header");
            tableHeader.Add(Line("User / ID","users-column-identity"));
            AddColumn(tableHeader,"Level","users-column-small");AddColumn(tableHeader,"VIP","users-column-small");
            AddColumn(tableHeader,"Coins","users-column-money");AddColumn(tableHeader,"Diamonds","users-column-money");
            AddColumn(tableHeader,"Status","users-column-status");browser.Add(tableHeader);
            list=new ListView(visible,64,()=>new VisualElement(),BindRow){name="users-list",selectionType=SelectionType.None,reorderable=false};
            list.virtualizationMethod=CollectionVirtualizationMethod.FixedHeight;list.AddToClassList("store-grid");browser.Add(list);
            browser.RegisterCallback<GeometryChangedEvent>(e=>UpdateTableWidth(e.newRect.width));
            empty=new Label("No demo accounts match these filters.");empty.AddToClassList("store-empty");browser.Add(empty);
            detail=new VisualElement();detail.AddToClassList("store-inspector");body.Add(detail);
            scroll=new ScrollView(ScrollViewMode.Vertical);scroll.AddToClassList("studio-inspector-scroll");detail.Add(scroll);
            footer=new VisualElement();footer.AddToClassList("studio-inspector-actions");detail.Add(footer);
            message=new Label("Preview only. Account actions reset when the editor window is rebuilt or closed.");message.AddToClassList("store-message");Add(message);
            EnableInClassList("users-compact-table",true);
            Refresh();ShowDetail();ApplyLayout();
        }
        private static StudioDemoUser Create(string id,string name,string avatar,int level,int vip,int coins,int diamonds,bool suspended,params string[] items)
        {
            var user=new StudioDemoUser{id=id,name=name,avatar=avatar,level=level,vip=vip,coins=coins,diamonds=diamonds,suspended=suspended};
            user.inventory.AddRange(items);return user;
        }
        internal static Label StateLabel(string state)
        {
            var label=new Label(state){pickingMode=PickingMode.Ignore};label.AddToClassList("studio-state");
            label.AddToClassList(state=="Active"?"studio-state-active":state=="Suspended"||state=="Archived"?"studio-state-muted":"studio-state-draft");return label;
        }
        private static Button ActionButton(string label,Action action,string name,bool primary=false)
        {
            var button=new Button(action){text=label,name=name};button.AddToClassList("dashboard-button");if(primary)button.AddToClassList("primary");return button;
        }
        private static Image Avatar(StudioDemoUser user,string cls)
        {
            var image=new Image{scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore,image=UiArtwork.Load<Texture2D>(user.avatar)};
            image.AddToClassList(cls);return image;
        }
        private static Label Line(string text,string cls)
        {
            var label=new Label(text){pickingMode=PickingMode.Ignore};label.AddToClassList(cls);return label;
        }
        private void Refresh()
        {
            string query=(search.value??"").Trim();
            var matches=users.Where(u=>(filter=="All statuses"||u.Status==filter)&&
                (u.name.IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0||u.id.IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0));
            visible.Clear();
            if(sort=="Level (high)")visible.AddRange(matches.OrderByDescending(u=>u.level).ThenBy(u=>u.id));
            else if(sort=="Coins (high)")visible.AddRange(matches.OrderByDescending(u=>u.coins).ThenBy(u=>u.id));
            else visible.AddRange(matches.OrderBy(u=>u.name,StringComparer.OrdinalIgnoreCase).ThenBy(u=>u.id));
            count.text=visible.Count+" / "+users.Count+" users";
            list.style.display=visible.Count==0?DisplayStyle.None:DisplayStyle.Flex;
            empty.style.display=visible.Count==0?DisplayStyle.Flex:DisplayStyle.None;
            list.RefreshItems();
        }
        private void BindRow(VisualElement row,int index)
        {
            row.Clear();if(index<0||index>=visible.Count)return;
            var user=visible[index];
            var button=new Button(()=>{selected=user;ShowDetail();scroll.scrollOffset=Vector2.zero;ApplyLayout();list.RefreshItems();}){name="users-row-"+user.id,tooltip=user.id};
            button.AddToClassList("users-row");button.EnableInClassList("selected",selected==user);
            button.Add(Avatar(user,"users-avatar"));
            var identity=new VisualElement{pickingMode=PickingMode.Ignore};identity.AddToClassList("users-identity");button.Add(identity);
            identity.Add(Line(user.name,"users-name"));
            identity.Add(Line(user.id,"users-meta"));
            var compact=Line("Lv "+user.level+" · VIP "+user.vip+" · "+user.coins.ToString("N0")+" C / "+user.diamonds.ToString("N0")+" D","users-meta");
            compact.AddToClassList("users-compact-summary");identity.Add(compact);
            AddColumn(button,user.level.ToString(),"users-column-small");
            AddColumn(button,user.vip.ToString(),"users-column-small");
            AddColumn(button,user.coins.ToString("N0"),"users-column-money");
            AddColumn(button,user.diamonds.ToString("N0"),"users-column-money");
            var stateBox=new VisualElement{pickingMode=PickingMode.Ignore};stateBox.AddToClassList("users-column-status");stateBox.Add(StateLabel(user.Status));button.Add(stateBox);row.Add(button);
        }
        private static void AddColumn(VisualElement parent,string text,string cls)
        {
            var label=Line(text,cls);label.AddToClassList("users-table-column");parent.Add(label);
        }
        private void UpdateTableWidth(float width)
        {
            if(width<=0||float.IsNaN(width))return;
            bool next=width<670;
            if(next==compactTable)return;
            compactTable=next;EnableInClassList("users-compact-table",next);
        }
        public void SetNarrow(bool value){if(narrow==value)return;narrow=value;ApplyLayout();}
        private void ApplyLayout()
        {
            EnableInClassList("store-narrow",narrow);
            bool show=narrow&&selected!=null;
            toolbar.style.display=show?DisplayStyle.None:DisplayStyle.Flex;
            browser.style.display=show?DisplayStyle.None:DisplayStyle.Flex;
            detail.style.display=!narrow||show?DisplayStyle.Flex:DisplayStyle.None;
            var back=scroll.Q<Button>("users-back");if(back!=null)back.style.display=narrow?DisplayStyle.Flex:DisplayStyle.None;
        }
        private void ShowDetail()
        {
            scroll.Clear();footer.Clear();
            if(selected==null){scroll.Add(Line("Select a demo user to view details.","store-empty"));return;}
            var user=selected;
            scroll.Add(ActionButton("Back to users",()=>{selected=null;ShowDetail();ApplyLayout();list.RefreshItems();search.Focus();},"users-back"));
            var profile=new VisualElement();profile.AddToClassList("users-profile");scroll.Add(profile);
            profile.Add(Avatar(user,"users-profile-avatar"));profile.Add(Line(user.name,"inspector-title"));profile.Add(Line(user.id,"inspector-key"));profile.Add(StateLabel(user.Status));
            var info=Section(scroll,"Account");
            var accountRow=new VisualElement();accountRow.AddToClassList("studio-detail-metrics");info.Add(accountRow);
            DetailMetric(accountRow,"Level",user.level.ToString());DetailMetric(accountRow,"VIP",user.vip.ToString());
            var balance=Section(scroll,"Balances (demo)");
            var balanceRow=new VisualElement();balanceRow.AddToClassList("studio-detail-metrics");balance.Add(balanceRow);
            DetailMetric(balanceRow,"Coins",user.coins.ToString("N0"),"studio-coins");DetailMetric(balanceRow,"Diamonds",user.diamonds.ToString("N0"),"studio-diamonds");
            var owned=Section(scroll,"Inventory (sample)");
            if(user.inventory.Count==0)owned.Add(Line("No owned items.","store-message"));
            foreach(string item in user.inventory)owned.Add(Line(item,"users-detail-line"));
            var history=Section(scroll,"Action history");
            if(user.history.Count==0)history.Add(Line("No moderation actions in this session.","store-message"));
            foreach(var record in user.history.AsEnumerable().Reverse())
            {
                var entry=new VisualElement();entry.AddToClassList("users-history-entry");
                entry.Add(Line(record.action+" · "+record.utc,"users-name"));
                entry.Add(Line(record.reason,"store-message"));history.Add(entry);
            }
            var reason=new TextField("Reason"){name="users-action-reason",maxLength=240};reason.textEdition.placeholder="Required for this action";footer.Add(reason);
            bool suspend=!user.suspended;
            var action=ActionButton(suspend?"Suspend (demo)":"Restore (demo)",()=>
            {
                if(selected!=user||user.suspended==suspend)return;
                string why=(reason.value??"").Trim();
                if(string.IsNullOrWhiteSpace(why)){message.text="Enter a reason.";return;}
                if(!EditorUtility.DisplayDialog(suspend?"Suspend demo account?":"Restore demo account?",
                    user.name+" ("+user.id+")\n"+why+"\nOnly this local fixture changes.","Confirm","Cancel"))return;
                if(!Transition(user,suspend,why,DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss 'UTC'")))return;
                message.text=user.id+" · "+user.Status+" · local preview only";
                Refresh();ShowDetail();ApplyLayout();
            },"users-action",true);
            action.SetEnabled(false);reason.RegisterValueChangedCallback(e=>action.SetEnabled(!string.IsNullOrWhiteSpace(e.newValue)));footer.Add(action);
            ApplyLayout();
        }
        internal static void DetailMetric(VisualElement parent,string title,string value,string colorClass=null)
        {
            var tile=new VisualElement();tile.AddToClassList("studio-detail-metric");parent.Add(tile);
            tile.Add(Line(title,"users-meta"));var label=Line(value,"studio-detail-value");if(colorClass!=null)label.AddToClassList(colorClass);tile.Add(label);
        }
        private static VisualElement Section(VisualElement parent,string title)
        {
            var group=new VisualElement();group.AddToClassList("studio-form-group");group.Add(Line(title,"studio-section-title"));parent.Add(group);return group;
        }
        private static bool Transition(StudioDemoUser user,bool suspend,string reason,string utc)
        {
            reason=(reason??"").Trim();
            if(user==null||user.suspended==suspend||reason.Length==0||reason.Length>240)return false;
            user.suspended=suspend;
            user.history.Add(new StudioUserAction{action=suspend?"Suspend":"Restore",reason=reason,utc=utc});
            return true;
        }
        internal static bool ValidateModelProbe()
        {
            var user=Create("probe","Probe","",1,0,10,20,false,"Sample");
            return !Transition(user,true," ","test")&&Transition(user,true,"Reason","test")&&
                !Transition(user,true,"Duplicate","test")&&Transition(user,false,"Restored","test")&&
                !user.suspended&&user.coins==10&&user.diamonds==20&&user.inventory.Count==1&&user.history.Count==2;
        }
    }
}
