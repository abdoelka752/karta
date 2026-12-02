using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Jalsa.Family.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace Jalsa.Family.Editor
{
    // Editor preview modules; no runtime configuration writes or production services.
    internal sealed class StudioExtraPages
    {
        private readonly Dictionary<string,VisualElement> pages=new Dictionary<string,VisualElement>();
        private readonly Func<string,Texture2D> art;
        private readonly Func<int> assets,items,users,activeUsers,rooms,liveRooms;
        private readonly Func<long> coins,diamonds;
        private readonly Action<string> navigate,openArtwork;
        private readonly Func<UiRoute,UiLanguage,string> preview;
        private readonly Func<bool> getCompact;
        private readonly Action<bool> setCompact;
        private readonly Dictionary<string,Label> metrics=new Dictionary<string,Label>();
        private readonly List<KeyValuePair<string,Image>> gameImages=new List<KeyValuePair<string,Image>>();
        private readonly List<EnumField> languageFields=new List<EnumField>();
        private UiLanguage language=UiLanguage.Darija;
        private Toggle compactField;
        private Label economyTotals;
        private readonly List<DemoReport> reports=new List<DemoReport>{
            new DemoReport("REPORT-001","Account","DEMO-1002","Sample abusive profile report"),
            new DemoReport("REPORT-002","Room","ROOM-DEMO-01","Sample room conduct report"),
            new DemoReport("REPORT-003","Store","demo-frame-01","Sample catalog metadata report")
        };
        private readonly List<string> ledger=new List<string>();
        private long walletCoins,walletDiamonds;
        private readonly Dictionary<string,string[]> translationDrafts=new Dictionary<string,string[]>();

        private sealed class DemoReport
        {
            public readonly string id,kind,target,description;
            public string state="Pending",reason="",utc="";
            public DemoReport(string id,string kind,string target,string description){this.id=id;this.kind=kind;this.target=target;this.description=description;}
        }
        public StudioExtraPages(VisualElement parent,Func<string,Texture2D> art,Func<int> assets,Func<int> items,Func<int> users,Func<int> activeUsers,Func<long> coins,Func<long> diamonds,Func<int> rooms,Func<int> liveRooms,Action<string> navigate,Action<string> openArtwork,Func<UiRoute,UiLanguage,string> preview,Func<bool> getCompact,Action<bool> setCompact)
        {
            this.art=art;this.assets=assets;this.items=items;this.users=users;this.activeUsers=activeUsers;this.coins=coins;this.diamonds=diamonds;this.rooms=rooms;this.liveRooms=liveRooms;
            this.navigate=navigate;this.openArtwork=openArtwork;this.preview=preview;this.getCompact=getCompact;this.setCompact=setCompact;
            BuildOverview(Page(parent,"Overview","Local workspace snapshot · not live analytics"));
            BuildGames(Page(parent,"Games","Seven existing game routes · visual authoring only"));
            BuildEconomy(Page(parent,"Economy","Virtual currency sandbox · no real balances or purchases"));
            BuildModeration(Page(parent,"Moderation","Fictional reports · decisions never affect player access"));
            BuildLocalization(Page(parent,"Localization","Actual UI copy · session draft review"));
            BuildSettings(Page(parent,"Settings","Editor preferences · runtime and Android settings unchanged"));
        }
        private ScrollView Page(VisualElement parent,string name,string subtitle)
        {
            var page=new VisualElement{name="studio-"+name.ToLowerInvariant()};page.AddToClassList("studio-page");page.AddToClassList("studio-extra-page");parent.Add(page);pages.Add(name,page);
            page.Add(Text(name,"dashboard-title","dashboard-title"));page.Add(Text(subtitle,"dashboard-hint"));
            var scroll=new ScrollView(ScrollViewMode.Vertical);scroll.AddToClassList("studio-extra-scroll");page.Add(scroll);return scroll;
        }
        private static Label Text(string text,string cls,string name=null)
        {
            var label=new Label(text);label.AddToClassList(cls);if(name!=null)label.name=name;return label;
        }
        private static Button Button(string text,Action action,string name=null,bool primary=false)
        {
            var b=new Button(action){text=text};if(name!=null)b.name=name;b.AddToClassList("dashboard-button");if(primary)b.AddToClassList("primary");return b;
        }
        private static VisualElement Section(VisualElement parent,string title)
        {
            var section=new VisualElement();section.AddToClassList("studio-extra-section");section.Add(Text(title,"studio-section-title"));parent.Add(section);return section;
        }
        private static VisualElement Row(VisualElement parent)
        {
            var row=new VisualElement();row.AddToClassList("studio-extra-row");parent.Add(row);return row;
        }
        private static TextField Search(VisualElement parent,string hint)
        {
            var input=new TextField();input.textEdition.placeholder=hint;input.AddToClassList("studio-search");parent.Add(input);return input;
        }
        private static DropdownField Choice(VisualElement parent,string label,params string[] values)
        {
            var field=new DropdownField(label,new List<string>(values),0);parent.Add(field);return field;
        }
        private EnumField LanguageField(VisualElement parent)
        {
            var field=new EnumField("Language",language);languageFields.Add(field);parent.Add(field);
            field.RegisterValueChangedCallback(e=>{language=(UiLanguage)e.newValue;foreach(var f in languageFields)f.SetValueWithoutNotify(language);});return field;
        }
        public void Show(string name)
        {
            foreach(var pair in pages)pair.Value.style.display=pair.Key==name?DisplayStyle.Flex:DisplayStyle.None;
            if(name=="Overview")RefreshOverview();
            if(name=="Games")foreach(var pair in gameImages)pair.Value.image=art(pair.Key);
            if(name=="Economy")RefreshEconomyTotals();
            if(name=="Settings"&&compactField!=null)compactField.SetValueWithoutNotify(getCompact());
        }
        internal bool IsVisible(string name)=>pages.TryGetValue(name,out var page)&&page.style.display.value==DisplayStyle.Flex;
        private void BuildOverview(VisualElement parent)
        {
            var grid=Row(parent);
            foreach(var name in new[]{"Artwork","Store","Users","Rooms","Games","Moderation"})
            {
                var key=name;
                var tile=new VisualElement();tile.AddToClassList("studio-metric-card");grid.Add(tile);
                tile.Add(Text(name,"studio-section-title"));var value=Text("—","studio-metric-value");tile.Add(value);metrics.Add(name,value);
                tile.Add(Button("Open "+name,()=>navigate(key)));
            }
            var quick=Section(parent,"Workspace");
            quick.Add(Text("Unity "+Application.unityVersion+" · UI Toolkit · Android / desktop preview","store-message"));
            var row=Row(quick);
            foreach(var name in new[]{"Economy","Localization","Settings"}){var key=name;row.Add(Button(name,()=>navigate(key)));}
            var scope=Section(parent,"Review checklist");
            foreach(var note in new[]{"Artwork replacement / reset / Unity Undo","Store picker / save / import / price and duration","User moderation and room admission demo","Game routes and Darija / French / English","Compact navigation, scroll, narrow and wide layouts","Phone / Android verification is a separate step"})scope.Add(Text(note,"users-detail-line"));
            scope.Add(Text("No production accounts, telemetry, payments, voice or database connected.","store-message"));
        }
        private void RefreshOverview()
        {
            metrics["Artwork"].text=assets()+" catalog entries";
            int count=items();metrics["Store"].text=count<0?"Local catalog unavailable":count+" local items";
            metrics["Users"].text=users()+" demo · "+activeUsers()+" active";
            metrics["Rooms"].text=rooms()+" demo · "+liveRooms()+" live";
            metrics["Games"].text=JalsaApp.Games.Length+" routes";
            metrics["Moderation"].text=reports.Count(r=>r.state=="Pending")+" pending demo";
        }
        private void BuildGames(VisualElement parent)
        {
            LanguageField(parent);
            var notice=Text("Choose a game to inspect its real scene route.","store-message");parent.Add(notice);
            var search=Search(parent,"Search games");
            var grid=Row(parent);
            var cards=new Dictionary<string,VisualElement>();
            foreach(var route in JalsaApp.Games)
            {
                var game=route;string key=JalsaApp.GameKey(game),artKey="JalsaHomeV2/"+key;
                var card=new VisualElement();card.AddToClassList("studio-game-card");grid.Add(card);cards.Add(key,card);
                var image=new Image{scaleMode=ScaleMode.ScaleToFit};image.AddToClassList("studio-game-image");card.Add(image);gameImages.Add(new KeyValuePair<string,Image>(artKey,image));
                card.Add(Text(UiCopy.Get(key,UiLanguage.English),"studio-section-title"));
                card.Add(Text(game.ToString(),"inspector-key"));
                card.Add(Button("Preview game",()=>notice.text=preview(game,language),"studio-game-preview-"+key,true));
                card.Add(Button("Edit shared artwork",()=>openArtwork(artKey)));
            }
            var empty=Text("No games match.","store-message");empty.style.display=DisplayStyle.None;parent.Add(empty);
            search.RegisterValueChangedCallback(e=>{int n=0;foreach(var pair in cards){bool show=pair.Key.IndexOf((e.newValue??"").Trim(),StringComparison.OrdinalIgnoreCase)>=0;pair.Value.style.display=show?DisplayStyle.Flex:DisplayStyle.None;if(show)n++;}empty.style.display=n==0?DisplayStyle.Flex:DisplayStyle.None;});
            var links=Section(parent,"Visual assets & review");
            links.Add(Button("Open card faces",()=>openArtwork("JalsaCards/RedrawnV1/00_coins_01")));
            links.Add(Text("Game modes, rules, seats and reward logic remain in the current game code. Preview does not publish changes or alter game availability.","store-message"));
        }
        private void RefreshEconomyTotals()
        {
            economyTotals.text="Demo user balances (read-only): "+coins().ToString("N0")+" Coins · "+diamonds().ToString("N0")+" Diamonds";
        }
        private void BuildEconomy(VisualElement parent)
        {
            var summary=Section(parent,"Current demo overview");economyTotals=Text("","users-detail-line");summary.Add(economyTotals);summary.Add(Button("Open Store catalog",()=>navigate("Store")));summary.Add(Button("Open Users",()=>navigate("Users")));
            var sandbox=Section(parent,"Isolated wallet simulation");
            sandbox.Add(Text("Test credit/debit and validation on a separate temporary wallet, not a user account.","store-message"));
            var balance=Text("","studio-metric-value");sandbox.Add(balance);
            var currency=Choice(sandbox,"Currency","Coins","Diamonds");
            var direction=Choice(sandbox,"Operation","Credit","Debit");
            var amount=new IntegerField("Amount"){value=100};sandbox.Add(amount);
            var reason=new TextField("Reason"){maxLength=160};sandbox.Add(reason);
            var message=Text("","store-message");sandbox.Add(message);
            var history=Section(parent,"Sandbox ledger");
            var entries=new VisualElement();history.Add(entries);
            Action refresh=()=>{balance.text=walletCoins.ToString("N0")+" C  ·  "+walletDiamonds.ToString("N0")+" D";entries.Clear();if(ledger.Count==0)entries.Add(Text("No transactions.","store-message"));foreach(var line in ledger.AsEnumerable().Reverse())entries.Add(Text(line,"users-detail-line"));};
            sandbox.Add(Button("Apply simulation",()=>
            {
                string why=(reason.value??"").Trim();bool isCoin=currency.value=="Coins",credit=direction.value=="Credit";
                long current=isCoin?walletCoins:walletDiamonds;
                if(why.Length==0||!TryAmount(current,amount.value,credit,out long next)){message.text="Enter a reason and a positive valid amount. Debit cannot exceed the sandbox balance.";return;}
                if(isCoin)walletCoins=next;else walletDiamonds=next;
                ledger.Add(DateTime.UtcNow.ToString("HH:mm:ss 'UTC'")+" · "+direction.value+" "+amount.value.ToString("N0")+" "+currency.value+" · "+why);
                message.text="Simulation applied; user balances unchanged.";reason.value="";refresh();
            },"studio-wallet-apply",true));
            sandbox.Add(Button("Reset sandbox",()=>{if(!EditorUtility.DisplayDialog("Reset demo wallet?","Only the temporary wallet and its ledger will be cleared.","Reset","Cancel"))return;walletCoins=walletDiamonds=0;ledger.Clear();message.text="Sandbox reset.";refresh();}));
            refresh();RefreshEconomyTotals();
        }
        private static bool TryAmount(long current,int amount,bool credit,out long next)
        {
            next=current;if(amount<=0||current<0)return false;
            if(credit){if(current>long.MaxValue-amount)return false;next=current+amount;return true;}
            if(current<amount)return false;next=current-amount;return true;
        }
        private static bool Review(DemoReport report,string decision,string reason,string utc)
        {
            reason=(reason??"").Trim();
            if(report==null||report.state!="Pending"||(decision!="Resolved"&&decision!="Dismissed")||reason.Length==0||reason.Length>240)return false;
            report.state=decision;report.reason=reason;report.utc=utc;return true;
        }
        private void BuildModeration(VisualElement parent)
        {
            var toolbar=Row(parent);var search=Search(toolbar,"Search report ID, target or type");var filter=Choice(toolbar,"Status","All statuses","Pending","Resolved","Dismissed");
            var list=Section(parent,"Report queue");
            var detail=Section(parent,"Review report");var notice=Text("Select a report.","store-message");detail.Add(notice);
            var cards=new VisualElement();list.Add(cards);DemoReport selected=null;
            var result=Text("","store-message");parent.Add(result);
            Action refresh=null;Action show=null;
            show=()=>
            {
                detail.Clear();detail.Add(Text("Review report","studio-section-title"));
                if(selected==null){detail.Add(Text("Select a report.","store-message"));return;}
                var report=selected;
                detail.Add(Text(report.id+" · "+report.kind+" · "+report.state,"inspector-title"));
                detail.Add(Text(report.target+" — "+report.description,"users-detail-line"));
                detail.Add(Button("Open "+report.kind+" directory",()=>navigate(report.kind=="Account"?"Users":report.kind=="Room"?"Rooms":"Store")));
                if(report.state!="Pending"){detail.Add(Text(report.utc+" · "+report.reason,"store-message"));return;}
                var reason=new TextField("Decision reason"){maxLength=240};detail.Add(reason);
                var actions=Row(detail);
                foreach(var decision in new[]{"Resolved","Dismissed"})
                {
                    var target=decision;
                    actions.Add(Button(target=="Resolved"?"Resolve report":"Dismiss report",()=>
                    {
                        string why=(reason.value??"").Trim();
                        if(why.Length==0){result.text="A decision reason is required.";return;}
                        if(!EditorUtility.DisplayDialog("Review demo report",target+" "+report.id+"? No account or room state changes.","Confirm","Cancel"))return;
                        if(!Review(report,target,why,DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss 'UTC'")))return;
                        result.text=report.id+" · "+target;refresh();show();
                    },null,target=="Resolved"));
                }
            };
            refresh=()=>
            {
                cards.Clear();int count=0;
                foreach(var r in reports)
                {
                    if(filter.value!="All statuses"&&r.state!=filter.value)continue;
                    if((r.id+" "+r.target+" "+r.kind+" "+r.description).IndexOf((search.value??"").Trim(),StringComparison.OrdinalIgnoreCase)<0)continue;
                    count++;var report=r;cards.Add(Button(r.id+"  ·  "+r.kind+"  ·  "+r.target+"  ·  "+r.state,()=>{selected=report;show();}));
                }
                if(count==0)cards.Add(Text("No matching reports.","store-message"));
            };
            search.RegisterValueChangedCallback(e=>refresh());filter.RegisterValueChangedCallback(e=>refresh());refresh();
            parent.Add(Text("Report decisions are session-only. Account suspensions remain in Users; room admission remains in Rooms.","store-message"));
        }
        private void BuildLocalization(VisualElement parent)
        {
            var previewSection=Section(parent,"Native screen preview");
            var route=new EnumField("Screen",UiRoute.Home);previewSection.Add(route);LanguageField(previewSection);
            var note=Text("Open JalsaFamilyUI and inspect the Game view at target device sizes.","store-message");previewSection.Add(note);
            previewSection.Add(Button("Preview selected screen",()=>note.text=preview((UiRoute)route.value,language),"studio-localization-preview",true));
            var copy=Section(parent,"Translation review");
            copy.Add(Text("Values come from UiCopy.Get. Drafts are session-only and can be copied; they never overwrite runtime translations.","store-message"));
            var search=Search(copy,"Search translation key or text");
            var keys=new List<string>();var filtered=new List<string>();
            try
            {
                string path=Path.Combine(Application.dataPath,"JalsaFamily/Scripts/UiCopy.cs");
                keys.AddRange(Regex.Matches(File.ReadAllText(path),@"\{\s*""([^""]+)""\s*,\s*new\s*\[\s*\]").Cast<Match>().Select(m=>m.Groups[1].Value).Distinct().OrderBy(k=>k,StringComparer.Ordinal));
            }
            catch(Exception ex){copy.Add(Text("Cannot enumerate source keys: "+ex.Message,"store-message"));}
            var count=Text("","store-count");copy.Add(count);
            var list=new ListView(filtered,28,()=>new Label(),(element,index)=>{((Label)element).text=filtered[index];}){selectionType=SelectionType.Single};
            list.style.height=220;list.virtualizationMethod=CollectionVirtualizationMethod.FixedHeight;copy.Add(list);
            var editor=Section(parent,"Selected translation");editor.Add(Text("Select a key to review all three languages.","store-message"));
            var arabicFont=Resources.Load<FontAsset>("JalsaNaskhUI");
            Action<string> select=key=>
            {
                editor.Clear();editor.Add(Text(key,"inspector-title"));
                var originals=new[]{UiCopy.Get(key,UiLanguage.Darija),UiCopy.Get(key,UiLanguage.French),UiCopy.Get(key,UiLanguage.English)};
                if(!translationDrafts.TryGetValue(key,out var draft))draft=(string[])originals.Clone();
                var fields=new List<TextField>();
                for(int i=0;i<3;i++)
                {
                    var lang=(UiLanguage)i;var group=Section(editor,lang.ToString());
                    var original=Text(originals[i],"users-detail-line");group.Add(original);
                    var field=new TextField("Draft"){multiline=true,value=draft[i]};field.style.minHeight=60;group.Add(field);fields.Add(field);
                    if(i==0&&arabicFont!=null){original.style.unityFontDefinition=FontDefinition.FromSDFFont(arabicFont);field.style.unityFontDefinition=FontDefinition.FromSDFFont(arabicFont);}
                }
                var info=Text("","store-message");editor.Add(info);
                var actions=Row(editor);
                actions.Add(Button("Save review draft",()=>{translationDrafts[key]=fields.Select(f=>f.value??"").ToArray();info.text="Saved for this session only.";}));
                actions.Add(Button("Copy draft",()=>{EditorGUIUtility.systemCopyBuffer=key+"\n"+string.Join("\n",fields.Select(f=>f.value??""));info.text="Copied draft to clipboard.";}));
                actions.Add(Button("Reset draft",()=>{translationDrafts.Remove(key);for(int i=0;i<3;i++)fields[i].SetValueWithoutNotify(originals[i]);info.text="Reset to current UiCopy values.";}));
            };
            list.selectionChanged+=selection=>{var key=selection.OfType<string>().FirstOrDefault();if(key!=null)select(key);};
            Action refresh=()=>{string q=(search.value??"").Trim();list.ClearSelection();filtered.Clear();filtered.AddRange(keys.Where(k=>k.IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0||Enum.GetValues(typeof(UiLanguage)).Cast<UiLanguage>().Any(l=>UiCopy.Get(k,l).IndexOf(q,StringComparison.OrdinalIgnoreCase)>=0)));count.text=filtered.Count+" / "+keys.Count+" keys";list.RefreshItems();editor.Clear();editor.Add(Text("Select a key to review translations.","store-message"));};
            search.RegisterValueChangedCallback(e=>refresh());refresh();
            var devices=Section(parent,"Target viewports (Game view manual check)");
            devices.Add(Text("360×740 · 360×800 · 390×844 · 430×932","users-detail-line"));
            devices.Add(Text("Preview button changes route/language only; it does not resize Game view or certify Arabic shaping/RTL.","store-message"));
        }
        private void BuildSettings(VisualElement parent)
        {
            var appearance=Section(parent,"Workspace preferences");
            compactField=new Toggle("Compact sidebar"){value=getCompact()};appearance.Add(compactField);
            compactField.RegisterValueChangedCallback(e=>setCompact(e.newValue));
            appearance.Add(Text("Narrow windows use the page selector automatically; theme follows Unity.","store-message"));
            LanguageField(appearance);
            appearance.Add(Text("Language is shared by Games and Localization preview, not a player account setting.","store-message"));
            var project=Section(parent,"Project");
            project.Add(Text("Unity "+Application.unityVersion+" · Runtime 10.6 · UI Toolkit","users-detail-line"));
            project.Add(Text("GitHub: abdoelka752/karta · develop","users-detail-line"));
            project.Add(Button("Open GitHub repository",()=>Application.OpenURL("https://github.com/abdoelka752/karta/tree/develop")));
            project.Add(Button("Open project folder",()=>EditorUtility.RevealInFinder(Path.GetFullPath(Path.Combine(Application.dataPath,"..")))));
            var storage=Section(parent,"Local data");
            storage.Add(Text("Store: Library/KartaStudio/StorePreview.json. Users, Rooms, Moderation, Economy sandbox and translation drafts are temporary session fixtures.","store-message"));
            storage.Add(Button("Open local Library folder",()=>EditorUtility.RevealInFinder(Path.GetFullPath(Path.Combine(Application.dataPath,"../Library")))));
            var scope=Section(parent,"Production integration");
            scope.Add(Text("Backend, authentication, real voice, purchases, payments, multiplayer, remote permissions and deployment remain deferred. Unity version, fonts, Android settings and packages are not changed by Studio.","store-message"));
        }
        internal static bool ValidateModelProbe()
        {
            var report=new DemoReport("test","Room","fixture","sample");
            return !TryAmount(0,0,true,out _)&&!TryAmount(0,1,false,out _)&&!TryAmount(long.MaxValue,1,true,out _)&&
                TryAmount(0,100,true,out long a)&&a==100&&TryAmount(a,40,false,out long b)&&b==60&&
                !Review(report,"Resolved"," ","test")&&Review(report,"Resolved","reason","test")&&
                !Review(report,"Dismissed","again","test")&&report.state=="Resolved";
        }
    }
}
