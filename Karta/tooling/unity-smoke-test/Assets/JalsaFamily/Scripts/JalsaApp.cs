using System;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public enum UiRoute { Home, Rooms, CreateRoom, LiveRoom, Ronda, Hez2, Quinza, Touti, Parchisi, Draughts, Chess, Result, Friends, Shop, Profile, Settings, Ranking, Rewards, GameSetup, Messages, Conversation, PersonProfile, Requests, FullProfile }

    [ExecuteAlways, RequireComponent(typeof(UIDocument))]
    public sealed partial class JalsaApp : MonoBehaviour
    {
        public static readonly UiRoute[] Games = {UiRoute.Ronda, UiRoute.Hez2, UiRoute.Quinza, UiRoute.Touti, UiRoute.Parchisi, UiRoute.Draughts, UiRoute.Chess};
        public UiRoute CurrentRoute { get; private set; } = UiRoute.Home;
        public UiLanguage Language { get; private set; } = UiLanguage.Darija;
        public VisualElement View => app;
        public UiRoute SelectedGame { get; private set; } = UiRoute.Parchisi;
        private VisualElement mount, app, overlay, toast;
        private Action roomDrawerDismiss;
        private VisualElement roomDrawerLayer;
        private const float RoomDrawerOpenSeconds=.20f,RoomDrawerCloseSeconds=.16f;
        private bool privateRoom, hasSeat, host, micRequested, sounds = true;
        private int entry = 100;
        private string roomName = "";
        private IVisualElementScheduledItem toastTimer;
        private string L(string key) => UiCopy.Get(key, Language);

        // Resolve once per screen rebuild. Arabic and Latin text can coexist in any locale.
        private FontAsset naskhUiFont, robotoUiFont, originalUiFont;
        private static readonly Regex ArabicLetters=new Regex(@"[\u0620-\u063f\u0641-\u064a\u066e-\u06d3\u06fa-\u06ff\u0750-\u077f\u0870-\u088e\u08a0-\u08c9\ufb50-\ufdff\ufe70-\ufefc]");
        private void LoadInterfaceFonts()
        {
            // A selected source gets a new resource key; existing assets stay untouched.
            var choice=Resources.Load<UnityEngine.TextAsset>("JalsaArabicChoice");
            naskhUiFont=choice!=null?Resources.Load<FontAsset>(choice.text.Trim()):null;
            if(naskhUiFont==null)naskhUiFont=Resources.Load<FontAsset>("JalsaNaskhUI");
            if(naskhUiFont!=null&&naskhUiFont.atlasPopulationMode!=AtlasPopulationMode.Dynamic)
            {Debug.LogWarning("JALSA_UI_FONTS: selected Arabic asset is not dynamic; using original.");naskhUiFont=null;}
            robotoUiFont=Resources.Load<FontAsset>("JalsaRobotoUI");
            originalUiFont=Resources.Load<FontAsset>("JalsaArabic");
        }
        private FontAsset InterfaceFont()=>Language==UiLanguage.Darija
            ?(naskhUiFont!=null?naskhUiFont:originalUiFont)
            :(robotoUiFont!=null?robotoUiFont:originalUiFont);
        // Paragraph direction is independent of the installed font and of the app's layout.
        // First strong letter wins; digits and punctuation are weak/neutral. Never reverse strings.
        internal static LanguageDirection ResolveTextDirection(string text, LanguageDirection fallback)
        {
            foreach(char c in text??string.Empty)
            {
                if(!char.IsLetter(c))continue;
                if(ArabicLetters.IsMatch(c.ToString())||(c>='\u0590'&&c<='\u05ff'))return LanguageDirection.RTL;
                return LanguageDirection.LTR;
            }
            return fallback;
        }
        private LanguageDirection LocaleDirection=>Language==UiLanguage.Darija?LanguageDirection.RTL:LanguageDirection.LTR;
        private void ApplyTextFont(UnityEngine.UIElements.TextElement element,string text)
        {
            bool arabic=ArabicLetters.IsMatch(text??string.Empty);
            var font=string.IsNullOrEmpty(text)?InterfaceFont():arabic
                ?(naskhUiFont!=null?naskhUiFont:originalUiFont)
                :(robotoUiFont!=null?robotoUiFont:originalUiFont);
            // Retain stylesheet font choices unless optional typography is installed.
            if((naskhUiFont!=null||robotoUiFont!=null)&&font!=null)
                element.style.unityFontDefinition=FontDefinition.FromSDFFont(font);
            element.style.unityTextGenerator=TextGeneratorType.Advanced;
            element.languageDirection=ResolveTextDirection(text,LocaleDirection);
            element.EnableInClassList("room-type-arabic",naskhUiFont!=null&&(arabic||(string.IsNullOrEmpty(text)&&Language==UiLanguage.Darija)));
        }
        private void BindInputDirection(TextField field,bool numeric=false)
        {
            void Update(string value)
            {
                var direction=numeric?LanguageDirection.LTR:ResolveTextDirection(value,LocaleDirection);
                var align=direction==LanguageDirection.RTL?TextAnchor.MiddleRight:TextAnchor.MiddleLeft;
                field.languageDirection=direction;
                field.style.unityTextGenerator=TextGeneratorType.Advanced;
                field.style.unityTextAlign=align;
                foreach(var text in field.Query<UnityEngine.UIElements.TextElement>().ToList())
                {
                    ApplyTextFont(text,value);
                    text.languageDirection=direction;
                    text.style.unityTextAlign=align;
                }
            }
            Update(field.value);
            field.RegisterCallback<AttachToPanelEvent>(_=>Update(field.value));
            field.RegisterValueChangedCallback(e=>Update(e.newValue));
        }
        private static string FontDescription(FontAsset font)=>font==null?"missing":font.name+" ("+(font.sourceFontFile!=null?font.sourceFontFile.name:"source not exposed")+")";

#if UNITY_EDITOR
        // Native in-game comparison: same panel, same sample, same point size.
        // No room state, profile data or preferences are changed by the comparison.
        public void RefreshArtworkPreview()
        {
            homeArt.Clear(); UiArtwork.Invalidate();
            if(mount!=null)Show(CurrentRoute);
        }
        public void ShowTypographyComparison()
        {
            if(!Application.isPlaying||app==null)return;
            LoadInterfaceFonts();
            var layer=new VisualElement {name="jalsa-font-comparison"};
            app.Q("jalsa-font-comparison")?.RemoveFromHierarchy();
            layer.style.position=Position.Absolute;layer.style.left=0;layer.style.right=0;
            layer.style.top=0;layer.style.bottom=0;layer.style.backgroundColor=Color.white;
            layer.style.paddingLeft=12;layer.style.paddingRight=12;layer.style.paddingTop=12;
            var close=new Button(()=>layer.RemoveFromHierarchy()){text="Close font comparison"};
            close.style.color=Color.black;close.style.backgroundColor=new StyleColor((Color)new Color32(225,225,232,255));layer.Add(close);
            var scroll=new ScrollView();scroll.style.flexGrow=1;layer.Add(scroll);app.Add(layer);
            var oldNaskh=Resources.Load<FontAsset>("JalsaNaskhUI");
            var fonts=new[]{originalUiFont,oldNaskh,naskhUiFont};
            var seen=new System.Collections.Generic.HashSet<FontAsset>();
            foreach(var font in fonts)
            {
                if(font==null||!seen.Add(font))continue;
                var title=new Label(FontDescription(font));title.languageDirection=LanguageDirection.LTR;
                title.style.color=new StyleColor((Color)new Color32(80,80,90,255));title.style.fontSize=13;
                title.style.whiteSpace=WhiteSpace.Normal;title.style.marginTop=14;
                if(originalUiFont!=null)title.style.unityFontDefinition=FontDefinition.FromSDFFont(originalUiFont);
                scroll.Add(title);
                foreach(int size in new[]{16,20,24})
                {
                    var sample=new Label("مرحبا بك فالجلسة • متابعة • رسالة • دعوة للعبة");
                    sample.style.unityFontDefinition=FontDefinition.FromSDFFont(font);
                    sample.style.unityTextGenerator=TextGeneratorType.Advanced;
                    sample.languageDirection=LanguageDirection.RTL;sample.style.unityTextAlign=TextAnchor.MiddleRight;
                    sample.style.fontSize=size;sample.style.unityFontStyleAndWeight=FontStyle.Normal;
                    sample.style.color=Color.black;sample.style.whiteSpace=WhiteSpace.Normal;
                    sample.style.marginTop=5;sample.style.marginBottom=5;scroll.Add(sample);
                }
            }
        }
#endif
        private void OnEnable()
        {
            var doc=GetComponent<UIDocument>();
            if(doc.rootVisualElement==null) return;
            mount=doc.rootVisualElement.Q("mount")??doc.rootVisualElement;
            Show(CurrentRoute);
            if(Application.isPlaying&&app!=null)Debug.Log("JALSA_UI_FONTS: Arabic="+FontDescription(naskhUiFont!=null?naskhUiFont:originalUiFont)+"; Latin="+FontDescription(robotoUiFont!=null?robotoUiFont:originalUiFont));
        }

        private void OnDisable() { rondaDragCancel?.Invoke();toastTimer?.Pause();rondaComputerTimer?.Pause(); }
        public void SetLanguage(UiLanguage language) { Language=language; Show(CurrentRoute); }
        public static bool IsGame(UiRoute route) => Array.IndexOf(Games,route)>=0;
        public static string GameKey(UiRoute route) => route==UiRoute.Hez2?"hez2":route.ToString().ToLowerInvariant();
        private string Title(UiRoute route)
        {
            if(IsGame(route))return L(GameKey(route));
            switch(route)
            {
                case UiRoute.Home:return L("brand"); case UiRoute.CreateRoom:return L(social.HasOwnRoom?"roomSettings":"create");
                case UiRoute.Rooms:return L("myChatRooms");case UiRoute.Requests:return L("interactionNotifications");
                case UiRoute.LiveRoom:return PreviewRoomTitle(social.Room);
                case UiRoute.PersonProfile:return social.Person;
                case UiRoute.Conversation:return social.Person;
                case UiRoute.GameSetup:return L(GameKey(SelectedGame));
                default:return L(route.ToString().ToLowerInvariant());
            }
        }

        public void Show(UiRoute route)
        {
            // A direct legacy game/room route must not bypass closed-room admission.
            if(IsRoomScreen(route)&&!CanEnterRoomSession(social.Room))
            {var reason=RoomEntryFailure(social.Room);Show(UiRoute.Rooms);Toast(L(reason));return;}
            rondaDragCancel?.Invoke();
            var previousInput=app?.Q<TextField>("room-chat-input");
            var previousFocus=app?.panel?.focusController?.focusedElement as VisualElement;
            bool restoreRoomInput=CurrentRoute==route&&previousInput!=null&&Equals(previousInput.userData,social.Room.Id)&&previousFocus!=null&&(previousFocus==previousInput||previousInput.Contains(previousFocus));
            rondaComputerTimer?.Pause();
            RememberRoomOnNavigation(route);
            if(IsRoomScreen(route))roomRefreshAfterPause=false;
            RememberFullProfileNavigation(route);
            CurrentRoute=route;
            if(IsGame(route)) SelectedGame=route;
            if(mount==null)return;
            toastTimer?.Pause(); overlay=null; toast=null;
            mount.Clear();
            app=new VisualElement {name="jalsa-app"}; app.AddToClassList("app");
            app.AddToClassList("v4");
            app.AddToClassList("unified-ui");
            if(!IsRoomScreen(route)&&route!=UiRoute.Home)app.AddToClassList("unified-page");
            var sharedTheme=Resources.Load<StyleSheet>("JalsaUnifiedTheme");
            if(sharedTheme!=null)app.styleSheets.Add(sharedTheme);
            var artworkOverrides=Resources.Load<StyleSheet>("JalsaArtworkOverrides");
            if(artworkOverrides!=null)app.styleSheets.Add(artworkOverrides);
            if(Language==UiLanguage.Darija) app.AddToClassList("rtl");
            app.languageDirection=Language==UiLanguage.Darija?LanguageDirection.RTL:LanguageDirection.LTR;
            LoadInterfaceFonts();
            // Unity 6.3 recommends enabling ATG on the root; the project setting is already on.
            app.style.unityTextGenerator=TextGeneratorType.Advanced;
            app.EnableInClassList("naskh-ui",Language==UiLanguage.Darija&&naskhUiFont!=null);
            var font=InterfaceFont();
            if(font!=null) app.style.unityFontDefinition=FontDefinition.FromSDFFont(font);
            mount.Add(app);
            app.Add(Label(L(route==UiRoute.Ronda&&!(social.Room.Lobby?.Playing==true&&social.Room.Lobby.Proposal.Players.Count==3)?"rondaPracticeRibbon":"preview"),"preview-ribbon"));
            if(IsFullProfileRoute(route))
            {
                BuildIntegratedFullProfile();ApplySafeArea();BuildFloatingRoomCard();return;
            }
            var header=Box("header");
            if(route==UiRoute.Home)
            {
                header.Add(HomeDailyButton());header.Add(HomeLogo());header.Add(HomeAdButton());
            }
            else
            {
                header.Add(IconButton(UiSymbol.Back,()=>Show(UiRoute.Home),"header-back"));
                header.Add(Label(Title(route),"heading"));
                header.Add(IconButton(UiSymbol.Settings,()=>Show(UiRoute.Settings),"header-settings"));
            }
            app.Add(header);
            if(IsSocialRoute(route))app.AddToClassList("social-wire");
            if(route==UiRoute.Rooms||route==UiRoute.Messages||route==UiRoute.Requests)app.AddToClassList("reference-list");
            if(IsGame(route)||route==UiRoute.LiveRoom)
            {
                BuildRoomWireframe(route);
                if(restoreRoomInput)app.Q<TextField>("room-chat-input")?.schedule.Execute(()=>app.Q<TextField>("room-chat-input")?.Focus());
                ApplySafeArea();
                return;
            }
            var scroll=new ScrollView(ScrollViewMode.Vertical) {name="screen-scroll", verticalScrollerVisibility=ScrollerVisibility.Hidden, horizontalScrollerVisibility=ScrollerVisibility.Hidden};
            scroll.AddToClassList("scroll"); app.Add(scroll);
            scroll.schedule.Execute(()=>scroll.scrollOffset=Vector2.zero);
            var page=Box(IsGame(route)?"table-content":"page"); page.name="screen-content"; scroll.Add(page);
            if(route==UiRoute.Conversation)
            {
                page.AddToClassList("conversation-page");
                scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(e=>page.style.minHeight=e.newRect.height);
            }
            switch(route)
            {
                case UiRoute.Home:HomeWire(page);break;
                case UiRoute.Rooms:RoomsReference(page);break;
                case UiRoute.CreateRoom:CreateRoom(page);break;
                case UiRoute.LiveRoom:LiveRoom(page);break;
                case UiRoute.GameSetup:GameSetup(page);break;
                case UiRoute.Ronda:case UiRoute.Hez2:case UiRoute.Quinza:case UiRoute.Touti:CardGame(page,route);break;
                case UiRoute.Parchisi:case UiRoute.Draughts:case UiRoute.Chess:BoardGame(page,route);break;
                case UiRoute.Result:Result(page);break;
                case UiRoute.Friends:FriendsWire(page);break;
                case UiRoute.Shop:Shop(page);break;
                case UiRoute.Profile:ProfileWire(page);break;
                case UiRoute.PersonProfile:PersonWire(page);break;
                case UiRoute.Messages:MessagesReference(page);break;
                case UiRoute.Conversation:ConversationWire(page);break;
                case UiRoute.Requests:RequestsReference(page);break;
                case UiRoute.Settings:Settings(page);break;
                case UiRoute.Ranking:Ranking(page);break;
                case UiRoute.Rewards:Rewards(page);break;
            }
            if(IsGame(route)||route==UiRoute.LiveRoom) app.Add(ChatBar()); else app.Add(Navigation());
            ApplySafeArea();
            BuildFloatingRoomCard();
        }

        private void ApplySafeArea()
        {
            var panel=GetComponent<UIDocument>().panelSettings;
            if(!Application.isPlaying || panel==null || panel.targetTexture!=null)return;
            var safe=Screen.safeArea;
            float ratio=Screen.height>0?844f/Screen.height:1;
            app.style.paddingTop=Mathf.Max(0,(Screen.height-safe.yMax)*ratio);
            app.style.paddingBottom=Mathf.Max(0,safe.yMin*ratio);
        }

        private static VisualElement Box(string cls="") {var x=new VisualElement();foreach(var part in cls.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries))x.AddToClassList(part);return x;}
        private Label Label(string text,string cls="") {var x=new Label(text);foreach(var part in cls.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries))x.AddToClassList(part);ApplyTextFont(x,text);if(cls=="formula"||cls=="result-score")x.languageDirection=LanguageDirection.LTR;return x;}
        private Button Button(string text,Action action,string cls="",string id="")
        {
            var b=new Button(action) {text=text,name=id}; foreach(var part in cls.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries)) b.AddToClassList(part); ApplyTextFont(b,text); return b;
        }
        private Button ActionButton(string key,Action action,string cls="",string id="")=>Button(L(key),action,cls,id);
        private Button IconButton(UiSymbol icon,Action action,string id)
        {
            var b=new Button(action) {name=id,tooltip=id};b.AddToClassList("icon-button");
            if(id.StartsWith("header-"))
            {
                var glyph=icon==UiSymbol.Back?(Language==UiLanguage.Darija?RoomIcon.ChevronRight:RoomIcon.ChevronLeft):RoomIcon.Settings;
                b.Add(new RoomGlyph(glyph,20));return b;
            }
            var symbol=new SymbolElement(icon){Mirror=icon==UiSymbol.Back&&Language==UiLanguage.Darija};
            symbol.Ink=id.StartsWith("header-")||id=="room-settings"||id=="room-minimize"||id=="room-exit"||id=="room-follow-current"?Color.white:new Color32(105,97,216,255);
            b.Add(symbol);return b;
        }
        private void Demo()=>Toast(L("demoOnly"));
        private Label Badge(string text,bool coin=false)
        {
            // Isolate number pairs so 6/10 occupants and 22/41 scores retain their order in RTL.
            text=Regex.Replace(text,@"\d+\s*/\s*\d+",m=>"\u2066"+m.Value+"\u2069");
            var x=Label(text,"badge");if(coin)x.AddToClassList("coin");return x;
        }
        private void Heading(VisualElement target,string key)=>target.Add(Label(L(key),"heading"));
        private VisualElement Actions(VisualElement target) {var row=Box("actions");target.Add(row);return row;}
        private TextField Field(VisualElement target,string key,string value="",string id="")
        {
            target.Add(Label(L(key),"field-label"));var f=new TextField {value=value,name=id};BindInputDirection(f,id=="join-code");target.Add(f);return f;
        }
        private void PanelNote(VisualElement target,string key) => target.Add(Label(L(key),"legal"));
        private UiSymbol GameIcon(UiRoute game)=>game==UiRoute.Parchisi?UiSymbol.Dice:game==UiRoute.Draughts?UiSymbol.Draughts:game==UiRoute.Chess?UiSymbol.Chess:UiSymbol.Cards;

        private VisualElement Navigation()
        {
            var nav=Box("bottom-nav");
            nav.Add(new HomeDockSurface());
            var routes=new[]{UiRoute.Rooms,UiRoute.Messages,UiRoute.Home,UiRoute.Friends,UiRoute.Profile};
            var icons=new[]{UiSymbol.Rooms,UiSymbol.Chat,UiSymbol.Home,UiSymbol.Friends,UiSymbol.Profile};
            for(int i=0;i<routes.Length;i++)
            {
                var route=routes[i];var b=new Button(()=>Show(route)) {name="nav-"+route.ToString().ToLowerInvariant(),tooltip=L(route.ToString().ToLowerInvariant())};
                if(CurrentRoute==route)b.AddToClassList("active");
                if(route==UiRoute.Home)b.AddToClassList("nav-home");
                var icon=new SymbolElement(icons[i],route==UiRoute.Home?56:42);icon.AddToClassList("nav-icon");b.Add(icon);b.Add(Label(L(route.ToString().ToLowerInvariant()),"nav-label"));
                b.Add(Box("nav-indicator"));nav.Add(b);
            }
            return nav;
        }

        private void EnterRoom(UiRoute game,bool player) {var room=social.Rooms.Find(r=>r.Owner!="P1"&&r.Game==game)??social.Rooms[1];OpenPreviewRoom(room,()=>{hasSeat=player||social.Room.GameSeats?.SeatOf("P1")>=0;});}

        private void JoinByCode()
        {
            var sheet=Sheet("joinCode");sheet.AddToClassList("rooms-code-sheet");
            var input=Field(sheet,"roomCodeLabel","","join-code");input.maxLength=6;
            var sample=social.Rooms.Find(r=>!string.IsNullOrEmpty(r.PreviewJoinCode));
            if(sample!=null)sheet.Add(Label(L("previewCodeHint")+" "+sample.PreviewJoinCode,"rooms-code-hint"));
            var error=Label("","rooms-code-error");error.name="code-error";sheet.Add(error);
            void ShowCodeError(string key){error.text=L(key);ApplyTextFont(error,error.text);}
            input.RegisterValueChangedCallback(_=>error.text="");
            sheet.Add(ActionButton("joinCode",()=>
            {
                if(sheet.parent!=overlay)return;
                // Accept the two Arabic decimal forms as well as ASCII; display stays LTR.
                var digits=(input.value??"").Trim().ToCharArray();
                for(int i=0;i<digits.Length;i++)
                {
                    if(digits[i]>='\u0660'&&digits[i]<='\u0669')digits[i]=(char)('0'+digits[i]-'\u0660');
                    else if(digits[i]>='\u06f0'&&digits[i]<='\u06f9')digits[i]=(char)('0'+digits[i]-'\u06f0');
                }
                string code=new string(digits);
                if(!Regex.IsMatch(code,@"^[0-9]{6}$")){ShowCodeError("invalidCode");return;}
                var room=social.Rooms.Find(r=>r.PreviewJoinCode==code);
                if(room==null){ShowCodeError("unknownPreviewCode");return;}
                if(!CanEnterRoomSession(room)){ShowCodeError(RoomEntryFailure(room));return;}
                OpenPreviewRoom(room);
            },"primary","confirm-code"));
            PanelNote(sheet,"previewSession");
        }

        private void CreateRoom(VisualElement page)
        {
            var nameField=Field(page,"roomName",roomName,"room-name");nameField.maxLength=32;nameField.RegisterValueChangedCallback(e=>roomName=e.newValue);
            Heading(page,"roomType");var privacy=Box("chips");
            privacy.Add(ActionButton("roomOpen",()=>{privateRoom=false;Show(CurrentRoute);},!privateRoom?"selected":"","privacy-public"));
            privacy.Add(ActionButton("roomClosed",()=>{privateRoom=true;Show(CurrentRoute);},privateRoom?"selected":"","privacy-private"));page.Add(privacy);
            if(privateRoom) page.Add(Label(L("roomPrivacyPreview"),"panel"));
            Heading(page,"games");var choices=Box("chips");foreach(var route in Games) {var g=route;choices.Add(Button(L(GameKey(g)),()=>{SelectedGame=g;Show(CurrentRoute);},SelectedGame==g?"selected":"","create-game-"+GameKey(g)));}page.Add(choices);
            Heading(page,"entry");var entries=Box("chips");foreach(int amount in new[]{100,500,2000}) {int value=amount;entries.Add(Button(amount.ToString(),()=>{entry=value;Show(CurrentRoute);},entry==amount?"selected":"","entry-"+amount));}page.Add(entries);
            page.Add(Label(L("capacity"),"panel"));page.Add(ActionButton(social.HasOwnRoom?"saveRoom":"create",()=>{social.HasOwnRoom=true;social.Rooms[0].Name=roomName.Trim();if(!HasRunningRoomMatch(social.Rooms[0]))social.Rooms[0].Game=SelectedGame;social.Rooms[0].TrySetClosed(LocalRoomPerson,privateRoom,ModerationNow);OpenPreviewRoom(social.Rooms[0]);},"primary","create-confirm"));PanelNote(page,"previewSession");
        }

        private VisualElement Seat(string id,string caption,bool self=false)
        {
            var row=Box("seat");var avatar=Button(id,()=>MemberSheet(id),"avatar","person-"+id);if(self)avatar.AddToClassList("self");row.Add(avatar);
            var copy=Box("seat-copy");copy.Add(Label(caption));copy.Add(Label(L("sample"),"sub"));row.Add(copy);return row;
        }

        private void LiveRoom(VisualElement page)
        {
            var summary=Box("scorebar");summary.Add(Badge(privateRoom?L("private"):L("public")));summary.Add(Badge("6 / 10"));page.Add(summary);
            page.Add(Label(L(GameKey(SelectedGame)),"heading"));
            var mat=Box("table-mat");mat.Add(Seat("P2",L("opponent")));mat.Add(new SymbolElement(GameIcon(SelectedGame),64));
            mat.Add(Seat("P1",hasSeat?L("you"):L("watch"),true));
            if(!hasSeat)mat.Add(ActionButton("seat",()=>{hasSeat=true;Show(CurrentRoute);},"primary","room-take-seat"));page.Add(mat);
            Heading(page,"audience");var audience=Box("audience-strip");for(int i=3;i<=6;i++){string id="P"+i;var b=Button(id,()=>MemberSheet(id),"avatar");b.AddToClassList("audience");audience.Add(b);}page.Add(audience);
            var chat=Box("panel");Heading(chat,"chat");chat.Add(Label(L("sample"),"chat-line"));chat.Add(Label(L("roomSub"),"sub"));chat.Add(ActionButton("message",()=>OpenChat(false),"secondary","room-open-chat"));page.Add(chat);
            if(hasSeat||host) page.Add(ActionButton("start",()=>Show(SelectedGame),"primary wide-button","room-start"));
            page.Add(ActionButton("changeGame",()=>Show(UiRoute.CreateRoom),"secondary","room-change-game"));PanelNote(page,"capacity");
        }

        private void GameSetup(VisualElement page)
        {
            var hero=Box("hero");hero.Add(new SymbolElement(GameIcon(SelectedGame),50));hero.Add(Label(L(GameKey(SelectedGame)),"title"));hero.Add(Label(L("mode"),"sub"));page.Add(hero);
            page.Add(ActionButton("practice",()=>
            {
                var game=SelectedGame;OpenPreviewRoom(social.Rooms[0],()=>
                {
                    if(HasRunningRoomMatch(social.Room)){Toast(L("tableMatchRunning"));return;}
                    if(game==UiRoute.Ronda)NewRondaPractice(2);else SelectTableGame(game);
                });
            },"primary wide-button","setup-practice"));
            page.Add(ActionButton("matchmaking",()=>
            {
                var game=SelectedGame;var sheet=Sheet("matchmaking");sheet.Add(Label(L("demoOnly"),"sub"));
                sheet.Add(ActionButton("start",()=>OpenPreviewRoom(social.Rooms[0],()=>
                {
                    if(HasRunningRoomMatch(social.Room)){Toast(L("tableMatchRunning"));return;}
                    if(game==UiRoute.Ronda)NewRondaPractice(2);else SelectTableGame(game);
                }),"primary","preview-match"));
            },"secondary wide-button","setup-online"));
            page.Add(ActionButton("friendsMode",()=>Show(UiRoute.CreateRoom),"secondary wide-button","setup-friends"));
            page.Add(ActionButton("rules",()=>{var sheet=Sheet("rules");sheet.Add(Label(L(GameKey(SelectedGame)),"heading"));sheet.Add(Label(L("demoOnly"),"sub"));},"ghost wide-button","setup-rules"));PanelNote(page,"demoOnly");
        }

        private VisualElement Card(int rank,int suit=0,bool back=false,bool compact=false)
        {
            var card=new Button {name="card-"+rank+"-"+suit};card.AddToClassList("card");card.languageDirection=LanguageDirection.LTR;
            if(back)card.AddToClassList("back");if(compact)card.AddToClassList("compact");
            if(back)card.Add(Label("JF","rank"));
            else
            {
                var face=CardArtwork.Face(rank,suit);
                var art=new Image {image=face,scaleMode=ScaleMode.ScaleToFit,tintColor=Color.white,pickingMode=PickingMode.Ignore};
                art.AddToClassList("card-face");card.Add(art);card.AddToClassList("illustrated-card");
                card.tooltip=rank+" • "+L(new[]{"suitCoins","suitCups","suitSwords","suitClubs"}[suit]);
                card.clicked+=()=>card.ToggleInClassList("selected");
            }
            return card;
        }

        private VisualElement Hand(int[] ranks,bool back=false,bool compact=false)
        {
            var row=Box("card-row");row.languageDirection=LanguageDirection.LTR;for(int i=0;i<ranks.Length;i++)row.Add(Card(ranks[i],i%4,back,compact));return row;
        }

        private void CardGame(VisualElement page,UiRoute game)
        {
            page.Add(Seat("P2",L("opponent")));page.Add(Hand(new[]{1,1,1},true));
            var mat=Box("table-mat");mat.name="card-table";
            if(game==UiRoute.Ronda)
            {
                var scores=Box("scorebar");scores.Add(Badge(L("you")+" 22 / 41"));scores.Add(Badge(L("opponent")+" 18 / 41"));page.Add(scores);
                mat.Add(Hand(new[]{6,7,10,12}));mat.Add(Label(L("rondaHint"),"hint"));mat.Add(Label("6 : (6, 7, 10)","formula"));page.Add(mat);page.Add(Hand(new[]{6,3,11}));page.Add(ActionButton("confirm",Demo,"primary","game-confirm"));
            }
            else if(game==UiRoute.Hez2)
            {
                mat.Add(Label(L("debt"),"heading"));var piles=Box("card-row");piles.Add(Card(0,0,true));piles.Add(Card(2,2));mat.Add(piles);
                mat.Add(ActionButton("suit",SuitSheet,"secondary","hez-suit"));page.Add(mat);page.Add(Hand(new[]{2,7,5,11}));
                var row=Actions(page);row.Add(ActionButton("drawFour",Demo,"secondary","hez-draw"));row.Add(ActionButton("replyTwo",Demo,"primary","hez-reply"));
            }
            else if(game==UiRoute.Quinza)
            {
                mat.Add(Hand(new[]{6,4,12,2}));mat.Add(Label("5 + 6 + 4 = 15","formula"));mat.Add(Label(L("quinzaNote"),"sub"));page.Add(mat);page.Add(Hand(new[]{5,3,11}));page.Add(ActionButton("sum",Demo,"primary","game-confirm"));
            }
            else
            {
                mat.Add(Seat("P3",L("partner")));mat.Add(Seat("P4",L("opponent")));mat.Add(Label(L("bid")+" • 100","heading"));var bids=Box("chips");
                foreach(int amount in new[]{110,120,130}) {int value=amount;bids.Add(Button(value.ToString(),()=>Toast(L("bid")+" "+value+" • "+L("sample")),"secondary","bid-"+value));}
                bids.Add(ActionButton("pass",Demo,"","bid-pass"));mat.Add(bids);mat.Add(Label(L("trump"),"sub"));page.Add(mat);
                var score=Box("scorebar");score.Add(Badge(L("ourTeam")+" 240"));score.Add(Badge("600"));score.Add(Badge(L("theirTeam")+" 180"));page.Add(score);
                page.Add(Hand(new[]{1,2,3,4,5,6,7,10,11,12},false,true));
            }
            page.Add(Label(L("yourTurn")+" • "+L("sample"),"hint"));
            page.Add(ActionButton("result",()=>Show(UiRoute.Result),"ghost small","preview-result"));
        }

        private void BoardGame(VisualElement page,UiRoute game)
        {
            page.Add(Seat("P2",L("opponent")+" • 10:00"));
            var frame=Box("board-frame");frame.Add(new BoardElement(game==UiRoute.Parchisi?BoardKind.Parchisi:game==UiRoute.Chess?BoardKind.Chess:BoardKind.Draughts));page.Add(frame);
            page.Add(Seat("P1",L("you")+" • 10:00",true));
            if(game==UiRoute.Parchisi)
            {
                page.Add(Label(L("boardDraft"),"hint"));var dice=Box("chips");dice.Add(Button("3",Demo,"secondary"));dice.Add(Button("2",Demo,"secondary"));dice.Add(ActionButton("roll",Demo,"primary","parchisi-roll"));page.Add(dice);
            }
            else
            {
                page.Add(Label(game==UiRoute.Draughts?"10 × 10 • "+L("pickPiece"):"8 × 8 • "+L("pickPiece"),"hint"));
                var row=Actions(page);row.Add(ActionButton("draw",()=>ConfirmPreview("draw"),"secondary","game-draw"));row.Add(ActionButton("resign",()=>ConfirmPreview("resign"),"secondary","game-resign"));
            }
            page.Add(ActionButton("result",()=>Show(UiRoute.Result),"ghost small","preview-result"));
        }

        private void Result(VisualElement page)
        {
            var trophy=new SymbolElement(UiSymbol.Trophy,68);trophy.style.alignSelf=Align.Center;page.Add(trophy);
            page.Add(Label(L("victory"),"result-title"));page.Add(Label(L(GameKey(SelectedGame)),"hint"));
            string score=SelectedGame==UiRoute.Ronda?"41 — 32":SelectedGame==UiRoute.Quinza?"58 — 42":SelectedGame==UiRoute.Touti?"600 — 420":SelectedGame==UiRoute.Parchisi?"4 — 2":SelectedGame==UiRoute.Hez2?"0 — 3":"1 — 0";
            page.Add(Label(score,"result-score"));
            var panel=Box("panel");Stat(panel,"entry","100");Stat(panel,"prize","190");Stat(panel,"net","+90");panel.Add(Label(L("sample"),"legal"));page.Add(panel);
            page.Add(ActionButton("replay",()=>Show(SelectedGame),"primary wide-button","result-replay"));page.Add(ActionButton("stay",()=>Show(UiRoute.LiveRoom),"secondary wide-button","result-stay"));page.Add(ActionButton("changeGame",()=>Show(UiRoute.CreateRoom),"ghost wide-button","result-change"));
        }
        private void Stat(VisualElement panel,string key,string value) {var row=Box("stat");row.Add(Label(L(key)));var v=Label(value,"gold");v.languageDirection=LanguageDirection.LTR;row.Add(v);panel.Add(row);}

        private void Shop(VisualElement page)
        {
            page.Add(Label(L("shopNote"),"panel"));Heading(page,"coins");var grid=Box("grid");
            foreach(int amount in new[]{10000,50000,150000}) {var b=Button(amount.ToString(),Demo,"game-tile");b.Add(new SymbolElement(UiSymbol.Coin,35));b.Add(Label(L("sample"),"sub"));grid.Add(b);}page.Add(grid);
            Heading(page,"cosmetics");foreach(var item in new[]{"cards","dice","profile"}) {var p=Box("panel");p.Add(new SymbolElement(item=="cards"?UiSymbol.Cards:item=="dice"?UiSymbol.Dice:UiSymbol.Profile,40));p.Add(Label(L("sample"),"sub"));p.Add(ActionButton("confirm",Demo,"secondary"));page.Add(p);}
        }
        private void Settings(VisualElement page)
        {
            Heading(page,"language");var choices=Box("chips");
            var names=new[]{"الدارجة","Français","English"};for(int i=0;i<3;i++) {var lang=(UiLanguage)i;choices.Add(Button(names[i],()=>SetLanguage(lang),Language==lang?"selected":"","language-"+lang));}page.Add(choices);
            var row=Box("setting-row");row.Add(Label(L("sound")));row.Add(Button(sounds?"ON":"OFF",()=>{sounds=!sounds;Show(CurrentRoute);},"secondary","toggle-sounds"));page.Add(row);
            page.Add(ActionButton("disconnected",()=>{var s=Sheet("disconnected");s.Add(Label("00:60 • "+L("sample"),"heading"));s.Add(Label(L("demoOnly"),"sub"));},"secondary wide-button","preview-disconnect"));PanelNote(page,"demoOnly");
        }
        private void Ranking(VisualElement page)
        {
            var choices=Box("chips");foreach(var game in Games) {var g=game;choices.Add(Button(L(GameKey(g)),()=>{SelectedGame=g;Show(CurrentRoute);},SelectedGame==g?"selected":""));}page.Add(choices);
            page.Add(Label(L("rankingEmpty"),"panel"));PanelNote(page,"demoOnly");
        }
        private void Rewards(VisualElement page)
        {
            foreach(var key in new[]{"daily","optionalAd"}) {var panel=Box("panel");Heading(panel,key);panel.Add(Badge(key=="daily"?"100":"50",true));panel.Add(ActionButton("confirm",Demo,"secondary"));page.Add(panel);}PanelNote(page,"demoOnly");
        }

        private VisualElement ChatBar()
        {
            var row=Box("chatbar");row.Add(ActionButton("voice",()=>{var s=Sheet("voice");s.Add(Label(L("muted"),"hint"));s.Add(ActionButton("requestMic",()=>{micRequested=!micRequested;Toast(L("demoOnly"));},"secondary","mic-request"));},"","chatbar-voice"));
            row.Add(ActionButton("chat",()=>OpenChat(false),"","chatbar-chat"));row.Add(ActionButton("members",MembersSheet,"","chatbar-members"));return row;
        }
        private VisualElement Sheet(string title)
        {
            rondaDragCancel?.Invoke();rondaComputerTimer?.Pause();
            overlay?.RemoveFromHierarchy();overlay=Box("overlay");overlay.name="active-overlay";
            var layer=overlay;var sheet=Box("sheet");sheet.name="active-sheet";
            if(CurrentRoute==UiRoute.LiveRoom||IsGame(CurrentRoute))
            {
                sheet.AddToClassList("room-drawer");
                var grip=Box("room-drawer-grip");grip.name="room-drawer-grip";
                var bar=Box("room-drawer-bar");bar.pickingMode=PickingMode.Ignore;grip.Add(bar);sheet.Add(grip);
                sheet.Add(Label(L(title),"heading"));layer.Add(sheet);app.Add(layer);
                ConfigureRoomDrawer(layer,sheet,grip);
                if(title!="profile"&&title!="roomMicSettings"&&title!="roomMicInviteTitle")DecorateSharedRoomDrawer(sheet,title);
            }
            else
            {
                sheet.AddToClassList("app-drawer");
                var grip=Box("app-drawer-grip");grip.name="app-drawer-grip";
                string crest=title=="dailyTasks"||title=="events"?"royal":title=="joinCode"?"cards":"settings";
                grip.Add(ProfileArtImage("crest-"+crest,"app-drawer-crest"));sheet.Add(grip);
                sheet.Add(Label(L(title),"heading"));
                sheet.Add(ActionButton("close",()=>RequestRoomDrawerClose(layer),"ghost small","sheet-close"));layer.Add(sheet);app.Add(layer);
                ConfigureRoomDrawer(layer,sheet,grip);
            }
            return sheet;
        }
        private void CloseSheet(VisualElement layer)
        {
            if(overlay!=layer)return;
            layer.RemoveFromHierarchy();overlay=null;
            ResumeRoomUiAfterPause();
        }
        // A short, restartable opacity feedback effect. Detach cancels it; only
        // the affected visual element animates, never the room layout or model.
        private sealed class RoomFadeState { public IVisualElementScheduledItem Motion; }
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<VisualElement,RoomFadeState> RoomFades=new System.Runtime.CompilerServices.ConditionalWeakTable<VisualElement,RoomFadeState>();
        private static void FadeRoomElement(VisualElement element,float from,float seconds)
        {
            if(!RoomFades.TryGetValue(element,out var state))
            {
                state=new RoomFadeState();RoomFades.Add(element,state);
                element.RegisterCallback<DetachFromPanelEvent>(_=>{state.Motion?.Pause();state.Motion=null;element.style.opacity=1f;});
            }
            state.Motion?.Pause();state.Motion=null;
            if(element.panel==null){element.style.opacity=1f;return;}
            element.style.opacity=from;double began=Time.realtimeSinceStartupAsDouble;
            state.Motion=element.schedule.Execute(()=>
            {
                float t=Mathf.Clamp01((float)((Time.realtimeSinceStartupAsDouble-began)/seconds));
                element.style.opacity=Mathf.Lerp(from,1f,1f-(1f-t)*(1f-t));
                if(t>=1f){state.Motion?.Pause();state.Motion=null;}
            }).Every(16);
        }
        private void RequestRoomDrawerClose(VisualElement layer)
        {
            if(layer!=overlay)return;
            if(roomDrawerLayer==layer&&roomDrawerDismiss!=null)roomDrawerDismiss();else CloseSheet(layer);
        }
        private void ConfigureRoomDrawer(VisualElement layer,VisualElement sheet,VisualElement grip)
        {
            // Animate the transform, not layout, so content measurement and scroll stay stable.
            IVisualElementScheduledItem motion=null;float offset=100f;bool closing=false;
            int pointer=-1;float startY=0,dragOrigin=0;
            void Position(float percent)
            {
                offset=percent;sheet.style.translate=new Translate(0,Length.Percent(percent),0);
                layer.style.opacity=1f-percent/100f;
            }
            void Animate(float target,float duration,Action done=null)
            {
                motion?.Pause();float origin=offset;double began=Time.realtimeSinceStartupAsDouble;
                motion=sheet.schedule.Execute(()=>
                {
                    if(overlay!=layer){motion?.Pause();return;}
                    float t=Mathf.Clamp01((float)((Time.realtimeSinceStartupAsDouble-began)/duration));
                    float ease=1f-Mathf.Pow(1f-t,3f);Position(Mathf.Lerp(origin,target,ease));
                    if(t>=1f){motion?.Pause();done?.Invoke();}
                }).Every(16);
            }
            void Dismiss()
            {
                if(closing||overlay!=layer)return;closing=true;
                if(pointer>=0){int id=pointer;pointer=-1;if(grip.HasPointerCapture(id))grip.ReleasePointer(id);}
                sheet.SetEnabled(false);Animate(100f,RoomDrawerCloseSeconds,()=>CloseSheet(layer));
            }
            roomDrawerLayer=layer;roomDrawerDismiss=Dismiss;
            Position(100f);sheet.schedule.Execute(()=>{if(!closing&&pointer<0&&overlay==layer)Animate(0f,RoomDrawerOpenSeconds);});
            layer.RegisterCallback<ClickEvent>(e=>{if(e.target==layer){e.StopImmediatePropagation();Dismiss();}});
            layer.RegisterCallback<NavigationCancelEvent>(e=>{e.StopImmediatePropagation();Dismiss();});
            grip.RegisterCallback<PointerDownEvent>(e=>
            {
                if(closing||pointer>=0||e.button!=0)return;
                motion?.Pause();pointer=e.pointerId;startY=e.position.y;dragOrigin=offset;
                grip.CapturePointer(pointer);e.StopImmediatePropagation();
            });
            grip.RegisterCallback<PointerMoveEvent>(e=>
            {
                if(e.pointerId!=pointer)return;
                float height=Mathf.Max(1f,sheet.resolvedStyle.height);
                Position(Mathf.Clamp(dragOrigin+100f*(e.position.y-startY)/height,0f,100f));e.StopImmediatePropagation();
            });
            grip.RegisterCallback<PointerUpEvent>(e=>
            {
                if(e.pointerId!=pointer)return;
                float delta=e.position.y-startY;int id=pointer;pointer=-1;grip.ReleasePointer(id);e.StopImmediatePropagation();
                if(delta>=Mathf.Min(80f,sheet.resolvedStyle.height*.27f))Dismiss();else Animate(0f,RoomDrawerCloseSeconds);
            });
            void CancelDrag(int id)
            {
                if(pointer!=id)return;pointer=-1;if(grip.HasPointerCapture(id))grip.ReleasePointer(id);
                if(!closing&&overlay==layer)Animate(0f,RoomDrawerCloseSeconds);
            }
            grip.RegisterCallback<PointerCancelEvent>(e=>CancelDrag(e.pointerId));
            grip.RegisterCallback<PointerCaptureOutEvent>(e=>CancelDrag(e.pointerId));
            sheet.RegisterCallback<DetachFromPanelEvent>(e=>{motion?.Pause();if(roomDrawerLayer==layer){roomDrawerLayer=null;roomDrawerDismiss=null;}});
        }
        private void MembersSheet() {var s=Sheet("members");for(int i=1;i<=6;i++) s.Add(Seat("P"+i,i<=2?L("seat"):L("audience"),i==1));PanelNote(s,"sample");}
        private void MemberSheet(string id)
        {
            if(id=="P1"){Show(UiRoute.Profile);return;}
            if(!social.People.ContainsKey(id))return;
            social.Person=id;
            var s=Sheet("profile");s.Add(Label(id,"heading"));
            s.Add(ActionButton("viewProfile",()=>Show(UiRoute.PersonProfile),"secondary","person-view-profile"));
            s.Add(ActionButton("privateText",()=>OpenConversation(id),"primary","person-private-chat"));
            if(social.Room.Authority.CanGrant("P1",id,Jalsa.Rules.Sessions.RoomRank.Member))s.Add(ActionButton("inviteMember",()=>{SendRoleInvite(social.Room,id,Jalsa.Rules.Sessions.RoomRank.Member);},"secondary","person-invite-member"));
            PanelNote(s,"previewSession");
        }
        private void OpenChat(bool isPrivate)
        {
            if(isPrivate){Show(UiRoute.Conversation);return;}
            var s=Sheet(isPrivate?"privateText":"chat");s.Add(Label(L("sample"),"chat-line"));var field=Field(s,"message","","chat-input");field.maxLength=300;
            s.Add(ActionButton("send",()=>{if(!string.IsNullOrWhiteSpace(field.value))Toast(L("demoOnly"));},"primary","chat-send"));PanelNote(s,"demoOnly");
        }
        private void SuitSheet()
        {
            var s=Sheet("suit");var row=Box("chips");for(int i=0;i<4;i++) {var icon=new[]{UiSymbol.Coin,UiSymbol.Cup,UiSymbol.Sword,UiSymbol.Club}[i];var b=IconButton(icon,()=>{overlay?.RemoveFromHierarchy();overlay=null;Demo();},"choose-suit-"+i);row.Add(b);}s.Add(row);
        }
        private void ConfirmPreview(string key) {var s=Sheet(key);s.Add(Label(L("demoOnly"),"sub"));s.Add(ActionButton("confirm",Demo,"primary","confirm-preview"));}
        public void Toast(string text)
        {
            toastTimer?.Pause();toast?.RemoveFromHierarchy();toast=Label(text,"toast");toast.name="preview-toast";app.Add(toast);
            toastTimer=toast.schedule.Execute(()=>{toast?.RemoveFromHierarchy();toast=null;}).StartingIn(3000);
        }
    }
}
