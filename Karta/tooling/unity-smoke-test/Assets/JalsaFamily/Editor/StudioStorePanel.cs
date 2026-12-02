using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Jalsa.Family.UI;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Jalsa.Family.Editor
{
    // Editor-only mock catalog: never writes player data or the shared artwork catalog.
    [Serializable] internal sealed class StudioStoreItem
    {
        public string id, name, arabic, french, artworkKey, assetGuid;
        public string category="Frames", currency="Coins", status="Draft";
        public int price, days=7;
        public bool permanent;
        public StudioStoreItem Copy() => (StudioStoreItem)MemberwiseClone();
    }
    [Serializable] internal sealed class StudioStoreData
    {
        public List<StudioStoreItem> items=new List<StudioStoreItem>();
    }
    internal sealed class StudioStorePanel : VisualElement
    {
        private static readonly string[] Categories={"Frames","Backgrounds","Gifts","Effects","Other"};
        private static readonly string[] Currencies={"Coins","Diamonds"};
        private static readonly string[] States={"Draft","Active","Archived"};
        private const string NoKey="(Choose artwork)";
        private static readonly string SavePath=Path.GetFullPath("Library/KartaStudio/StorePreview.json");
        private readonly Func<UiArtworkCatalog> getArtwork;
        private StudioStoreData data;
        private bool readOnly, narrow, editing;
        private string selectedId, query="", category="All", state="All";
        private StudioStoreItem draft;
        private readonly List<StudioStoreItem> filtered=new List<StudioStoreItem>();
        private readonly List<int> rows=new List<int>();
        private int columns=2;
        private ListView grid;
        private VisualElement browser;
        private ScrollView inspector;
        private Label count,empty,message,previewTitle;
        private Image preview;
        private DropdownField artworkChoice;
        private ObjectField customAsset;
        private IntegerField days;
        private Button add,back;
        public StudioStorePanel(Func<UiArtworkCatalog> getArtwork)
        {
            this.getArtwork=getArtwork;name="studio-store";AddToClassList("studio-page");AddToClassList("store-page");
            Load();
            var header=new VisualElement();header.AddToClassList("dashboard-heading");Add(header);
            var heading=new VisualElement();heading.style.flexGrow=1;header.Add(heading);
            heading.Add(new Label("Store"){name="dashboard-title"});
            var hint=new Label("Local catalog preview · not connected to players");hint.AddToClassList("dashboard-hint");heading.Add(hint);
            add=ActionButton("+ Add item",NewItem,"store-add",true);add.SetEnabled(!readOnly);header.Add(add);
            var toolbar=new VisualElement();toolbar.AddToClassList("store-toolbar");Add(toolbar);
            var search=new ToolbarSearchField{name="store-search"};toolbar.Add(search);
            search.RegisterValueChangedCallback(e=>{query=e.newValue;RefreshGrid();});
            var categories=new DropdownField(new List<string>(new[]{"All"}.Concat(Categories)),0){name="store-category-filter"};toolbar.Add(categories);
            categories.tooltip="Filter category";categories.RegisterValueChangedCallback(e=>{category=e.newValue;RefreshGrid();});
            var states=new DropdownField(new List<string>(new[]{"All"}.Concat(States)),0){name="store-state-filter"};toolbar.Add(states);
            states.tooltip="Filter status";states.RegisterValueChangedCallback(e=>{state=e.newValue;RefreshGrid();});
            count=new Label();count.AddToClassList("store-count");toolbar.Add(count);
            var body=new VisualElement();body.AddToClassList("store-body");Add(body);
            browser=new VisualElement();browser.AddToClassList("store-browser");body.Add(browser);
            grid=new ListView(rows,154,MakeRow,BindRow){name="store-grid",selectionType=SelectionType.None,reorderable=false};
            grid.virtualizationMethod=CollectionVirtualizationMethod.FixedHeight;grid.AddToClassList("store-grid");browser.Add(grid);
            grid.RegisterCallback<GeometryChangedEvent>(e=>
            {
                if(e.newRect.width<=0||grid.style.display.value==DisplayStyle.None)return;
                int next=Mathf.Clamp(Mathf.FloorToInt(e.newRect.width/160f),1,8);
                if(next==columns)return;columns=next;RefreshRows();
            });
            empty=new Label("No items match these filters.");empty.AddToClassList("store-empty");browser.Add(empty);
            inspector=new ScrollView(ScrollViewMode.Vertical){name="store-inspector"};inspector.AddToClassList("store-inspector");body.Add(inspector);
            message=new Label(readOnly?"Local catalog could not be read. Back up Library/KartaStudio/StorePreview.json before repairing it. Edits disabled.":"Demo catalog saved locally in Library; no runtime purchases.");
            message.AddToClassList("store-message");Add(message);
            RefreshGrid();ShowInspector();ApplyLayout();
        }
        private void Load()
        {
            try
            {
                if(File.Exists(SavePath))
                {
                    var loaded=JsonUtility.FromJson<StudioStoreData>(File.ReadAllText(SavePath));
                    if(loaded==null||loaded.items==null||loaded.items.Any(i=>i==null||string.IsNullOrEmpty(i.id))||
                        loaded.items.Select(i=>i.id).Distinct().Count()!=loaded.items.Count)
                        throw new InvalidDataException("Invalid catalog IDs.");
                    data=loaded;return;
                }
                data=new StudioStoreData();
                data.items.Add(Seed("demo-frame-01","Royal Frame","إطار ملكي","Cadre royal","Frames","JalsaProfileArt/tier2-ring",2500,7));
                data.items.Add(Seed("demo-room-01","Garden Room","غرفة الحديقة","Salon jardin","Backgrounds","JalsaRoomV1/garden",5000,30));
                data.items.Add(Seed("demo-frame-02","Golden Frame","إطار ذهبي","Cadre doré","Frames","JalsaProfileArt/tier4-ring",8000,0));
            }
            catch(Exception ex){readOnly=true;data=new StudioStoreData();Debug.LogWarning("Karta Studio store preview: "+ex.Message);}
        }
        private static StudioStoreItem Seed(string id,string name,string ar,string fr,string category,string key,int price,int days)
            =>new StudioStoreItem{id=id,name=name,arabic=ar,french=fr,category=category,artworkKey=key,price=price,days=days,permanent=days==0,status="Draft"};
        private bool Persist(StudioStoreData next)
        {
            if(readOnly)return false;
            string temp=SavePath+".tmp";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SavePath));
                File.WriteAllText(temp,JsonUtility.ToJson(next,true));
                if(File.Exists(SavePath))File.Replace(temp,SavePath,null);
                else File.Move(temp,SavePath);
                data=next;return true;
            }
            catch(Exception ex){message.text="Save failed. Existing data retained: "+ex.Message;return false;}
            finally{try{if(File.Exists(temp))File.Delete(temp);}catch(IOException){}catch(UnauthorizedAccessException){}}
        }
        private static Button ActionButton(string label,Action action,string name,bool primary=false)
        {
            var b=new Button(action){text=label,name=name};b.AddToClassList("dashboard-button");if(primary)b.AddToClassList("primary");return b;
        }
        private Object Resolve(StudioStoreItem item)
        {
            if(item==null)return null;
            if(!string.IsNullOrEmpty(item.artworkKey))
                return getArtwork()?.Entries.Find(e=>e.Key==item.artworkKey)?.Current;
            if(string.IsNullOrEmpty(item.assetGuid))return null;
            return AssetDatabase.LoadMainAssetAtPath(AssetDatabase.GUIDToAssetPath(item.assetGuid));
        }
        private static void SetImage(Image img,Object value)
        {
            img.image=null;img.vectorImage=null;
            if(value is Texture2D texture)img.image=texture;
            else if(value is VectorImage vector)img.vectorImage=vector;
        }
        private static Image Thumbnail(string cls)
        {
            var img=new Image{scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};img.AddToClassList(cls);return img;
        }
        private static string Summary(StudioStoreItem i)=>i.price.ToString("N0")+" "+i.currency+" · "+(i.permanent?"Permanent":i.days+" days");
        private void RefreshGrid()
        {
            filtered.Clear();
            filtered.AddRange(data.items.Where(i=>(category=="All"||i.category==category)&&(state=="All"||i.status==state)&&
                (string.IsNullOrWhiteSpace(query)||((i.name??"")+" "+(i.arabic??"")+" "+(i.french??"")+" "+i.id).IndexOf(query.Trim(),StringComparison.OrdinalIgnoreCase)>=0)));
            count.text=filtered.Count+" / "+data.items.Count+" items";
            empty.style.display=filtered.Count==0?DisplayStyle.Flex:DisplayStyle.None;
            grid.style.display=filtered.Count==0?DisplayStyle.None:DisplayStyle.Flex;
            RefreshRows();
        }
        private void RefreshRows()
        {
            rows.Clear();for(int i=0;i<(filtered.Count+columns-1)/columns;i++)rows.Add(i);grid.Rebuild();
        }
        private VisualElement MakeRow(){var row=new VisualElement();row.AddToClassList("store-grid-row");return row;}
        private void BindRow(VisualElement row,int index)
        {
            row.Clear();
            for(int col=0;col<columns;col++)
            {
                int at=index*columns+col;
                var slot=new VisualElement();slot.AddToClassList("store-grid-slot");slot.style.width=Length.Percent(100f/columns);row.Add(slot);
                if(at>=filtered.Count)continue;
                var item=filtered[at];var tile=new Button(()=>Select(item)){name="store-item-"+item.id,tooltip=item.id};
                tile.AddToClassList("store-card");tile.EnableInClassList("selected",selectedId==item.id);
                var image=Thumbnail("store-thumb");SetImage(image,Resolve(item));tile.Add(image);
                var title=new Label(item.name){pickingMode=PickingMode.Ignore};title.AddToClassList("store-card-name");tile.Add(title);
                var meta=new Label(Summary(item)+" · "+item.status){pickingMode=PickingMode.Ignore};meta.AddToClassList("store-card-meta");tile.Add(meta);slot.Add(tile);
            }
        }
        private bool CanDiscard()
        {
            if(!editing||draft==null)return true;
            var saved=data.items.Find(i=>i.id==draft.id);
            if(saved!=null&&JsonUtility.ToJson(saved)==JsonUtility.ToJson(draft))return true;
            return EditorUtility.DisplayDialog("Discard changes?","Unsaved store item edits will be lost.","Discard","Keep editing");
        }
        private void NewItem()
        {
            if(readOnly||!CanDiscard())return;
            draft=new StudioStoreItem{id=Guid.NewGuid().ToString("N")};selectedId=draft.id;editing=true;ShowInspector();ApplyLayout();grid.RefreshItems();
        }
        private void Select(StudioStoreItem item)
        {
            if(!CanDiscard())return;
            selectedId=item.id;draft=item.Copy();editing=true;ShowInspector();ApplyLayout();grid.RefreshItems();
        }
        private void CloseDetails()
        {
            if(!CanDiscard())return;
            editing=false;draft=null;selectedId=null;ShowInspector();ApplyLayout();grid.RefreshItems();
        }
        public void SetNarrow(bool value){if(narrow==value)return;narrow=value;ApplyLayout();}
        private void ApplyLayout()
        {
            EnableInClassList("store-narrow",narrow);EnableInClassList("store-editing",editing);
            browser.style.display=narrow&&editing?DisplayStyle.None:DisplayStyle.Flex;
            inspector.style.display=!narrow||editing?DisplayStyle.Flex:DisplayStyle.None;
            if(back!=null)back.style.display=narrow?DisplayStyle.Flex:DisplayStyle.None;
        }
        public void RefreshArtwork()
        {
            grid?.RefreshItems();
            if(draft==null||artworkChoice==null)return;
            artworkChoice.choices=Keys(draft.artworkKey);
            artworkChoice.SetValueWithoutNotify(string.IsNullOrEmpty(draft.artworkKey)?NoKey:draft.artworkKey);
            UpdatePreview();
        }
        private List<string> Keys(string current)
        {
            var keys=new List<string>{NoKey};
            var catalog=getArtwork();
            if(catalog!=null)keys.AddRange(catalog.Entries.Where(e=>!string.IsNullOrEmpty(e.Key)&&!e.Key.StartsWith("JalsaV4/")&&!e.Key.StartsWith("JalsaPainted/")).Select(e=>e.Key).Distinct().OrderBy(k=>k,StringComparer.Ordinal));
            if(!string.IsNullOrEmpty(current)&&!keys.Contains(current))keys.Add(current);
            return keys;
        }
        private void ShowInspector()
        {
            inspector.Clear();artworkChoice=null;customAsset=null;preview=null;previewTitle=null;back=null;
            if(!editing||draft==null)
            {
                var prompt=new Label("Select an item or add a new one.");prompt.AddToClassList("store-empty");inspector.Add(prompt);return;
            }
            back=ActionButton("Back to store",CloseDetails,"store-back");inspector.Add(back);
            var title=new Label(data.items.Any(i=>i.id==draft.id)?"Edit item":"New item");title.AddToClassList("inspector-title");inspector.Add(title);
            preview=Thumbnail("store-preview");inspector.Add(preview);
            previewTitle=new Label();previewTitle.AddToClassList("store-message");inspector.Add(previewTitle);
            var form=new VisualElement();inspector.Add(form);form.SetEnabled(!readOnly);
            Text(form,"Name",draft.name,v=>{draft.name=v;UpdatePreview();},"store-name");
            Text(form,"Arabic",draft.arabic,v=>draft.arabic=v,"store-arabic");
            Text(form,"French",draft.french,v=>draft.french=v,"store-french");
            Choice(form,"Category",Categories,draft.category,v=>draft.category=v,"store-item-category");
            artworkChoice=new DropdownField("Artwork",Keys(draft.artworkKey),string.IsNullOrEmpty(draft.artworkKey)?NoKey:draft.artworkKey){name="store-artwork-key"};
            artworkChoice.RegisterValueChangedCallback(e=>
            {
                draft.artworkKey=e.newValue==NoKey?null:e.newValue;draft.assetGuid=null;
                customAsset.SetValueWithoutNotify(null);UpdatePreview();
            });form.Add(artworkChoice);
            customAsset=new ObjectField("Custom image"){objectType=typeof(Texture2D),allowSceneObjects=false,name="store-custom-image"};
            if(string.IsNullOrEmpty(draft.artworkKey))customAsset.SetValueWithoutNotify(Resolve(draft));
            customAsset.RegisterValueChangedCallback(e=>
            {
                if(e.newValue!=null&&!AssetDatabase.Contains(e.newValue)){customAsset.SetValueWithoutNotify(Resolve(draft));return;}
                draft.assetGuid=e.newValue==null?null:AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(e.newValue));
                draft.artworkKey=null;artworkChoice.SetValueWithoutNotify(NoKey);UpdatePreview();
            });form.Add(customAsset);
            form.Add(ActionButton("Import image...",()=>
            {
                string path=EditorUtility.OpenFilePanelWithFilters("Import store image",Application.dataPath,new[]{"Images","png,jpg,jpeg"});
                if(string.IsNullOrEmpty(path))return;
                try
                {
                    var asset=UiArtworkEditor.ImportReplacement(path,false);
                    if(asset is Texture2D)customAsset.value=asset;
                    else message.text="Image could not be imported.";
                }
                catch(Exception ex){message.text="Import failed: "+ex.Message;}
            },"store-import"));
            Choice(form,"Currency",Currencies,draft.currency,v=>{draft.currency=v;UpdatePreview();},"store-currency");
            var price=new IntegerField("Price"){value=draft.price,name="store-price"};price.RegisterValueChangedCallback(e=>{draft.price=e.newValue;UpdatePreview();});form.Add(price);
            var permanent=new Toggle("Permanent"){value=draft.permanent,name="store-permanent"};
            days=new IntegerField("Duration (days)"){value=draft.days,name="store-duration"};days.SetEnabled(!draft.permanent);
            permanent.RegisterValueChangedCallback(e=>{draft.permanent=e.newValue;days.SetEnabled(!e.newValue);UpdatePreview();});form.Add(permanent);
            days.RegisterValueChangedCallback(e=>{draft.days=e.newValue;UpdatePreview();});form.Add(days);
            var status=new Label("State: "+draft.status);status.AddToClassList("store-message");form.Add(status);
            var actions=new VisualElement();actions.AddToClassList("store-actions");form.Add(actions);
            actions.Add(ActionButton("Save draft",()=>Save("Draft"),"store-save",true));
            actions.Add(ActionButton("Activate (demo)",()=>Save("Active"),"store-activate"));
            if(data.items.Any(i=>i.id==draft.id)&&draft.status!="Archived")
                actions.Add(ActionButton("Archive",()=>{if(EditorUtility.DisplayDialog("Archive item?","This affects only the local catalog, not shared artwork or players.","Archive","Cancel"))Save("Archived");},"store-archive"));
            form.Add(ActionButton("Cancel editing",CloseDetails,"store-cancel"));
            UpdatePreview();ApplyLayout();
        }
        private static void Text(VisualElement parent,string label,string value,Action<string> changed,string name)
        {
            var field=new TextField(label){value=value??"",name=name};field.RegisterValueChangedCallback(e=>changed(e.newValue));parent.Add(field);
        }
        private static void Choice(VisualElement parent,string label,string[] values,string selected,Action<string> changed,string name)
        {
            var choices=new List<string>(values);var field=new DropdownField(label,choices,Math.Max(0,choices.IndexOf(selected))){name=name};
            field.RegisterValueChangedCallback(e=>changed(e.newValue));parent.Add(field);
        }
        private void UpdatePreview()
        {
            if(draft==null||preview==null)return;SetImage(preview,Resolve(draft));
            previewTitle.text=(string.IsNullOrWhiteSpace(draft.name)?"Untitled item":draft.name)+"\n"+Summary(draft);
        }
        internal static string Validate(StudioStoreItem item,bool hasArt)
        {
            if(item==null||string.IsNullOrWhiteSpace(item.id)||string.IsNullOrWhiteSpace(item.name))return "Enter an item name.";
            if(!Categories.Contains(item.category)||!Currencies.Contains(item.currency)||!States.Contains(item.status))return "Choose a valid category, currency and state.";
            if(item.price<0)return "Price must be zero or greater.";
            if(!item.permanent&&item.days<=0)return "Enter a positive duration, or select Permanent.";
            if(!hasArt)return "Choose a valid artwork or custom image.";
            return null;
        }
        private void Save(string target)
        {
            if(readOnly||draft==null)return;
            var copy=draft.Copy();copy.name=(copy.name??"").Trim();copy.status=target;
            var art=Resolve(copy);string error=Validate(copy,art is Texture2D||art is VectorImage);
            if(error!=null){message.text=error;return;}
            var next=new StudioStoreData{items=data.items.Select(i=>i.Copy()).ToList()};
            int index=next.items.FindIndex(i=>i.id==copy.id);
            if(index<0)next.items.Add(copy);else next.items[index]=copy;
            if(!Persist(next))return;
            draft=copy.Copy();selectedId=copy.id;
            message.text="Saved locally · "+copy.name+" · "+copy.status;
            RefreshGrid();ShowInspector();
        }
        internal static bool ValidateModelProbe()
        {
            var i=new StudioStoreItem{id="probe",name="Test",price=1,days=7};
            if(Validate(i,true)!=null)return false;
            i.price=-1;if(Validate(i,true)==null)return false;
            i.price=0;i.days=0;if(Validate(i,true)==null)return false;
            i.permanent=true;if(Validate(i,true)!=null||Validate(i,false)==null)return false;
            i.name=" ";return Validate(i,true)!=null;
        }
    }
}
