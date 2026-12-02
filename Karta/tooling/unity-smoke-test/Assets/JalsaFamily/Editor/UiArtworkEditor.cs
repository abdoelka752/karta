using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Jalsa.Family.UI;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Jalsa.Family.Editor
{
    public sealed class UiArtworkEditor : EditorWindow
    {
        private const string Root = "Assets/JalsaFamily";
        private const string ResourcesRoot = Root + "/Resources";
        private const string CatalogPath = ResourcesRoot + "/JalsaArtworkCatalog.asset";
        private const string OverridePath = ResourcesRoot + "/JalsaArtworkOverrides.uss";
        private UiArtworkCatalog catalog;
        [SerializeField] private string search = "", category = "All", selectedKey;
        [SerializeField] private bool showLegacy, onlyReplaced;
        [SerializeField] private UiRoute previewRoute = UiRoute.Home;
        [SerializeField] private UiLanguage previewLanguage = UiLanguage.Darija;
        private readonly List<UiArtworkEntry> filtered = new List<UiArtworkEntry>();
        private readonly List<int> rows = new List<int>();
        private readonly Dictionary<string,Button> tabs = new Dictionary<string,Button>();
        private static readonly string[] Categories = {"All","Home","Rooms","Profiles","Icons","Buttons","Cards","Other"};
        private ListView grid;
        private enum StudioPage { Artwork, Store, Users, Rooms, Overview, Games, Economy, Moderation, Localization, Settings }
        private enum StudioLayout { Top, Rail, Expanded }
        [SerializeField] private StudioPage studioPage;
        [SerializeField] private bool compactMenu;
        private StudioLayout studioLayout;
        private bool detailOpen;
        private VisualElement studioNav, artworkPage, artworkChrome;
        private ScrollView studioNavScroll;
        private DropdownField studioPagePicker;
        private StudioExtraPages extras;
        private Button menuToggle, backToArtwork;
        private StudioUsersPanel usersPanel;
        private StudioRoomsPanel roomsPanel;
        private StudioStorePanel storePanel;
        private readonly Dictionary<StudioPage,Button> navigation = new Dictionary<StudioPage,Button>();
        private VisualElement browser, inspector, emptyState;
        private Label counter, noticeLabel;
        private ToolbarSearchField searchField;
        private Toggle legacyToggle, changedToggle;
        private int columns = 3;
        private IVisualElementScheduledItem projectRefresh;
        private bool dashboardReviewRunning;
        private string notice = "Select an asset. Replacements update all consumers of its stable key.";
        private readonly Dictionary<string, string> usages = new Dictionary<string, string>();
        private static readonly Regex Rules = new Regex(@"([^{}]+)\{([^{}]*)\}", RegexOptions.Singleline);
        private static readonly Regex Url = new Regex("url\\(\\s*[\"']?([^\"')]+)[\"']?\\s*\\)");

        [MenuItem("Jalsa Family/UI Artwork Editor")]
        public static void Open()
        {
            var window = GetWindow<UiArtworkEditor>("Karta Studio");
            window.minSize = new Vector2(480, 360); window.studioPage=StudioPage.Artwork; window.Show();
            window.SetStudioPage(StudioPage.Artwork);
        }
        [MenuItem("Jalsa Family/Management Dashboard")]
        public static void OpenStudio()
        {
            var window=GetWindow<UiArtworkEditor>("Karta Studio");
            window.minSize=new Vector2(480,360);window.Show();
        }
        private void OnEnable()
        {
            Undo.undoRedoPerformed += OnUndoRedo;
            EditorApplication.projectChanged += OnProjectChanged;
            catalog = AssetDatabase.LoadAssetAtPath<UiArtworkCatalog>(CatalogPath);
        }
        private void OnDisable()
        {
            Undo.undoRedoPerformed -= OnUndoRedo;
            EditorApplication.projectChanged -= OnProjectChanged;
            projectRefresh?.Pause();
            rootVisualElement.UnregisterCallback<GeometryChangedEvent>(OnStudioGeometry);
        }
        private void OnProjectChanged()
        {
            usages.Clear(); projectRefresh?.Pause();
            projectRefresh=rootVisualElement.schedule.Execute(()=>
            {
                catalog=AssetDatabase.LoadAssetAtPath<UiArtworkCatalog>(CatalogPath);
                RefreshDashboard();
            }).StartingIn(100);
        }
        private void OnUndoRedo()
        {
            if(catalog != null) { Apply(true); SetNotice("Undo / Redo applied everywhere."); }
        }
        public static UiArtworkCatalog EnsureCatalog()
        {
            var value = AssetDatabase.LoadAssetAtPath<UiArtworkCatalog>(CatalogPath);
            if(value == null)
            {
                value = CreateInstance<UiArtworkCatalog>(); AssetDatabase.CreateAsset(value, CatalogPath);
            }
            var known = new HashSet<string>(value.Entries.Select(e=>e.Key), StringComparer.Ordinal);
            bool changed = false;
            foreach(string guid in AssetDatabase.FindAssets("", new[]{ResourcesRoot}))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string ext = Path.GetExtension(path).ToLowerInvariant();
                if(ext != ".png" && ext != ".jpg" && ext != ".jpeg" && ext != ".svg") continue;
                string key = path.Substring(ResourcesRoot.Length+1); key = key.Substring(0,key.Length-ext.Length);
                var original = AssetDatabase.LoadMainAssetAtPath(path);
                if(!(original is Texture2D) && !(original is VectorImage)) continue;
                if(known.Add(key)) { value.Entries.Add(new UiArtworkEntry{Key=key, AssetPath=path, IsVector=original is VectorImage}); changed=true; }
                else
                {
                    var entry = value.Entries.Find(e=>e.Key==key);
                    if(entry.AssetPath!=path||entry.IsVector!=(original is VectorImage)) { entry.AssetPath=path;entry.IsVector=original is VectorImage;changed=true; }
                }
            }
            if(changed) { value.Entries.Sort((a,b)=>StringComparer.Ordinal.Compare(a.Key,b.Key)); EditorUtility.SetDirty(value); }
            AssetDatabase.SaveAssetIfDirty(value); UiArtwork.Invalidate(); return value;
        }
        public void CreateGUI()
        {
            minSize=new Vector2(480,360);
            var root=rootVisualElement;
            root.UnregisterCallback<GeometryChangedEvent>(OnStudioGeometry);
            projectRefresh?.Pause();
            root.Clear();root.AddToClassList("artwork-dashboard");
            root.EnableInClassList("light",!EditorGUIUtility.isProSkin);
            var sheet=AssetDatabase.LoadAssetAtPath<StyleSheet>(Root+"/Editor/UiArtworkEditor.uss");
            if(sheet!=null&&!root.styleSheets.Contains(sheet))root.styleSheets.Add(sheet);
            catalog=AssetDatabase.LoadAssetAtPath<UiArtworkCatalog>(CatalogPath);
            BuildStudioShell(root);
            artworkChrome=new VisualElement();artworkChrome.AddToClassList("artwork-chrome");artworkPage.Add(artworkChrome);
            var heading=new VisualElement();heading.AddToClassList("dashboard-heading");artworkChrome.Add(heading);
            var title=new VisualElement();title.style.flexGrow=1;
            title.Add(new Label("UI Artwork"){name="dashboard-title"});
            var hint=new Label("Choose an image. Replace it everywhere.");hint.AddToClassList("dashboard-hint");title.Add(hint);heading.Add(title);
            heading.Add(ToolButton("Refresh assets",()=>{catalog=EnsureCatalog();usages.Clear();RefreshDashboard();SetNotice("Assets refreshed. Your replacements are retained.");},"refresh-artwork"));
            heading.Add(ToolButton("Save / Apply",()=>Apply(true),"apply-artwork"));
            var filters=new VisualElement();filters.AddToClassList("dashboard-filters");artworkChrome.Add(filters);
            searchField=new ToolbarSearchField{name="artwork-search",value=search};searchField.style.flexGrow=1;
            searchField.RegisterValueChangedCallback(e=>{search=e.newValue;RefreshGrid();});filters.Add(searchField);
            changedToggle=new Toggle("Changed only"){name="changed-filter",value=onlyReplaced};
            changedToggle.RegisterValueChangedCallback(e=>{onlyReplaced=e.newValue;RefreshGrid();});filters.Add(changedToggle);
            legacyToggle=new Toggle("Show legacy"){name="legacy-filter",value=showLegacy};
            legacyToggle.RegisterValueChangedCallback(e=>{showLegacy=e.newValue;RefreshGrid();});filters.Add(legacyToggle);
            var categories=new VisualElement();categories.AddToClassList("dashboard-tabs");artworkChrome.Add(categories);tabs.Clear();
            foreach(string group in Categories)
            {
                string key=group;var tab=new Button(()=>{category=key;RefreshGrid();}){name="category-"+key};
                tab.AddToClassList("dashboard-tab");tabs[key]=tab;categories.Add(tab);
            }
            var body=new VisualElement();body.AddToClassList("dashboard-body");artworkPage.Add(body);
            browser=new VisualElement{name="artwork-browser"};browser.AddToClassList("artwork-browser");body.Add(browser);
            grid=new ListView(rows,158,MakeRow,BindRow){name="artwork-grid",selectionType=SelectionType.None,reorderable=false};
            grid.virtualizationMethod=CollectionVirtualizationMethod.FixedHeight;grid.AddToClassList("artwork-grid");browser.Add(grid);
            grid.RegisterCallback<GeometryChangedEvent>(e=>
            {
                if(e.newRect.width<=0||grid.style.display.value==DisplayStyle.None)return;
                int next=Mathf.Clamp(Mathf.FloorToInt(e.newRect.width/142f),1,8);
                if(next==columns)return;columns=next;RefreshRows();
            });
            emptyState=new VisualElement{name="artwork-empty"};emptyState.AddToClassList("artwork-empty");
            emptyState.Add(new Label("No artwork found"));emptyState.Add(new Label("Try another category or clear the search."));
            emptyState.Add(ToolButton("Clear filters",()=>{search="";category="All";onlyReplaced=false;showLegacy=false;searchField.SetValueWithoutNotify("");changedToggle.SetValueWithoutNotify(false);legacyToggle.SetValueWithoutNotify(false);RefreshGrid();},"clear-artwork-filters"));browser.Add(emptyState);
            inspector=new ScrollView(ScrollViewMode.Vertical){name="artwork-inspector"};inspector.AddToClassList("artwork-inspector");body.Add(inspector);
            var footer=new VisualElement();footer.AddToClassList("dashboard-footer");artworkPage.Add(footer);
            counter=new Label();counter.AddToClassList("dashboard-hint");footer.Add(counter);
            footer.Add(new Label("Unity Undo / Redo: Ctrl+Z / Ctrl+Y"));
            noticeLabel=new Label(notice){name="artwork-notice"};noticeLabel.AddToClassList("dashboard-notice");artworkPage.Add(noticeLabel);
            var preview=new Foldout{text="Preview in the game",value=false};preview.AddToClassList("dashboard-scene-preview");artworkPage.Add(preview);
            var previewRow=new VisualElement();previewRow.AddToClassList("dashboard-preview-row");preview.Add(previewRow);
            var routeField=new EnumField(previewRoute);routeField.RegisterValueChangedCallback(e=>previewRoute=(UiRoute)e.newValue);previewRow.Add(routeField);
            var languageField=new EnumField(previewLanguage);languageField.RegisterValueChangedCallback(e=>previewLanguage=(UiLanguage)e.newValue);previewRow.Add(languageField);
            previewRow.Add(ToolButton("Preview screen",()=>
            {
                foreach(var app in Object.FindObjectsByType<JalsaApp>(FindObjectsInactive.Exclude,FindObjectsSortMode.None))
                {app.SetLanguage(previewLanguage);app.Show(previewRoute);}
            },"preview-artwork-screen"));
            RefreshDashboard();
            root.RegisterCallback<GeometryChangedEvent>(OnStudioGeometry);
            UpdateStudioLayout(position.width);
            SetStudioPage(studioPage);
        }

        private void BuildStudioShell(VisualElement root)
        {
            var header=new VisualElement();header.AddToClassList("studio-header");root.Add(header);
            var brand=new Label("Karta Studio");brand.AddToClassList("studio-brand");header.Add(brand);
            var tag=new Label("Editor preview");tag.AddToClassList("studio-tag");header.Add(tag);
            menuToggle=ToolButton("",()=>{compactMenu=!compactMenu;UpdateStudioLayout(root.layout.width);},"studio-menu-toggle");
            menuToggle.AddToClassList("studio-menu-icon");
            var workspace=new VisualElement();workspace.AddToClassList("studio-workspace");root.Add(workspace);
            studioNav=new VisualElement{name="studio-navigation"};studioNav.AddToClassList("studio-navigation");workspace.Add(studioNav);
            studioNav.Add(menuToggle);
            var order=new[]{StudioPage.Overview,StudioPage.Artwork,StudioPage.Games,StudioPage.Users,StudioPage.Rooms,StudioPage.Store,StudioPage.Economy,StudioPage.Moderation,StudioPage.Localization,StudioPage.Settings};
            studioPagePicker=new DropdownField(order.Select(p=>p.ToString()).ToList(),0){name="studio-page-picker"};
            studioPagePicker.RegisterValueChangedCallback(e=>{if(Enum.TryParse<StudioPage>(e.newValue,out var page))SetStudioPage(page);});
            studioNav.Add(studioPagePicker);
            studioNavScroll=new ScrollView(ScrollViewMode.Vertical);studioNavScroll.AddToClassList("studio-nav-scroll");studioNav.Add(studioNavScroll);
            navigation.Clear();
            AddStudioGroup("WORKSPACE");
            AddStudioNav(StudioPage.Overview,"layout-grid");
            AddStudioNav(StudioPage.Artwork,"image");
            AddStudioNav(StudioPage.Games,"gamepad-2");
            AddStudioGroup("MANAGEMENT");
            AddStudioNav(StudioPage.Users,"users");
            AddStudioNav(StudioPage.Rooms,"mic");
            AddStudioNav(StudioPage.Store,"shopping-bag");
            AddStudioNav(StudioPage.Economy,"wallet");
            AddStudioNav(StudioPage.Moderation,"shield");
            AddStudioGroup("SYSTEM");
            AddStudioNav(StudioPage.Localization,"languages");
            AddStudioNav(StudioPage.Settings,"settings");
            var content=new VisualElement();content.AddToClassList("studio-content");workspace.Add(content);
            artworkPage=new VisualElement{name="studio-artwork"};artworkPage.AddToClassList("studio-page");content.Add(artworkPage);
            storePanel=new StudioStorePanel(()=>catalog);content.Add(storePanel);
            usersPanel=new StudioUsersPanel();content.Add(usersPanel);
            roomsPanel=new StudioRoomsPanel();content.Add(roomsPanel);
            extras=new StudioExtraPages(content, key=>catalog?.Entries.Find(e=>e.Key==key)?.Current as Texture2D,
                ()=>catalog?.Entries.Count??0,()=>storePanel.ItemCount,()=>usersPanel.DemoCount,
                ()=>usersPanel.ActiveCount,()=>usersPanel.TotalCoins,()=>usersPanel.TotalDiamonds,
                ()=>roomsPanel.DemoCount,()=>roomsPanel.LiveCount,
                page=>{if(Enum.TryParse<StudioPage>(page,out var target))SetStudioPage(target);},
                OpenStudioArtwork,PreviewStudioRoute,()=>compactMenu,value=>{compactMenu=value;UpdateStudioLayout(root.layout.width);});

        }
        private void AddStudioGroup(string title)
        {
            var label=new Label(title);label.AddToClassList("studio-nav-group");studioNavScroll.Add(label);
        }
        private void AddStudioNav(StudioPage page,string glyph)
        {
            var button=new Button(()=>SetStudioPage(page)){name="studio-nav-"+page,tooltip=page.ToString()};
            button.AddToClassList("studio-nav-button");
            var asset=AssetDatabase.LoadMainAssetAtPath(ResourcesRoot+"/JalsaLucide/"+glyph+".svg");
            if(asset==null)asset=AssetDatabase.LoadMainAssetAtPath(Root+"/Editor/StudioNav-"+glyph+".svg");
            if(asset is VectorImage||asset is Texture2D)
                button.Add(ArtworkImage(asset,"studio-nav-icon"));
            else button.AddToClassList("studio-nav-no-icon");
            var label=new Label(page.ToString()){pickingMode=PickingMode.Ignore};label.AddToClassList("studio-nav-label");button.Add(label);
            navigation.Add(page,button);studioNavScroll.Add(button);
        }
        private void OnStudioGeometry(GeometryChangedEvent evt)
        {
            if(evt.newRect.width>0&&Math.Abs(evt.newRect.width-evt.oldRect.width)>.5f)
                UpdateStudioLayout(evt.newRect.width);
        }
        private static StudioLayout LayoutFor(float width,bool compact)
        {
            if(width<900)return StudioLayout.Top;
            return width<1200||compact?StudioLayout.Rail:StudioLayout.Expanded;
        }
        private void UpdateStudioLayout(float width)
        {
            if(studioNav==null||float.IsNaN(width)||width<=0)return;
            var next=LayoutFor(width,compactMenu);
            studioLayout=next;
            var root=rootVisualElement;
            root.EnableInClassList("studio-top",next==StudioLayout.Top);
            root.EnableInClassList("studio-rail",next==StudioLayout.Rail);
            root.EnableInClassList("studio-expanded",next==StudioLayout.Expanded);
            root.EnableInClassList("studio-small",width<600);
            menuToggle.style.display=width>=1200?DisplayStyle.Flex:DisplayStyle.None;
            studioPagePicker.style.display=next==StudioLayout.Top?DisplayStyle.Flex:DisplayStyle.None;
            studioNavScroll.style.display=next==StudioLayout.Top?DisplayStyle.None:DisplayStyle.Flex;
            menuToggle.tooltip=compactMenu?"Expand menu":"Compact menu";
            menuToggle.Clear();menuToggle.text="";
            var glyph=AssetDatabase.LoadMainAssetAtPath(ResourcesRoot+"/JalsaLucide/"+(compactMenu?"chevron-right":"chevron-left")+".svg");
            if(glyph is VectorImage||glyph is Texture2D)menuToggle.Add(ArtworkImage(glyph,"studio-menu-glyph"));
            else menuToggle.text=compactMenu?">":"<";
            storePanel?.SetNarrow(width<900);
            usersPanel?.SetNarrow(width<900);
            roomsPanel?.SetNarrow(width<900);
            ApplyArtworkLayout();
        }
        private void SetStudioPage(StudioPage page)
        {
            studioPage=page;
            if(artworkPage==null||usersPanel==null)return;
            bool isArt=page==StudioPage.Artwork;
            artworkPage.style.display=isArt?DisplayStyle.Flex:DisplayStyle.None;
            usersPanel.style.display=page==StudioPage.Users?DisplayStyle.Flex:DisplayStyle.None;
            if(roomsPanel!=null)
            {
                roomsPanel.style.display=page==StudioPage.Rooms?DisplayStyle.Flex:DisplayStyle.None;
                if(page==StudioPage.Rooms)roomsPanel.RefreshArtwork();
            }
            if(storePanel!=null)
            {
                storePanel.style.display=page==StudioPage.Store?DisplayStyle.Flex:DisplayStyle.None;
                if(page==StudioPage.Store)storePanel.RefreshArtwork();
            }
            foreach(var pair in navigation)pair.Value.EnableInClassList("selected",pair.Key==page);
            studioPagePicker?.SetValueWithoutNotify(page.ToString());
            extras?.Show(page.ToString());
            ApplyArtworkLayout();
        }
        private void OpenStudioArtwork(string key)
        {
            if(catalog==null||!catalog.Entries.Any(e=>e.Key==key))return;
            SetStudioPage(StudioPage.Artwork);
            search=key;category="All";onlyReplaced=false;showLegacy=IsLegacy(key);
            searchField.SetValueWithoutNotify(search);changedToggle.SetValueWithoutNotify(false);legacyToggle.SetValueWithoutNotify(showLegacy);
            RefreshGrid();Select(key);
        }
        private string PreviewStudioRoute(UiRoute route,UiLanguage language)
        {
            var apps=Object.FindObjectsByType<JalsaApp>(FindObjectsInactive.Exclude,FindObjectsSortMode.None);
            if(apps.Length==0)return "Open the JalsaFamilyUI scene first; no active JalsaApp was found.";
            foreach(var app in apps){app.SetLanguage(language);app.Show(route);}
            return "Preview requested: "+route+" / "+language+". Inspect the actual Unity Game view.";
        }
        private void ApplyArtworkLayout()
        {
            if(browser==null||inspector==null||artworkChrome==null)return;
            bool narrow=studioLayout==StudioLayout.Top;
            bool detail=narrow&&detailOpen;
            rootVisualElement.EnableInClassList("studio-detail",detail);
            browser.style.display=detail?DisplayStyle.None:DisplayStyle.Flex;
            inspector.style.display=!narrow||detail?DisplayStyle.Flex:DisplayStyle.None;
            if(backToArtwork!=null)backToArtwork.style.display=narrow?DisplayStyle.Flex:DisplayStyle.None;
        }
        private void CloseArtworkDetail()
        {
            detailOpen=false;ApplyArtworkLayout();
            searchField?.Focus();
        }
        private static Button ToolButton(string text,Action action,string name)
        {var button=new Button(action){text=text,name=name};button.AddToClassList("dashboard-button");return button;}
        private static bool IsLegacy(string key)=>key.StartsWith("JalsaV4/",StringComparison.Ordinal)||key.StartsWith("JalsaPainted/",StringComparison.Ordinal)||key.StartsWith("JalsaHomeV1/",StringComparison.Ordinal)&&key!="JalsaHomeV1/logo";
        private static string CategoryFor(string key)
        {
            if(key.StartsWith("JalsaHome",StringComparison.Ordinal))return "Home";
            if(key.StartsWith("JalsaProfileArt/",StringComparison.Ordinal)||key.StartsWith("JalsaFullProfileArtV1/",StringComparison.Ordinal))return "Profiles";
            if(key.Contains("/Buttons/")||key.Contains("/Surfaces/"))return "Buttons";
            if(key.Contains("/Icons/")||key.StartsWith("JalsaLucide/",StringComparison.Ordinal))return "Icons";
            if(key.StartsWith("JalsaCards/",StringComparison.Ordinal))return "Cards";
            if(key.StartsWith("JalsaRoom",StringComparison.Ordinal)||key.StartsWith("JalsaMicArt/",StringComparison.Ordinal))return "Rooms";
            return "Other";
        }
        private static string FriendlyName(string key)
        {
            string name=key.Substring(key.LastIndexOf('/')+1).Replace('-',' ').Replace('_',' ');
            name=Regex.Replace(name,@"([a-z])([A-Z])","$1 $2");
            return System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(name);
        }
        private void RefreshDashboard()
        {
            if(grid==null)return;RefreshGrid();ShowDetails();storePanel?.RefreshArtwork();
        }
        private void RefreshGrid()
        {
            if(grid==null)return;
            filtered.Clear();
            if(catalog==null)
            {
                emptyState.style.display=DisplayStyle.Flex;grid.style.display=DisplayStyle.None;
                counter.text="No artwork catalog";SetNotice("Refresh assets to create the shared artwork catalog.");
                RefreshRows();return;
            }
            foreach(var entry in catalog.Entries)
            {
                if(!showLegacy&&IsLegacy(entry.Key))continue;
                if(category!="All"&&CategoryFor(entry.Key)!=category)continue;
                if(onlyReplaced&&entry.Replacement==null)continue;
                if(!string.IsNullOrWhiteSpace(search)&&entry.Key.IndexOf(search.Trim(),StringComparison.OrdinalIgnoreCase)<0&&FriendlyName(entry.Key).IndexOf(search.Trim(),StringComparison.OrdinalIgnoreCase)<0)continue;
                filtered.Add(entry);
            }
            foreach(var tab in tabs)
            {
                int count=catalog.Entries.Count(e=>(showLegacy||!IsLegacy(e.Key))&&(tab.Key=="All"||CategoryFor(e.Key)==tab.Key));
                tab.Value.text=tab.Key+"  "+count;tab.Value.EnableInClassList("selected",category==tab.Key);
            }
            emptyState.style.display=filtered.Count==0?DisplayStyle.Flex:DisplayStyle.None;
            grid.style.display=filtered.Count==0?DisplayStyle.None:DisplayStyle.Flex;
            counter.text=filtered.Count+" artwork  /  "+catalog.Entries.Count+" total";
            RefreshRows();
        }
        private void RefreshRows()
        {
            if(grid==null)return;rows.Clear();for(int i=0;i<(filtered.Count+columns-1)/columns;i++)rows.Add(i);grid.Rebuild();
        }
        private VisualElement MakeRow(){var row=new VisualElement();row.AddToClassList("artwork-grid-row");return row;}
        private void BindRow(VisualElement row,int index)
        {
            row.Clear();
            for(int col=0;col<columns;col++)
            {
                int at=index*columns+col;
                var slot=new VisualElement();slot.AddToClassList("artwork-grid-slot");slot.style.width=Length.Percent(100f/columns);row.Add(slot);
                if(at>=filtered.Count)continue;
                var entry=filtered[at];var tile=new Button(()=>Select(entry.Key)){name="artwork-tile-"+entry.Key,tooltip=entry.Key};
                tile.AddToClassList("artwork-card");tile.EnableInClassList("selected",selectedKey==entry.Key);
                var image=ArtworkImage(entry.Current,"artwork-thumbnail");image.name="artwork-thumb-"+entry.Key;tile.Add(image);
                var label=new Label(FriendlyName(entry.Key));label.AddToClassList("artwork-card-name");label.pickingMode=PickingMode.Ignore;tile.Add(label);
                if(entry.Current==null||entry.Replacement!=null)
                {
                    var state=new Label(entry.Current==null?"Missing image":"Replaced");state.AddToClassList("artwork-card-state");state.pickingMode=PickingMode.Ignore;tile.Add(state);
                }
                slot.Add(tile);
            }
        }
        private static Image ArtworkImage(Object asset,string cls)
        {
            var image=new Image{scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};image.AddToClassList(cls);
            if(asset is Texture2D texture)image.image=texture;
            else if(asset is VectorImage vector)image.vectorImage=vector;
            return image;
        }
        private void Select(string key)
        {
            selectedKey=key;detailOpen=studioLayout==StudioLayout.Top;
            grid?.RefreshItems();ShowDetails();ApplyArtworkLayout();
            if(detailOpen)backToArtwork?.Focus();
        }
        private void ShowDetails()
        {
            if(inspector==null)return;inspector.Clear();
            backToArtwork=ToolButton("Back to artwork",CloseArtworkDetail,"artwork-detail-back");
            backToArtwork.AddToClassList("studio-detail-back");inspector.Add(backToArtwork);
            backToArtwork.style.display=studioLayout==StudioLayout.Top?DisplayStyle.Flex:DisplayStyle.None;
            var entry=catalog?.Entries.Find(e=>e.Key==selectedKey);
            if(entry==null)
            {
                var title=new Label("Choose an image");title.AddToClassList("inspector-title");inspector.Add(title);
                var prompt=new Label("Click a thumbnail to review it or replace its shared artwork.");prompt.AddToClassList("inspector-note");inspector.Add(prompt);return;
            }
            var name=new Label(FriendlyName(entry.Key)){name="selected-artwork-name"};name.AddToClassList("inspector-title");inspector.Add(name);
            var key=new Label(entry.Key);key.AddToClassList("inspector-key");inspector.Add(key);
            var previews=new VisualElement();previews.AddToClassList("inspector-previews");inspector.Add(previews);
            foreach(bool original in new[]{true,false})
            {
                var column=new VisualElement();column.style.width=Length.Percent(50);column.AddToClassList("inspector-preview-column");previews.Add(column);
                column.Add(new Label(original?"Original":"Current"));
                var image=ArtworkImage(original?entry.Original:entry.Current,"inspector-image");image.name=original?"artwork-original":"artwork-current";column.Add(image);
            }
            var replace=ToolButton("Replace image...",()=>ChooseReplacement(entry),"replace-artwork");replace.AddToClassList("primary");inspector.Add(replace);
            var field=new ObjectField("Asset"){name="artwork-replacement",objectType=entry.IsVector?typeof(VectorImage):typeof(Texture2D),allowSceneObjects=false};
            field.tooltip="Drag a matching imported Unity asset here.";field.SetValueWithoutNotify(entry.Replacement);field.RegisterValueChangedCallback(e=>SetReplacement(entry,e.newValue));inspector.Add(field);
            var reset=ToolButton("Reset to original",()=>SetReplacement(entry,null),"reset-artwork");reset.SetEnabled(entry.Replacement!=null);inspector.Add(reset);
            if(entry.Current is Texture2D tex)
            {
                var dimensions=new Label(tex.width+" x "+tex.height+" px");dimensions.AddToClassList("dashboard-hint");inspector.Add(dimensions);
                if(entry.Replacement is Texture2D replacement&&entry.Original is Texture2D original&&Math.Abs((float)replacement.width/replacement.height-(float)original.width/original.height)>.03f)
                    inspector.Add(new HelpBox("Different proportions. Review sliced controls, portrait frames and banners.",HelpBoxMessageType.Warning));
            }
            if(entry.Original==null)inspector.Add(new HelpBox("Original is missing. A valid replacement still works; refresh assets after moving or importing files.",HelpBoxMessageType.Warning));
            var contract=new Label("Changes apply everywhere this key is used. Originals are kept.");contract.AddToClassList("inspector-note");inspector.Add(contract);
            var usage=new Foldout{text="Where it is used",value=false};usage.RegisterValueChangedCallback(e=>
            {
                if(!e.newValue||usage.Q<Label>("artwork-usage")!=null)return;
                var label=new Label(Usage(entry.Key)){name="artwork-usage"};label.AddToClassList("inspector-key");usage.Add(label);
            });inspector.Add(usage);
        }
        private void SetNotice(string text){notice=text;if(noticeLabel!=null)noticeLabel.text=text;}
        private bool SetReplacement(UiArtworkEntry entry,Object chosen)
        {
            if(chosen!=null&&(!AssetDatabase.Contains(chosen)||(entry.IsVector?!(chosen is VectorImage):!(chosen is Texture2D))))
            {SetNotice("Choose an imported image of the matching type.");return false;}
            if(chosen==entry.Original)chosen=null;
            if(entry.Replacement==chosen)return true;
            Undo.RecordObject(catalog,"Replace shared UI artwork");entry.Replacement=chosen;EditorUtility.SetDirty(catalog);Apply(true);return true;
        }
        private void ChooseReplacement(UiArtworkEntry entry)
        {
            string[] filters=entry.IsVector?new[]{"Vector image","svg"}:new[]{"Image files","png,jpg,jpeg"};
            string path=EditorUtility.OpenFilePanelWithFilters("Replace "+FriendlyName(entry.Key),Application.dataPath,filters);
            if(string.IsNullOrEmpty(path))return;
            var replacement=ImportReplacement(path,entry.IsVector);
            if(replacement==null){SetNotice("That file could not be imported as a matching image. The current artwork was retained.");return;}
            SetReplacement(entry,replacement);
        }
        internal static Object ImportReplacement(string source,bool vector)
        {
            if(string.IsNullOrEmpty(source)||!File.Exists(source))return null;
            string ext=Path.GetExtension(source).ToLowerInvariant();
            if(vector?ext!=".svg":ext!=".png"&&ext!=".jpg"&&ext!=".jpeg")return null;
            string absolute=Path.GetFullPath(source).Replace('\\','/');string assets=Path.GetFullPath(Application.dataPath).Replace('\\','/');
            string target;
            if(absolute.StartsWith(assets+"/",StringComparison.OrdinalIgnoreCase))target="Assets"+absolute.Substring(assets.Length);
            else
            {
                string folder=Root+"/ArtworkOverrides";
                if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder(Root,"ArtworkOverrides");
                target=AssetDatabase.GenerateUniqueAssetPath(folder+"/"+Path.GetFileName(source));File.Copy(absolute,target,false);
                AssetDatabase.ImportAsset(target,ImportAssetOptions.ForceSynchronousImport);
            }
            return vector?(Object)AssetDatabase.LoadAssetAtPath<VectorImage>(target):AssetDatabase.LoadAssetAtPath<Texture2D>(target);
        }
        private string Usage(string key)
        {
            if(usages.TryGetValue(key,out var text))return text;
            var found=new List<string>();
            foreach(string path in Directory.GetFiles(Root,"*",SearchOption.AllDirectories))
            {
                if(!path.EndsWith(".cs")&&!path.EndsWith(".uss"))continue;
                if(path.EndsWith("UiArtworkEditor.cs")||path.EndsWith("JalsaArtworkOverrides.uss"))continue;
                string code=File.ReadAllText(path); string shortKey=key.Substring(key.LastIndexOf('/')+1);
                string prefix=key.Substring(0,key.IndexOf('/')+1);
                if(code.Contains(key)||code.Contains(prefix)&&code.Contains(shortKey)||code.Contains('"'+prefix+'"'))found.Add(path.Replace('\\','/'));
            }
            text=found.Count==0?"No literal reference found. Retained original or dynamic key; see catalog category and runtime helper.":string.Join("\n",found.Distinct());
            usages[key]=text;return text;
        }
        private void Apply(bool refresh)
        {
            if(catalog==null)return;
            EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssetIfDirty(catalog);
            WriteOverrides(catalog);UiArtwork.Invalidate();
            if(refresh)RefreshViews();
            SetNotice("Saved. All shared uses updated; open scene drawers are closed during preview refresh.");
            RefreshDashboard();
        }
        public static void RefreshViews()
        {
            foreach(var app in Object.FindObjectsByType<JalsaApp>(FindObjectsInactive.Exclude,FindObjectsSortMode.None))app.RefreshArtworkPreview();
            EditorApplication.QueuePlayerLoopUpdate();SceneView.RepaintAll();
        }
        public static void WriteOverrides(UiArtworkCatalog value)
        {
            var output=new StringBuilder("/* Generated from shared artwork catalog; edit with Jalsa Family/UI Artwork Editor. */\n");
            var replacements=value.Entries.Where(e=>e.Replacement!=null&&!string.IsNullOrEmpty(e.AssetPath)).ToDictionary(e=>e.AssetPath.Replace('\\','/'),e=>AssetDatabase.GetAssetPath(e.Replacement).Replace('\\','/'),StringComparer.Ordinal);
            // Same stylesheet order as the shell; shared theme is loaded last by the app.
            string[] sheets={"UI/Jalsa.uss","UI/V4/JalsaV4.uss","UI/Painted/JalsaPainted.uss","UI/Home/HomeArtwork.uss","UI/Home/HomeLounge.uss","UI/Room/RoomSocial.uss","Resources/JalsaUnifiedTheme.uss"};
            foreach(string sheet in sheets)
            {
                string path=Root+"/"+sheet;if(!File.Exists(path))continue;
                string clean=Regex.Replace(File.ReadAllText(path),@"/\*.*?\*/","",RegexOptions.Singleline);
                foreach(Match rule in Rules.Matches(clean))
                {
                    foreach(Match declaration in Regex.Matches(rule.Groups[2].Value,@"background-image\s*:\s*([^;]+);"))
                    {
                        var url=Url.Match(declaration.Groups[1].Value);if(!url.Success)continue;
                        string original=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path),url.Groups[1].Value)).Replace('\\','/');
                        string relative=original.Substring(Path.GetFullPath(".").Replace('\\','/').Length+1);
                        if(!replacements.TryGetValue(relative,out var replacement))continue;
                        output.Append(rule.Groups[1].Value.Trim()).Append(" { background-image: url(\"project://database/").Append(replacement).Append("\"); }\n");
                    }
                }
            }
            if(!File.Exists(OverridePath)||File.ReadAllText(OverridePath)!=output.ToString())
            {File.WriteAllText(OverridePath,output.ToString(),new UTF8Encoding(false));AssetDatabase.ImportAsset(OverridePath,ImportAssetOptions.ForceSynchronousImport);}
        }
        [Serializable] private sealed class DashboardLayout
        {
            public float width,height,browserWidth;public int columns,visibleCards;
        }
        [Serializable] private sealed class DashboardReport
        {
            public string status="RUNNING",scope="Native Unity artwork dashboard controls and authoring paths; not manual desktop/file-dialog or Android validation";
            public List<string> checks=new List<string>();public List<string> errors=new List<string>();
            public List<DashboardLayout> layouts=new List<DashboardLayout>();
        }
        public static void RunDashboardReview()
        {
            var window=GetWindow<UiArtworkEditor>("UI Artwork Editor");
            if(window.dashboardReviewRunning)return;
            RunNativeReview();window.dashboardReviewRunning=true;
            var report=new DashboardReport();
            string output=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../planning/editor-dashboard-10.6.7/dashboard-native-review.json"));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            System.Collections.IEnumerator routine=window.ReviewDashboard(report);double next=0;EditorApplication.CallbackFunction tick=null;
            void Save(){File.WriteAllText(output,JsonUtility.ToJson(report,true));}
            tick=()=>
            {
                if(EditorApplication.timeSinceStartup<next)return;next=EditorApplication.timeSinceStartup+.12;
                try
                {
                    if(routine.MoveNext()){EditorApplication.QueuePlayerLoopUpdate();Save();return;}
                    report.status=report.errors.Count==0?"PASS":"FAIL";
                }
                catch(Exception ex){report.status="FAIL";report.errors.Add(ex.ToString());(routine as IDisposable)?.Dispose();}
                EditorApplication.update-=tick;window.dashboardReviewRunning=false;Save();
                Debug.Log("JALSA_ARTWORK_DASHBOARD_"+report.status+": "+report.checks.Count+" checks; "+report.errors.Count+" errors.");
            };
            Save();EditorApplication.update+=tick;
        }
        private static void DashboardCheck(DashboardReport report,bool passed,string description)
        {if(passed)report.checks.Add("PASS: "+description);else report.errors.Add(description);}
        private void Press(string name)
        {
            var button=rootVisualElement.Q<Button>(name);
            if(button==null)throw new InvalidOperationException("Missing dashboard action "+name);
            button.Focus();using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        }
        private System.Collections.IEnumerator ReviewDashboard(DashboardReport report)
        {
            Undo.IncrementCurrentGroup();int reviewUndoGroup=Undo.GetCurrentGroup();
            string priorSearch=search,priorCategory=category,priorKey=selectedKey;
            bool priorLegacy=showLegacy,priorChanged=onlyReplaced;Rect bounds=position;
            var priorPage=studioPage;bool priorCompact=compactMenu,priorDetail=detailOpen;
            var entry=catalog.Entries.Find(e=>e.Key=="JalsaReferenceV2/Icons/Trophy");Object priorReplacement=entry.Replacement;
            var imported=new List<string>();string folder=Root+"/ArtworkOverrides";bool folderExisted=AssetDatabase.IsValidFolder(folder);
            string source=Path.GetFullPath("Temp/jalsa-artwork-dashboard-probe.png");
            try
            {
                search="";category="All";showLegacy=false;onlyReplaced=false;
                studioPage=StudioPage.Artwork;compactMenu=false;detailOpen=false;CreateGUI();Show();Focus();
                position=new Rect(bounds.x,bounds.y,1040,720);for(int i=0;i<4;i++)yield return null;
                DashboardCheck(report,rootVisualElement.panel!=null&&grid!=null&&tabs.Count==8,"native dashboard grid, category tabs and detail panel constructed");
                DashboardCheck(report,filtered.Count>0&&filtered.All(e=>!IsLegacy(e.Key)),"default browser preserves but hides archived artwork");
                int activeCount=filtered.Count;legacyToggle.value=true;
                DashboardCheck(report,filtered.Count>activeCount&&filtered.Count==catalog.Entries.Count,"legacy toggle exposes retained original collections");legacyToggle.value=false;
                searchField.value="tRoPhY";
                DashboardCheck(report,filtered.Count>0&&filtered.All(e=>e.Key.IndexOf("trophy",StringComparison.OrdinalIgnoreCase)>=0),"case-insensitive search filters artwork keys");
                searchField.value="__no_artwork_matches__";
                DashboardCheck(report,filtered.Count==0&&emptyState.style.display.value==DisplayStyle.Flex,"empty search has an explicit recovery state");
                Press("clear-artwork-filters");Press("category-Home");
                DashboardCheck(report,filtered.Count>0&&filtered.All(e=>CategoryFor(e.Key)=="Home"),"native category action selects only Home artwork");
                Press("category-Icons");for(int i=0;i<3;i++)yield return null;
                DashboardCheck(report,grid.Query<Image>().ToList().Any(image=>image.vectorImage!=null),"virtualized grid renders native vector-image thumbnails");
                Press("category-All");for(int i=0;i<3;i++)yield return null;
                int visible=grid.Query<Button>(className:"artwork-card").ToList().Count;
                DashboardCheck(report,visible>0&&visible<filtered.Count,"grid materializes visible artwork instead of every image");
                searchField.value="Trophy";for(int i=0;i<3;i++)yield return null;
                Press("artwork-tile-"+entry.Key);
                DashboardCheck(report,selectedKey==entry.Key&&rootVisualElement.Q<Label>("selected-artwork-name")?.text==FriendlyName(entry.Key),"native thumbnail selection opens named artwork review");
                DashboardCheck(report,rootVisualElement.Q<Image>("artwork-original")?.image==entry.Original&&rootVisualElement.Q<Image>("artwork-current")?.image==entry.Current,"detail panel displays original and current previews");
                var field=rootVisualElement.Q<ObjectField>("artwork-replacement");
                var candidate=UiArtwork.Load<Texture2D>("JalsaReferenceV2/Icons/Coin");
                if(candidate==entry.Replacement)candidate=UiArtwork.Load<Texture2D>("JalsaReferenceV2/Icons/Cards");
                field.value=candidate;yield return null;
                DashboardCheck(report,catalog.Entries.Find(e=>e.Key==entry.Key).Replacement==candidate&&UiArtwork.Load<Texture2D>(entry.Key)==candidate,"native replacement field saves and updates shared resolution");
                changedToggle.value=true;
                DashboardCheck(report,filtered.Any(e=>e.Key==entry.Key)&&filtered.All(e=>e.Replacement!=null),"changed-only filter exposes actual overrides");
                Press("reset-artwork");yield return null;
                entry=catalog.Entries.Find(e=>e.Key==entry.Key);
                DashboardCheck(report,entry.Replacement==null,"native reset action restores original artwork");
                var transient=new Texture2D(2,2);
                try {DashboardCheck(report,!SetReplacement(entry,transient)&&entry.Replacement==null,"transient/non-project images cannot become persistent overrides");}
                finally {Object.DestroyImmediate(transient);}
                DashboardCheck(report,ImportReplacement("",false)==null&&ImportReplacement(Root+"/Editor/UiArtworkEditor.cs",false)==null,"cancelled or unsupported file selection retains the current artwork");
                File.Copy(entry.AssetPath,source,true);
                var first=ImportReplacement(source,false);if(first!=null)imported.Add(AssetDatabase.GetAssetPath(first));
                var second=ImportReplacement(source,false);if(second!=null)imported.Add(AssetDatabase.GetAssetPath(second));
                DashboardCheck(report,first is Texture2D&&second is Texture2D&&imported.Count==2&&imported[0]!=imported[1]&&imported.All(x=>x.StartsWith(folder+"/",StringComparison.Ordinal)),"external replacement imports use distinct files and preserve originals");
                searchField.value="";onlyReplaced=false;changedToggle.SetValueWithoutNotify(false);RefreshGrid();
                DashboardCheck(report,LayoutFor(599,false)==StudioLayout.Top&&LayoutFor(900,false)==StudioLayout.Rail&&LayoutFor(1200,false)==StudioLayout.Expanded&&LayoutFor(1280,true)==StudioLayout.Rail,"responsive mode boundaries and manual compact override");
                Press("studio-nav-Store");
                DashboardCheck(report,studioPage==StudioPage.Store&&storePanel.style.display.value==DisplayStyle.Flex&&artworkPage.style.display.value==DisplayStyle.None,"Store route displays its independent mock catalog");
                DashboardCheck(report,StudioStorePanel.ValidateModelProbe(),"store model validates price, duration and required names without modifying saved data");
                Press("studio-nav-Users");
                DashboardCheck(report,studioPage==StudioPage.Users&&usersPanel.style.display.value==DisplayStyle.Flex&&storePanel.style.display.value==DisplayStyle.None,"Users route displays independent demo directory");
                DashboardCheck(report,StudioUsersPanel.ValidateModelProbe(),"demo moderation transition validates reason, rejects duplicates, preserves balances and records history");
                Press("studio-nav-Rooms");
                DashboardCheck(report,studioPage==StudioPage.Rooms&&roomsPanel.style.display.value==DisplayStyle.Flex&&usersPanel.style.display.value==DisplayStyle.None,"Rooms route displays independent room fixtures");
                DashboardCheck(report,StudioRoomsPanel.ValidateModelProbe(),"room admission changes preserve occupants, roles, owner presence and other fixtures");
                foreach(var page in new[]{StudioPage.Overview,StudioPage.Games,StudioPage.Economy,StudioPage.Moderation,StudioPage.Localization,StudioPage.Settings})
                {
                    // Route call is independent of the current wide/compact navigation presentation.
                    SetStudioPage(page);
                    DashboardCheck(report,extras.IsVisible(page.ToString())&&artworkPage.style.display.value==DisplayStyle.None&&roomsPanel.style.display.value==DisplayStyle.None,"studio route "+page+" displays its own module");
                }
                DashboardCheck(report,StudioExtraPages.ValidateModelProbe(),"sandbox currency and report transitions reject invalid actions");
                Press("studio-nav-Artwork");
                DashboardCheck(report,studioPage==StudioPage.Artwork&&selectedKey==entry.Key&&searchField.value=="","return to Artwork preserves selected key and filters");
                position=new Rect(bounds.x,bounds.y,600,500);for(int i=0;i<4;i++)yield return null;
                DashboardCheck(report,studioLayout==StudioLayout.Top&&inspector.style.display.value==DisplayStyle.None,"narrow shell uses top navigation and a full-width browser");
                int narrow=columns;RecordDashboardLayout(report);
                searchField.value="Trophy";for(int i=0;i<3;i++)yield return null;
                Press("artwork-tile-"+entry.Key);yield return null;
                DashboardCheck(report,detailOpen&&browser.style.display.value==DisplayStyle.None&&inspector.style.display.value==DisplayStyle.Flex,"narrow selection opens the dedicated inspector");
                Press("artwork-detail-back");yield return null;
                DashboardCheck(report,!detailOpen&&browser.style.display.value==DisplayStyle.Flex&&searchField.value=="Trophy","back preserves the artwork filter");
                searchField.value="";
                position=new Rect(bounds.x,bounds.y,840,640);for(int i=0;i<4;i++)yield return null;RecordDashboardLayout(report);
                position=new Rect(bounds.x,bounds.y,1280,800);for(int i=0;i<4;i++)yield return null;
                int wide=columns;RecordDashboardLayout(report);
                DashboardCheck(report,studioLayout==StudioLayout.Expanded&&wide>narrow,"wide dashboard restores the side inspector and adds columns relative to 600 units");
                Press("studio-menu-toggle");yield return null;
                DashboardCheck(report,studioLayout==StudioLayout.Rail&&compactMenu,"manual compact menu collapses the wide sidebar");
                Press("studio-menu-toggle");
            }
            finally
            {
                Undo.RevertAllDownToGroup(reviewUndoGroup);
                entry=catalog.Entries.Find(e=>e.Key=="JalsaReferenceV2/Icons/Trophy");SetReplacement(entry,priorReplacement);
                foreach(string path in imported)
                {
                    string full=Path.GetFullPath(path),allowed=Path.GetFullPath(folder)+Path.DirectorySeparatorChar;
                    if(!full.StartsWith(allowed,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Unexpected probe cleanup path.");
                    AssetDatabase.DeleteAsset(path);
                }
                if(!folderExisted&&Directory.Exists(folder)&&!Directory.EnumerateFileSystemEntries(folder).Any())AssetDatabase.DeleteAsset(folder);
                if(File.Exists(source))File.Delete(source);
                search=priorSearch;category=priorCategory;selectedKey=priorKey;showLegacy=priorLegacy;onlyReplaced=priorChanged;
                studioPage=priorPage;compactMenu=priorCompact;detailOpen=priorDetail;
                position=bounds;CreateGUI();
                DashboardCheck(report,catalog.Entries.Find(e=>e.Key==entry.Key).Replacement==priorReplacement,"dashboard review restores prior artwork and editor filters");
            }
        }
        private void RecordDashboardLayout(DashboardReport report)
        {
            var cards=grid.Query<Button>(className:"artwork-card").ToList();
            var frame=browser.worldBound;
            report.layouts.Add(new DashboardLayout{width=rootVisualElement.worldBound.width,height=rootVisualElement.worldBound.height,browserWidth=frame.width,columns=columns,visibleCards=cards.Count});
            DashboardCheck(report,frame.width>0&&cards.Count>0&&cards.All(c=>c.worldBound.xMin>=frame.xMin-1&&c.worldBound.xMax<=frame.xMax+1),"visible thumbnail cards stay inside browser bounds at "+rootVisualElement.worldBound.width+" units");
        }

        // Native probe uses the same persistence/Undo/USS code as the editing UI.
        public static void RunNativeReview()
        {
            var window=GetWindow<UiArtworkEditor>("UI Artwork Editor");window.catalog=EnsureCatalog();
            var value=window.catalog;var checks=new List<string>();
            var icon=value.Entries.Find(e=>e.Key=="JalsaReferenceV2/Icons/Trophy");
            var button=value.Entries.Find(e=>e.Key=="JalsaReferenceV2/Buttons/PrimaryPurple");
            Object oldIcon=icon.Replacement,oldButton=button.Replacement;
            window.selectedKey=icon.Key;window.Repaint();
            int undo=Undo.GetCurrentGroup();Undo.IncrementCurrentGroup();undo=Undo.GetCurrentGroup();
            try
            {
                Undo.RecordObject(value,"Review shared artwork replacement");
                icon.Replacement=UiArtwork.Load<Texture2D>("JalsaReferenceV2/Icons/Coin");
                button.Replacement=UiArtwork.Load<Texture2D>("JalsaReferenceV2/Buttons/SecondaryCyan");
                EditorUtility.SetDirty(value);Undo.FlushUndoRecordObjects();window.Apply(true);
                checks.Add((UiArtwork.Load<Texture2D>(icon.Key)==icon.Replacement?"PASS: ":"FAIL: ")+"shared icon resolves replacement");
                checks.Add((UiArtwork.Load<Texture2D>(button.Key)==button.Replacement?"PASS: ":"FAIL: ")+"shared action resolves replacement");
                string generated=File.ReadAllText(OverridePath);
                checks.Add((generated.Contains("SecondaryCyan.png")&&generated.Contains("Button.primary")?"PASS: ":"FAIL: ")+"USS consumers retain selectors and replacement");
                Undo.PerformUndo();
                icon=value.Entries.Find(e=>e.Key=="JalsaReferenceV2/Icons/Trophy");button=value.Entries.Find(e=>e.Key=="JalsaReferenceV2/Buttons/PrimaryPurple");
                checks.Add((icon.Replacement==oldIcon&&button.Replacement==oldButton?"PASS: ":"FAIL: ")+"Undo restores original catalog state");
                Undo.PerformRedo();
                icon=value.Entries.Find(e=>e.Key=="JalsaReferenceV2/Icons/Trophy");button=value.Entries.Find(e=>e.Key=="JalsaReferenceV2/Buttons/PrimaryPurple");
                checks.Add((icon.Replacement!=oldIcon&&button.Replacement!=oldButton?"PASS: ":"FAIL: ")+"Redo restores shared replacements");
            }
            finally
            {
                Undo.RevertAllDownToGroup(undo);
                icon=value.Entries.Find(e=>e.Key=="JalsaReferenceV2/Icons/Trophy");button=value.Entries.Find(e=>e.Key=="JalsaReferenceV2/Buttons/PrimaryPurple");
                icon.Replacement=oldIcon;button.Replacement=oldButton;window.Apply(true);
                UiArtwork.Invalidate();
                string actual=AssetDatabase.GetAssetPath(UiArtwork.Load<Texture2D>(icon.Key));
                string expected=oldIcon!=null?AssetDatabase.GetAssetPath(oldIcon):icon.AssetPath;
                checks.Add((actual==expected?"PASS: ":"FAIL: ")+"review restores persistent production artwork (actual="+actual+", expected="+expected+")");
                string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../planning/editor-dashboard-10.6.7/artwork-native-review.txt"));
                Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllLines(path,checks);Debug.Log("JALSA_ARTWORK_EDITOR_REVIEW: "+string.Join("; ",checks));
            }
        }
    }
    [InitializeOnLoad]
    internal static class UiArtworkEditorRequests
    {
        private static double next;
        static UiArtworkEditorRequests(){EditorApplication.update+=Poll;}
        private static void Poll()
        {
            if(EditorApplication.timeSinceStartup<next||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            next=EditorApplication.timeSinceStartup+2;
            if(!File.Exists("Temp/JalsaArtworkEditor.request"))return;
            string command=File.ReadAllText("Temp/JalsaArtworkEditor.request").Trim();File.Delete("Temp/JalsaArtworkEditor.request");
            UiArtworkEditor.EnsureCatalog();
            if(command=="dashboard-review")UiArtworkEditor.RunDashboardReview();else if(command=="review")UiArtworkEditor.RunNativeReview();else UiArtworkEditor.Open();
        }
    }
}
