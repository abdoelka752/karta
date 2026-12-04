using System.Linq;
using Jalsa.Rules.Sessions;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    // In-editor renderer evidence. Never runs in a shipped player.
    public sealed partial class UiReviewCapture : MonoBehaviour
    {
#if UNITY_EDITOR
        [System.Serializable] private sealed class FrameEvidence
        {
            public string route,language,file,variant;
            public int width,height,buttons;
            public float contentWidth,contentHeight,tableHeight,stageHeight,chatHeight,minCommunityCardHeight;
            public int horizontalOverflow;
            public bool footerVisible;
            public int blankHomeBanners,blankRoomCovers;
        }
        [System.Serializable] private sealed class Report
        {
            public string scope="Native UI Toolkit captures and local Ronda practice checks; not device, audio, auth, commerce or networking validation";
            public string status="RUNNING",phase="captures";
            [System.NonSerialized] public string directory;
            public string unityVersion;
            public string theme="Unified social material / artwork catalog 10.6";
            public string cardArtwork="redrawn-v1";
            public string rondaTable="app-unified-v10.6";
            public string roomStyle="garden-line-v1 / compact-management-v4";
            public System.Collections.Generic.List<FrameEvidence> frames=new System.Collections.Generic.List<FrameEvidence>();
            public System.Collections.Generic.List<string> checks=new System.Collections.Generic.List<string>();
            public System.Collections.Generic.List<string> errors=new System.Collections.Generic.List<string>();
        }
        private bool reviewing;
        private bool priorBackground;
        private Application.LogCallback reviewLog;
        private Report currentReport;
        private string currentOutput;
        private PanelSettings reviewPanel;
        private PanelScaleMode productionScaleMode;
        private float productionScale;
        private void OnDisable()
        {
            if(!reviewing)return;
            if(currentReport!=null&&currentReport.status=="RUNNING")
            { currentReport.status="INTERRUPTED";currentReport.errors.Add("Review interrupted before completion."); }
            if(currentReport!=null&&currentOutput!=null)System.IO.File.WriteAllText(System.IO.Path.Combine(currentOutput,"unity-ui-review.json"),JsonUtility.ToJson(currentReport,true));
            FinishReview();
        }
        private void FinishReview()
        {
            if(reviewLog!=null)Application.logMessageReceived-=reviewLog;reviewLog=null;
            if(reviewPanel!=null){reviewPanel.targetTexture=null;reviewPanel.scaleMode=productionScaleMode;reviewPanel.scale=productionScale;}
            var instance=GetComponent<JalsaApp>();if(instance!=null)instance.UseReviewArtworkOnly=false;
            Application.runInBackground=priorBackground;reviewing=false;
        }
        private void Update()
        {
            if(Application.isPlaying&&!reviewing&&System.IO.File.Exists(System.IO.Path.Combine(Application.dataPath,"../Temp/JalsaUIReview.request")))StartCoroutine(Start());
        }
        private System.Collections.IEnumerator Start()
        {
            string request=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../Temp/JalsaUIReview.request"));
            if(!Application.isPlaying||reviewing||!System.IO.File.Exists(request))yield break;
            reviewing=true;
            priorBackground=Application.runInBackground;Application.runInBackground=true;
            UnityEditor.EditorApplication.isPaused=false;
            Debug.Log("JALSA_UI_REVIEW_STARTED: background="+Application.runInBackground+", batch="+Application.isBatchMode);
            string reviewMode=System.IO.File.ReadAllText(request).Trim();
            bool profileOnly=reviewMode=="profile"||reviewMode=="profile-edge"||reviewMode=="profile-more"||reviewMode=="profile-edit"||reviewMode=="profile-perf"||reviewMode=="rooms-list"||reviewMode=="rooms-code",artOnly=reviewMode=="art";
            System.IO.File.Delete(request);
            // Each run gets its own evidence directory; do not overwrite the historical baseline.
            string output=System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath,"../../../planning/ui-evidence-runs/"+System.DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff")));System.IO.Directory.CreateDirectory(output);
            Debug.Log("JALSA_UI_REVIEW_OUTPUT: "+output);
            var app=GetComponent<JalsaApp>();var panel=GetComponent<UnityEngine.UIElements.UIDocument>().panelSettings;
            app.UseReviewArtworkOnly=true;
            reviewPanel=panel;productionScaleMode=panel.scaleMode;productionScale=panel.scale;
            app.PauseRondaComputerForReview=true;app.ResetRondaPracticeForReview();
            var report=new Report {unityVersion=Application.unityVersion};currentReport=report;currentOutput=output;report.directory=output;
            System.IO.File.WriteAllText(System.IO.Path.Combine(output,"unity-ui-review.json"),JsonUtility.ToJson(report,true));
            reviewLog=(condition,trace,type)=>
            {
                if(type!=LogType.Exception&&type!=LogType.Error&&!condition.Contains("Layout update is struggling"))return;
                report.errors.Add(condition);report.status="FAIL";
                System.IO.File.WriteAllText(System.IO.Path.Combine(output,"unity-ui-review.json"),JsonUtility.ToJson(report,true));
            };
            Application.logMessageReceived+=reviewLog;
            if(profileOnly||artOnly)
            {
                if(artOnly)yield return OriginalProfileArtReview(app,panel,report,output);
                else if(reviewMode=="rooms-code")yield return RoomsCodeReview(app,panel,report,output);
                else if(reviewMode=="rooms-list")yield return RoomsDirectoryReview(app,panel,report,output);
                else if(reviewMode=="profile-perf")yield return FullProfilePerformanceReview(app,panel,report,output);
                else if(reviewMode=="profile-edit")yield return FullProfileEditFeedbackReview(app,panel,report,output);
                else if(reviewMode=="profile-more")yield return FullProfileMoreReview(app,panel,report,output);
                else yield return FullProfileReview(app,panel,report,output,reviewMode=="profile-edge");
                report.status=report.errors.Count==0?"PASS":"FAIL";report.phase="complete";
                System.IO.File.WriteAllText(System.IO.Path.Combine(output,"unity-ui-review.json"),JsonUtility.ToJson(report,true));
                app.ResetSocialPreview();app.Show(UiRoute.Home);FinishReview();
                Debug.Log("JALSA_PROFILE_REVIEW_DONE: "+report.status+" "+output);yield break;
            }
            yield return ArtworkCatalogChecks(app,report);
            var targets=(UiRoute[])System.Enum.GetValues(typeof(UiRoute));
            foreach(var route in targets) yield return Capture(app,panel,report,output,route,UiLanguage.Darija,390,844);
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})
                foreach(var route in targets)
                {
                    if(JalsaApp.IsGame(route)||route==UiRoute.LiveRoom)continue;
                    if(lang!=UiLanguage.Darija)yield return Capture(app,panel,report,output,route,lang,390,844,"Unified");
                    yield return Capture(app,panel,report,output,route,lang,360,740,"UnifiedShort");
                    yield return Capture(app,panel,report,output,route,lang,430,932,"UnifiedWide");
                }

            foreach(var lang in new[]{UiLanguage.French,UiLanguage.English})
                foreach(var route in new[]{UiRoute.Home,UiRoute.Rooms,UiRoute.LiveRoom,UiRoute.Chess,UiRoute.Profile,UiRoute.Messages,UiRoute.Requests})
                    yield return Capture(app,panel,report,output,route,lang,390,844);
            foreach(var width in new[]{360,430})
                foreach(var route in new[]{UiRoute.Home,UiRoute.LiveRoom,UiRoute.Touti,UiRoute.Draughts,UiRoute.Profile,UiRoute.Rooms,UiRoute.Messages,UiRoute.Requests,UiRoute.Conversation})
                    yield return Capture(app,panel,report,output,route,UiLanguage.Darija,width,width==360?780:932);
            foreach(var lang in new[]{UiLanguage.French,UiLanguage.English})yield return Capture(app,panel,report,output,UiRoute.Ronda,lang,390,844);
            foreach(var lang in new[]{UiLanguage.French,UiLanguage.English})foreach(var route in new[]{UiRoute.Hez2,UiRoute.Quinza,UiRoute.Touti,UiRoute.Parchisi,UiRoute.Draughts})yield return Capture(app,panel,report,output,route,lang,390,844);
            foreach(var width in new[]{360,430})yield return Capture(app,panel,report,output,UiRoute.Ronda,UiLanguage.Darija,width,width==360?780:932);
            foreach(var variant in new[]{"Selected","Crowded","RoundEnd"})yield return Capture(app,panel,report,output,UiRoute.Ronda,UiLanguage.Darija,390,844,variant);
            foreach(var width in new[]{360,390,430})yield return Capture(app,panel,report,output,UiRoute.Ronda,UiLanguage.Darija,width,width==360?780:width==430?932:844,"FourPlayers");
            foreach(var lang in new[]{UiLanguage.French,UiLanguage.English})yield return Capture(app,panel,report,output,UiRoute.Ronda,lang,390,844,"FourPlayers");
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})yield return Capture(app,panel,report,output,UiRoute.Ronda,lang,390,844,"ComposerDraft");
            yield return Capture(app,panel,report,output,UiRoute.Ronda,UiLanguage.Darija,360,780,"ComposerDraft");
            yield return Capture(app,panel,report,output,UiRoute.Ronda,UiLanguage.Darija,390,844,"ChatPreview");
            foreach(var variant in new[]{"LobbyFour","GameInvite","GameInviteReply","MicInviteReply","ReplacementQueued","DragHold","Observing"})yield return Capture(app,panel,report,output,UiRoute.Ronda,UiLanguage.Darija,390,844,variant);
            foreach(var lang in new[]{UiLanguage.French,UiLanguage.English})yield return Capture(app,panel,report,output,UiRoute.Ronda,lang,390,844,"LobbyFour");
            foreach(var width in new[]{360,430})yield return Capture(app,panel,report,output,UiRoute.Ronda,UiLanguage.Darija,width,width==360?780:932,"LobbyFour");
            foreach(var variant in new[]{"TableTwo","TableThree","TableFour","TableModes","TableReady","TableTeams","TableIndividuals"})yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,390,844,variant);
            yield return Capture(app,panel,report,output,UiRoute.Ronda,UiLanguage.Darija,390,844,"TableRondaSeatOne");
            foreach(var lang in new[]{UiLanguage.French,UiLanguage.English})foreach(var variant in new[]{"TableModes","TableThree"})yield return Capture(app,panel,report,output,UiRoute.LiveRoom,lang,390,844,variant);
            foreach(var width in new[]{360,430})foreach(var variant in new[]{"TableModes","TableFour"})yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,width,width==360?780:932,variant);
            // These are actual logical panel widths, plus a shorter portrait aspect.
            foreach(var width in new[]{360,430})foreach(var route in new[]{UiRoute.Hez2,UiRoute.Quinza,UiRoute.Parchisi,UiRoute.Chess})
                yield return Capture(app,panel,report,output,route,UiLanguage.Darija,width,width==360?780:932);
            foreach(var route in new[]{UiRoute.LiveRoom,UiRoute.Ronda,UiRoute.Hez2,UiRoute.Quinza,UiRoute.Touti,UiRoute.Parchisi,UiRoute.Draughts,UiRoute.Chess})
                yield return Capture(app,panel,report,output,route,UiLanguage.Darija,360,640,route==UiRoute.Ronda?"FourPlayersShort":"Short");
            foreach(var lang in new[]{UiLanguage.French,UiLanguage.English})foreach(var route in new[]{UiRoute.LiveRoom,UiRoute.Ronda})
                yield return Capture(app,panel,report,output,route,lang,360,640,"Short");
            yield return Capture(app,panel,report,output,UiRoute.Ronda,UiLanguage.Darija,360,640,"CrowdedShort");
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,360,640,"TableTeams");
            // Approved portrait review sizes; existing 640px stress cases remain.
            foreach(int height in new[]{740,800})
            {
                foreach(var route in new[]{UiRoute.LiveRoom,UiRoute.Ronda,UiRoute.Hez2,UiRoute.Quinza,UiRoute.Touti,UiRoute.Parchisi,UiRoute.Draughts,UiRoute.Chess})
                    yield return Capture(app,panel,report,output,route,UiLanguage.Darija,360,height,"Review"+height);
                foreach(var lang in new[]{UiLanguage.French,UiLanguage.English})
                {
                    yield return Capture(app,panel,report,output,UiRoute.LiveRoom,lang,360,height,"Review"+height);
                    yield return Capture(app,panel,report,output,UiRoute.Ronda,lang,360,height,"FourPlayersReview"+height);
                }
            }
            foreach(var lang in new[]{UiLanguage.French,UiLanguage.English})yield return Capture(app,panel,report,output,UiRoute.LiveRoom,lang,430,932,"Review932");
            var audienceBefore=app.Preview.Room.AudienceIds.ToArray();app.Preview.Room.AudienceIds.Clear();
            for(int i=0;i<14;i++)app.Preview.Room.AudienceIds.Add("preview-viewer-"+i);
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,360,780,"AudienceOverflow");
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,390,844,"AudienceList");
            app.Preview.Room.AudienceIds.Clear();app.Preview.Room.AudienceIds.AddRange(audienceBefore);
            app.Preview.Person="P4";
            yield return Capture(app,panel,report,output,UiRoute.Conversation,UiLanguage.Darija,390,844,"Locked");
            app.Preview.RoomTab="followed";
            yield return Capture(app,panel,report,output,UiRoute.Rooms,UiLanguage.Darija,390,844,"Following");
            app.Preview.RoomTab="joined";
            yield return Capture(app,panel,report,output,UiRoute.Rooms,UiLanguage.Darija,390,844,"Joined");
            app.Preview.RoomTab="recents";
            yield return Capture(app,panel,report,output,UiRoute.Rooms,UiLanguage.Darija,390,844,"Recents");
            app.Preview.MessageFilter="unread";
            yield return Capture(app,panel,report,output,UiRoute.Messages,UiLanguage.Darija,390,844,"Unread");
            app.Preview.MessageFilter="allMessages";app.Preview.HasOwnRoom=false;app.Preview.RoomTab="followed";
            yield return Capture(app,panel,report,output,UiRoute.Rooms,UiLanguage.Darija,390,844,"NoOwnRoom");
            app.Preview.HasOwnRoom=true;
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,390,844,"MessagesSheet");
            yield return Capture(app,panel,report,output,UiRoute.Home,UiLanguage.Darija,390,844,"DailyTasks");
            yield return Capture(app,panel,report,output,UiRoute.Home,UiLanguage.Darija,390,844,"Events");
            yield return Capture(app,panel,report,output,UiRoute.Home,UiLanguage.Darija,390,844,"EventParchisi");
            yield return Capture(app,panel,report,output,UiRoute.Home,UiLanguage.Darija,390,844,"EventFriends");
            yield return Capture(app,panel,report,output,UiRoute.Home,UiLanguage.Darija,390,844,"AdPreview");
            foreach(var lang in new[]{UiLanguage.French,UiLanguage.English})yield return Capture(app,panel,report,output,UiRoute.Home,lang,390,844,"EventParchisi");
            yield return Capture(app,panel,report,output,UiRoute.Profile,UiLanguage.Darija,390,844,"DailyTasks");
            app.Preview.ActiveRoom="own";
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,390,844,"RoomSettings");
            app.Preview.ActiveRoom="room-p2";
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,390,844,"RoomInfo");
            app.Preview.ActiveRoom="own";
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,390,844,"RoomTools");
            app.Preview.MutedRooms.Add("own");
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,390,844,"RoomToolsMuted");
            app.Preview.MutedRooms.Clear();
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,390,844,"RoomShare");
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,390,844,"RoomMusic");
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,360,780,"RoomTools");
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})
                foreach(var width in new[]{360,390,430})
                    yield return Capture(app,panel,report,output,UiRoute.LiveRoom,lang,width,width==360?640:width==430?932:844,"MicPicker");
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,390,844,"MicSettings");
            foreach(var lang in new[]{UiLanguage.French,UiLanguage.English})yield return Capture(app,panel,report,output,UiRoute.LiveRoom,lang,390,844,"RoomTools");
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})
                foreach(var width in new[]{360,390,430})yield return Capture(app,panel,report,output,UiRoute.LiveRoom,lang,width,width==360?780:width==430?932:844,"ParticipantCompact");
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,360,640,"ParticipantShort");
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,360,780,"ParticipantSelf");
            for(int tier=1;tier<=4;tier++)
                yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,390,844,"ParticipantTier"+tier);
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})yield return Capture(app,panel,report,output,UiRoute.LiveRoom,lang,360,640,"ParticipantActions");
            app.ResetSocialPreview();app.SetLanguage(UiLanguage.Darija);app.Show(UiRoute.Profile);yield return Submit(app,"profile-my-room");
            yield return Capture(app,panel,report,output,UiRoute.LiveRoom,UiLanguage.Darija,390,844,"ExitOptions");
            yield return Submit(app,"room-keep");
            yield return Capture(app,panel,report,output,UiRoute.Rooms,UiLanguage.Darija,390,844,"MiniRoom");
            yield return Capture(app,panel,report,output,UiRoute.Home,UiLanguage.Darija,390,844,"MiniRoom");
            yield return Capture(app,panel,report,output,UiRoute.Home,UiLanguage.Darija,360,780,"MiniRoom");
            yield return Capture(app,panel,report,output,UiRoute.Home,UiLanguage.Darija,430,932,"MiniRoom");
            yield return Capture(app,panel,report,output,UiRoute.Profile,UiLanguage.Darija,390,844,"MiniRoom");
            foreach(var lang in new[]{UiLanguage.French,UiLanguage.English})yield return Capture(app,panel,report,output,UiRoute.Home,lang,390,844,"MiniRoom");
            app.SetLanguage(UiLanguage.Darija);app.Show(UiRoute.Home);yield return null;yield return DragMini(app,new Vector2(-170,250));
            yield return Capture(app,panel,report,output,UiRoute.Home,UiLanguage.Darija,390,844,"MiniRoomMoved");
            report.phase="interactions";
            Debug.Log("JALSA_UI_REVIEW_INTERACTIONS_STARTED: screenshots finished; continuing interaction checks.");
            System.IO.File.WriteAllText(System.IO.Path.Combine(output,"unity-ui-review.json"),JsonUtility.ToJson(report,true));
            app.ResetSocialPreview();
            app.SetLanguage(UiLanguage.English);app.Show(UiRoute.Home);yield return null;
            yield return Submit(app,"nav-rooms");
            if(app.CurrentRoute==UiRoute.Rooms)report.checks.Add("PASS: native navigation-submit event opens Rooms");else report.errors.Add("Navigation event failed");
            yield return Submit(app,"rooms-code");
            if(app.View.Q<UnityEngine.UIElements.VisualElement>("active-sheet")!=null)report.checks.Add("PASS: join-code sheet opens");else report.errors.Add("Join sheet did not open");
            yield return Submit(app,"confirm-code");
            var error=app.View.Q<UnityEngine.UIElements.Label>("code-error");
            if(error!=null&&!string.IsNullOrEmpty(error.text))report.checks.Add("PASS: empty code is rejected");else report.errors.Add("Empty code validation failed");
            var field=app.View.Q<UnityEngine.UIElements.TextField>("join-code");if(field!=null)field.value="123456";
            yield return Submit(app,"confirm-code");
            if(app.CurrentRoute==UiRoute.LiveRoom)report.checks.Add("PASS: valid preview code opens local room");else report.errors.Add("Valid preview code failed");
            app.Show(UiRoute.Settings);yield return null;yield return Submit(app,"language-French");
            if(app.Language==UiLanguage.French)report.checks.Add("PASS: language control switches UI copy");else report.errors.Add("Language control failed");
            yield return SharedDrawerChecks(app,report);
            yield return SocialChecks(app,report);
            yield return CardArtworkChecks(app,report);
            yield return RondaPracticeChecks(app,report);
            yield return RoomLayoutChecks(app,report);
            yield return RoomChromeChecks(app,report);
            yield return RoomSeatAndDragChecks(app,report);
            yield return TableLobbyChecks(app,report);
            app.PauseRondaComputerForReview=false;
            app.ResetSocialPreview();app.SetLanguage(UiLanguage.Darija);app.Show(UiRoute.Home);panel.targetTexture=null;
            report.phase="complete";
            report.status=report.errors.Count==0?"PASS":"FAIL";
            System.IO.File.WriteAllText(System.IO.Path.Combine(output,"unity-ui-review.json"),JsonUtility.ToJson(report,true));
            Debug.Log("JALSA_UI_REVIEW_"+report.status+": "+report.frames.Count+" native renderer captures");
            FinishReview();
        }

        private static System.Collections.IEnumerator SharedDrawerChecks(JalsaApp app,Report report)
        {
            app.Show(UiRoute.Home);yield return Submit(app,"home-daily");
            yield return new WaitForSecondsRealtime(.28f);
            var sheet=app.View.Q("active-sheet");
            Check(report,sheet!=null&&sheet.ClassListContains("app-drawer")&&sheet.Q("app-drawer-grip")!=null,"Home tasks reuse shared drawer artwork and gesture handle");
            Check(report,sheet!=null&&sheet.worldBound.yMin>=0&&sheet.worldBound.yMax<=app.View.worldBound.yMax+1,"shared task drawer stays inside viewport after animation");
            yield return Submit(app,"sheet-close");yield return new WaitForSecondsRealtime(.24f);
            Check(report,app.View.Q("active-overlay")==null,"shared ordinary drawer closes through animated lifecycle");
            app.Show(UiRoute.Rooms);yield return null;
            var unified=app.View.styleSheets.Contains(Resources.Load<StyleSheet>("JalsaUnifiedTheme"));
            Check(report,unified&&app.View.ClassListContains("unified-page"),"application routes attach shared visual system");
            app.Show(UiRoute.Profile);yield return null;
            Check(report,app.View.Q("room-tier-frame")!=null,"account reuses shared room portrait frame layers");
            app.Show(UiRoute.PersonProfile);yield return null;
            var originalFrame=app.View.Q<Image>("fp-original-frame");
            Check(report,originalFrame!=null&&originalFrame.image!=null&&app.View.Q("room-tier-frame")==null,"person profile uses new original profile art without Room decorative reuse");

        }

        private static System.Collections.IEnumerator ArtworkCatalogChecks(JalsaApp app,Report report)
        {
            var editorCatalogType=System.AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Jalsa.Family.Editor.UiArtworkEditor")).FirstOrDefault(t=>t!=null);
            editorCatalogType?.GetMethod("EnsureCatalog")?.Invoke(null,null);
            var catalog=UiArtwork.Catalog;
            Check(report,catalog!=null&&catalog.Entries.Count>=330,"shared artwork catalog includes existing assets");
            if(catalog==null)yield break;
            var keys=new[]{"JalsaReferenceV2/Icons/Trophy","JalsaReferenceV2/Buttons/PrimaryPurple","JalsaHomeV2/background","JalsaCards/RedrawnV1/00_coins_01"};
            var entries=keys.Select(k=>catalog.Entries.Find(e=>e.Key==k)).ToArray();
            if(entries.Any(e=>e==null)){Check(report,false,"artwork review keys exist");yield break;}
            var previous=entries.Select(e=>e.Replacement).ToArray();
            var editorType=System.AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("Jalsa.Family.Editor.UiArtworkEditor")).FirstOrDefault(t=>t!=null);
            var write=editorType?.GetMethod("WriteOverrides");
            Check(report,write!=null,"Unity artwork editor writer available");if(write==null)yield break;
            void Apply()
            {
                UnityEditor.EditorUtility.SetDirty(catalog);UnityEditor.AssetDatabase.SaveAssetIfDirty(catalog);
                write.Invoke(null,new object[]{catalog});app.RefreshArtworkPreview();
            }
            try
            {
                var coin=UiArtwork.Load<Texture2D>("JalsaReferenceV2/Icons/Coin");
                var cyan=UiArtwork.Load<Texture2D>("JalsaReferenceV2/Buttons/SecondaryCyan");
                var garden=UiArtwork.Load<Texture2D>("JalsaRoomV1/garden");
                var card=CardArtwork.Face(2,0);
                entries[0].Replacement=coin;entries[1].Replacement=cyan;entries[2].Replacement=garden;entries[3].Replacement=card;
                Apply();
                System.IO.File.Copy("Assets/JalsaFamily/Resources/JalsaArtworkOverrides.uss",System.IO.Path.Combine(report.directory,"artwork-probe.uss"),true);
                app.Show(UiRoute.Result);yield return null;yield return null;
                var trophy=app.View.Query<SymbolElement>().ToList().FirstOrDefault(x=>x.Symbol==UiSymbol.Trophy);
                Check(report,trophy?.Q<Image>()?.image==coin,"rendered trophy image uses shared replacement");
                var primary=app.View.Q<Button>("result-replay");
                Check(report,primary!=null&&primary.resolvedStyle.backgroundImage.texture==cyan,"rendered USS action uses shared replacement (actual="+primary?.resolvedStyle.backgroundImage.texture?.name+")");
                primary?.SetEnabled(false);yield return null;yield return null;
                Check(report,primary!=null&&primary.resolvedStyle.backgroundImage.texture==UiArtwork.Load<Texture2D>("JalsaReferenceV2/Buttons/DisabledGray"),"disabled action retains its own artwork state");
                app.Show(UiRoute.Home);yield return null;yield return null;
                Check(report,app.View.resolvedStyle.backgroundImage.texture==garden,"rendered Home stylesheet background uses shared replacement (actual="+app.View.resolvedStyle.backgroundImage.texture?.name+")");
                Check(report,CardArtwork.Face(1,0)==card,"card art cache invalidates when catalog changes");
            }
            finally
            {
                for(int i=0;i<entries.Length;i++)entries[i].Replacement=previous[i];Apply();
                Check(report,entries.Select((e,i)=>e.Replacement==previous[i]).All(x=>x),"all native artwork probes restored persistent state");
            }
        }

        private static System.Collections.IEnumerator CardArtworkChecks(JalsaApp app,Report report)
        {
            bool allLoaded=true,imports=true;
            foreach(int suit in new[]{0,1,2,3})foreach(int rank in new[]{1,2,3,4,5,6,7,10,11,12})
            {
                var face=CardArtwork.Face(rank,suit);
                allLoaded &= face!=null&&face.width==320&&face.height==500;
                if(face==null){imports=false;continue;}
                var importer=UnityEditor.AssetImporter.GetAtPath(UnityEditor.AssetDatabase.GetAssetPath(face)) as UnityEditor.TextureImporter;
                imports &= importer!=null&&!importer.mipmapEnabled&&!importer.isReadable&&importer.alphaIsTransparency&&importer.npotScale==UnityEditor.TextureImporterNPOTScale.None&&importer.textureCompression==UnityEditor.TextureImporterCompression.Uncompressed;
            }
            Check(report,allLoaded,"all forty supplied card textures resolve at their original dimensions");
            Check(report,imports,"card imports preserve NPOT dimensions and alpha with no mipmaps or readable CPU copy");
            app.ResetSocialPreview();app.Show(UiRoute.Hez2);yield return null;
            var faceButton=app.View.Q<Button>("card-2-2");
            bool mapped=faceButton!=null&&faceButton.Q<Image>()?.image==CardArtwork.Face(2,2);
            var back=app.View.Q<Button>("card-0-0");
            Check(report,mapped&&back!=null&&back.ClassListContains("back")&&back.Q<Image>()==null,"visible card uses mapped supplied art while face-down cards contain no face image");
        }

        private System.Collections.IEnumerator RoomsCodeReview(JalsaApp app,PanelSettings panel,Report report,string output)
        {
            report.scope="Rooms code-entry drawer only; local validation/navigation, no LiveRoom screen suite or Android";
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})
            foreach(var size in new[]{new Vector2Int(360,740),new Vector2Int(360,800),new Vector2Int(390,844),new Vector2Int(430,932)})
            foreach(var state in new[]{"empty","short","letters","unknown","closed","ready","arabic-ready"})
            {
                app.ResetSocialPreview();app.SetLanguage(lang);app.Preview.RoomTab="recents";if(state=="closed")app.Preview.Rooms[1].TrySetClosed("P2",true,System.DateTimeOffset.UtcNow.ToUnixTimeSeconds());app.Show(UiRoute.Rooms);var list=app.View.Q("room-list");
                yield return Submit(app,"rooms-code");var field=app.View.Q<TextField>("join-code");
                field.value=state=="empty"?"":state=="short"?"12":state=="letters"?"abc123":state=="unknown"?"999999":state=="arabic-ready"?(lang==UiLanguage.French?"\u06f1\u06f2\u06f3\u06f4\u06f5\u06f6":"\u0661\u0662\u0663\u0664\u0665\u0666"):"123456";
                bool ready=state=="ready"||state=="arabic-ready";
                if(!ready)yield return Submit(app,"confirm-code");
                panel.scaleMode=PanelScaleMode.ConstantPixelSize;panel.scale=2;
                var rt=new RenderTexture(size.x*2,size.y*2,0,RenderTextureFormat.ARGB32);rt.Create();panel.targetTexture=rt;
                yield return null;yield return null;yield return new WaitForSecondsRealtime(.12f);yield return new WaitForEndOfFrame();
                string file="RoomsCode-"+lang+"-"+size.x+"x"+size.y+"-"+state+".png";
                var old=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();RenderTexture.active=old;
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(output,file),image.EncodeToPNG());Destroy(image);
                var sheet=app.View.Q("active-sheet");var error=app.View.Q<Label>("code-error");
                Check(report,sheet!=null&&sheet.ClassListContains("rooms-code-sheet")&&sheet.worldBound.yMin>=app.View.worldBound.yMin-1&&sheet.worldBound.yMax<=app.View.worldBound.yMax+1,"code drawer fits viewport "+file);
                Check(report,ready?string.IsNullOrEmpty(error.text):error.text==UiCopy.Get(state=="closed"?"roomEntryClosed":state=="unknown"?"unknownPreviewCode":"invalidCode",lang),"localized error state matches code "+file);
                Check(report,!error.text.Contains("?")&&!app.View.Q<Label>(className:"rooms-code-hint").text.Contains("?"),"localized code copy is not encoding replacement text "+file);
                Check(report,app.CurrentRoute==UiRoute.Rooms&&app.Preview.ListeningRoom==""&&app.Preview.RoomTab=="recents","invalid code never changes room/session/filter "+file);
                foreach(var control in new VisualElement[]{field,app.View.Q("confirm-code"),app.View.Q("sheet-close")})Check(report,control.worldBound.width>=43&&control.worldBound.height>=43&&control.worldBound.xMin>=sheet.worldBound.xMin-1&&control.worldBound.xMax<=sheet.worldBound.xMax+1,"code target44units and contained "+control.name+" "+file);
                Check(report,!error.isElided&&error.worldBound.xMax<=sheet.worldBound.xMax&&field.languageDirection==LanguageDirection.LTR,"code error readable and digits LTR "+file);
                if(ready)
                {
                    yield return Submit(app,"confirm-code");
                    Check(report,app.Preview.ActiveRoom=="room-p2"&&app.Preview.ListeningRoom=="room-p2"&&app.View.Q("join-code")==null,"known preview code opens its exact target "+file);
                }
                else
                {
                    field.value="12345";field.value="123456";Check(report,string.IsNullOrEmpty(error.text),"editing clears stale validation "+file);
                    yield return Submit(app,"sheet-close");double deadline=Time.realtimeSinceStartupAsDouble+1;
                    while(app.View.Q("active-sheet")!=null&&Time.realtimeSinceStartupAsDouble<deadline)yield return null;
                    Check(report,app.CurrentRoute==UiRoute.Rooms&&app.View.Q("active-sheet")==null&&object.ReferenceEquals(list,app.View.Q("room-list")),"cancel returns to unchanged directory "+file);
                }
                report.frames.Add(new FrameEvidence{route=UiRoute.Rooms.ToString(),language=lang.ToString(),file=file,variant=state,width=size.x,height=size.y});System.IO.File.WriteAllText(System.IO.Path.Combine(output,"unity-ui-review.json"),JsonUtility.ToJson(report,true));
                panel.targetTexture=null;rt.Release();Destroy(rt);
            }
        }
        private System.Collections.IEnumerator RoomsDirectoryReview(JalsaApp app,PanelSettings panel,Report report,string output)
        {
            report.scope="Rooms directory UI only; local fixtures, no LiveRoom/profile suites or Android";
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})
            foreach(var size in new[]{new Vector2Int(360,740),new Vector2Int(360,800),new Vector2Int(390,844),new Vector2Int(430,932)})
            foreach(var state in new[]{"followed","joined","recents","discover","empty","no-own-long"})
            {
                app.ResetSocialPreview();app.SetLanguage(lang);var social=app.Preview;
                social.RoomTab=state=="empty"?"followed":state=="no-own-long"?"discover":state;
                if(state=="empty")foreach(var room in social.Rooms)room.Following=false;
                if(state=="no-own-long"){social.HasOwnRoom=false;social.Rooms[2].Name="Long room / \u0631\u0648\u0645 \u0637\u0648\u064a\u0644\u0629 12345678901234567890";}
                app.Show(UiRoute.Rooms);
                panel.scaleMode=PanelScaleMode.ConstantPixelSize;panel.scale=2;
                var rt=new RenderTexture(size.x*2,size.y*2,0,RenderTextureFormat.ARGB32);rt.Create();panel.targetTexture=rt;
                yield return null;yield return null;yield return new WaitForSecondsRealtime(.12f);yield return new WaitForEndOfFrame();
                string file="Rooms-"+lang+"-"+size.x+"x"+size.y+"-"+state+".png";
                var old=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();RenderTexture.active=old;
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(output,file),image.EncodeToPNG());Destroy(image);
                var page=app.View.Q(className:"rooms-directory");var list=app.View.Q("room-list");
                Check(report,page!=null&&list!=null,"Rooms mounted "+file);
                Check(report,(app.View.Q("rooms-create")!=null)==!social.HasOwnRoom&&(app.View.Q("rooms-my-room")!=null)==social.HasOwnRoom,"exactly one create/own-room entry "+file);
                var expected=(social.RoomTab=="recents"?social.RecentRooms.Select(id=>social.Rooms.Find(r=>r.Id==id)).Where(r=>r!=null):social.Rooms.AsEnumerable()).Where(r=>r.Owner!="P1"&&(social.RoomTab!="followed"||r.Following)&&(social.RoomTab!="joined"||r.Rank("P1")>=Jalsa.Rules.Sessions.RoomRank.Member)).Select(r=>"room-card-"+r.Id).ToArray();
                Check(report,expected.SequenceEqual(list.Children().Where(x=>x.ClassListContains("ref-room-card")).Select(x=>x.name)),"filtered room identity/order "+file);
                Check(report,(app.View.Q("rooms-empty")!=null)==(expected.Length==0),"correct empty state "+file);
                Check(report,new[]{"joined","followed","recents","discover"}.Count(x=>page.Q<Button>("rooms-tab-"+x).ClassListContains("active"))==1&&page.Q<Button>("rooms-tab-"+social.RoomTab).ClassListContains("active"),"exactly one current filter is indicated "+file);
                foreach(var b in page.Query<Button>().ToList())
                {
                    Check(report,b.worldBound.width>=43&&b.worldBound.height>=43,"44unit Rooms touch target "+b.name+" "+file);
                    Check(report,b.worldBound.xMin>=app.View.worldBound.xMin-1&&b.worldBound.xMax<=app.View.worldBound.xMax+1,"Rooms action horizontally contained "+b.name+" "+file);
                }
                foreach(var row in list.Children())Check(report,row.worldBound.xMin>=page.worldBound.xMin-1&&row.worldBound.xMax<=page.worldBound.xMax+1,"Room row contained "+file);
                var tab=app.View.Q<Button>("rooms-tab-discover");var own=page.Q<Button>(social.HasOwnRoom?"rooms-my-room":"rooms-create");
                yield return Submit(app,"rooms-tab-discover");yield return null;
                Check(report,object.ReferenceEquals(tab,app.View.Q("rooms-tab-discover"))&&object.ReferenceEquals(own,app.View.Q(own.name))&&object.ReferenceEquals(list,app.View.Q("room-list")),"filter updates list without rebuilding header/actions "+file);
                bool followed=social.Rooms[1].Following;var rank=social.Rooms[1].Rank("P1");
                yield return Submit(app,"room-follow-room-p2");
                Check(report,social.Rooms[1].Following!=followed&&social.Rooms[1].Rank("P1")==rank&&object.ReferenceEquals(tab,app.View.Q("rooms-tab-discover")),"follow is local and separate from membership; controls retained "+file);
                yield return Submit(app,"rooms-tab-followed");yield return null;
                Check(report,(app.View.Q("room-card-room-p2")!=null)==social.Rooms[1].Following,"followed filter reflects toggle "+file);
                report.frames.Add(new FrameEvidence{route=UiRoute.Rooms.ToString(),language=lang.ToString(),file=file,variant=state,width=size.x,height=size.y,contentWidth=page.worldBound.width,contentHeight=page.worldBound.height});
                System.IO.File.WriteAllText(System.IO.Path.Combine(output,"unity-ui-review.json"),JsonUtility.ToJson(report,true));panel.targetTexture=null;rt.Release();Destroy(rt);
            }
        }
        private static System.Collections.IEnumerator Submit(JalsaApp app,string id)
        {
            var before=app.View.Q("active-overlay");
            if(id=="sheet-close"&&app.View.Q("room-drawer-grip")!=null)
            {
                yield return TapRoomDrawerBackdrop(app);yield break;
            }
            var button=app.View.Q<UnityEngine.UIElements.Button>(id);
            if(button!=null)
            {
                button.Focus();
                using(var evt=UnityEngine.UIElements.NavigationSubmitEvent.GetPooled()) {evt.target=button;button.SendEvent(evt);}
            }
            yield return null;yield return null;
            if(app.View.Q("active-overlay")!=before&&(app.View.Q("room-drawer-grip")!=null||app.View.Q("app-drawer-grip")!=null))yield return new WaitForSecondsRealtime(.24f);
            if(id=="sheet-close")yield return new WaitForSecondsRealtime(.22f);
            if(id=="room-save-welcome")yield return new WaitForSecondsRealtime(.22f);
        }
        private static System.Collections.IEnumerator TapRoomDrawerBackdrop(JalsaApp app)
        {
            var layer=app.View.Q("active-overlay");if(layer==null)yield break;
            using(var e=ClickEvent.GetPooled()){e.target=layer;layer.SendEvent(e);}
            yield return new WaitForSecondsRealtime(.22f);yield return null;
        }
        private static System.Collections.IEnumerator DragRoomDrawer(JalsaApp app,float distance)
        {
            var handle=app.View.Q("room-drawer-grip");if(handle==null)yield break;
            Vector2 start=handle.worldBound.center;var end=start+new Vector2(0,distance);
            using(var e=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=start})){e.target=handle;handle.SendEvent(e);}
            using(var e=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=end})){e.target=handle;handle.SendEvent(e);}
            using(var e=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=end})){e.target=handle;handle.SendEvent(e);}
            yield return new WaitForSecondsRealtime(.22f);yield return null;
        }

        private static System.Collections.IEnumerator DragMini(JalsaApp app,Vector2 delta)
        {
            var handle=app.View.Q<Button>("mini-room-restore");if(handle==null)yield break;
            Vector2 start=handle.worldBound.center;
            using(var e=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=start})){e.target=handle;handle.SendEvent(e);}
            using(var e=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=start+delta})){e.target=handle;handle.SendEvent(e);}
            yield return null;
            using(var e=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=start+delta})){e.target=handle;handle.SendEvent(e);}
            yield return null;yield return null;
        }
        private static System.Collections.IEnumerator DragRondaCard(JalsaApp app,int id,bool outside=false,bool cancel=false,bool hold=false)
        {
            var card=app.View.Q<Button>("ronda-hand-"+id);if(card==null)yield break;
            Vector2 start=card.worldBound.center,target=app.View.Q(outside?"room-audience":"ronda-center").worldBound.center;
            using(var e=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=start})){e.target=card;card.SendEvent(e);}
            using(var e=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=target})){e.target=card;card.SendEvent(e);}
            yield return null;
            if(hold)yield break;
            if(cancel){using(var e=PointerCancelEvent.GetPooled()){e.target=card;card.SendEvent(e);}}
            else {using(var e=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=target})){e.target=card;card.SendEvent(e);}}
            yield return null;yield return null;
        }

        private static System.Collections.IEnumerator SwipeRoom(JalsaApp app,Vector2 delta)
        {
            var edge=app.View.Q("room-swipe-edge");if(edge==null)throw new System.Exception("Missing room swipe edge");
            Vector2 start=edge.worldBound.center;
            using(var e=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=start})){e.target=edge;edge.SendEvent(e);}
            using(var e=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=start+delta})){e.target=edge;edge.SendEvent(e);}
            using(var e=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=start+delta})){e.target=edge;edge.SendEvent(e);}
            yield return null;yield return null;
        }

        private static System.Collections.IEnumerator SwipeHomeEvent(JalsaApp app,Vector2 delta,bool cancel=false)
        {
            var banner=app.View.Q<Button>("home-events");Vector2 start=banner.worldBound.center;
            using(var e=PointerDownEvent.GetPooled(new Event{type=EventType.MouseDown,button=0,mousePosition=start})){e.target=banner;banner.SendEvent(e);}
            using(var e=PointerMoveEvent.GetPooled(new Event{type=EventType.MouseDrag,button=0,mousePosition=start+delta})){e.target=banner;banner.SendEvent(e);}
            if(cancel){using(var e=PointerCancelEvent.GetPooled()){e.target=banner;banner.SendEvent(e);}}
            else {using(var e=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=start+delta})){e.target=banner;banner.SendEvent(e);}}
            yield return null;yield return null;
        }

        private static System.Collections.IEnumerator Capture(JalsaApp app,UnityEngine.UIElements.PanelSettings panel,Report report,string output,UiRoute route,UiLanguage lang,int width,int height,string variant="")
        {
            // Keep the existing preview window focused during renderer review.
            var gameViewType=typeof(UnityEditor.EditorWindow).Assembly.GetType("UnityEditor.GameView");
            if(gameViewType!=null)UnityEditor.EditorWindow.GetWindow(gameViewType).Focus();
            // MatchWidthOrHeight at the production reference aspect had normalized
            // 360/430 captures back to ~390 logical pixels. Test the requested size.
            var previousScaleMode=panel.scaleMode;float previousScale=panel.scale;
            panel.scaleMode=PanelScaleMode.ConstantPixelSize;panel.scale=2;
            var texture=new RenderTexture(width*2,height*2,0,RenderTextureFormat.ARGB32);texture.Create();panel.targetTexture=texture;
            // SetLanguage redraws the current route. Do it before preparing the
            // next fixture, so an old route cannot replace its new seat roster.
            if(variant.StartsWith("Participant")||variant=="MicPicker"||variant=="MicSettings")app.ResetSocialPreview();
            app.SetLanguage(lang);
            if(JalsaApp.IsGame(route)||route==UiRoute.LiveRoom){app.Preview.Room.ChatDraft="";app.Preview.Room.Chat.Clear();app.Preview.Room.ChatMentionTarget=null;app.Preview.Room.MicSeats=null;app.Preview.SelfOnMic=false;app.Preview.Room.LocalMicMuted=true;}
            if(route==UiRoute.Ronda)
            {
                app.ResetRondaPracticeForReview(17,variant.StartsWith("Crowded")?CrowdedRondaDeck():null,variant.StartsWith("FourPlayers")||variant=="ReplacementQueued"?4:2);
                if(variant=="LobbyFour"||variant=="GameInvite"||variant=="GameInviteReply")app.ResetRondaLobbyForReview();
                if(variant.StartsWith("Crowded"))foreach(int rank in new[]{2,4,6}){app.RondaPractice.Play(Jalsa.Rules.Cards.SpanishCard.From(Jalsa.Rules.Cards.SpanishSuit.Coins,rank));app.RondaPractice.PlayComputer();}
                if(variant=="RoundEnd")FinishRondaPractice(app);
            }
            if(variant.StartsWith("Table"))PrepareTableFrame(app,variant);
            if(variant=="Observing")app.Preview.Room.GameSeats.Leave("P1",(long)(Time.realtimeSinceStartupAsDouble*1000));
            if(variant=="TableRondaSeatOne")app.Show(UiRoute.LiveRoom);
            app.Show(variant=="TableRondaSeatOne"?UiRoute.LiveRoom:route);
            if(variant=="TableRondaSeatOne")yield return ConfirmTableFrame(app);
            if(variant=="TableModes"||variant=="TableReady"||variant=="TableTeams"||variant=="TableIndividuals")
            {
                yield return Submit(app,"room-start");
                if(variant!="TableModes")yield return Submit(app,"table-mode-"+(variant=="TableIndividuals"?"Individuals":"Teams"));
                if(variant=="TableTeams"||variant=="TableIndividuals")yield return ConfirmTableFrame(app,false);
            }
            if(route==UiRoute.Ronda&&variant=="Selected")yield return Submit(app,"ronda-hand-"+RondaCaptureChoice(app).Id);
            if(variant=="MessagesSheet")yield return Submit(app,"room-private-messages");
            if(variant=="DailyTasks")yield return Submit(app,route==UiRoute.Profile?"profile-daily":"home-daily");
            if(variant=="Events")yield return Submit(app,"home-events");
            if(variant=="EventParchisi")yield return Submit(app,"home-event-dot-1");
            if(variant=="EventFriends")yield return Submit(app,"home-event-dot-2");
            if(variant=="AdPreview")yield return Submit(app,"home-ad");
            if(variant=="MicSettings"||variant=="MicPicker")
            {
                if(variant=="MicPicker")
                {
                    // Capture-only fixture: exercise real metadata and long names without changing runtime account data.
                    app.Preview.People["P4"].Profile.DisplayName=lang==UiLanguage.Darija?"اسم متفرج طويل للتجربة":"Long spectator display name";
                    app.Preview.People["P4"].Profile.Level=22;app.Preview.People["P4"].Profile.VipTier=4;
                }
                app.OpenMicSettingsForReview(2);yield return new WaitForSecondsRealtime(.24f);
                if(variant=="MicPicker")yield return Submit(app,"mic-open-invite");
            }
            if(variant=="ParticipantCompact"||variant=="ParticipantShort")yield return Submit(app,"room-guest-mic-1");
            if(variant=="ParticipantSelf")yield return Submit(app,ViewerButton(app,"P1"));
            if(variant.StartsWith("ParticipantTier"))yield return Submit(app,ViewerButton(app,"Demo-0"+variant.Substring("ParticipantTier".Length)));
            if(variant=="ParticipantActions") {yield return Submit(app,"room-guest-mic-1");yield return Submit(app,"room-person-more");}
            if(variant=="RoomSettings")yield return Submit(app,"room-settings");
            if(variant=="RoomInfo")yield return Submit(app,"room-picture");
            if(variant=="RoomTools"||variant=="RoomToolsMuted"||variant=="RoomMusic")yield return Submit(app,"room-tools");
            if(variant=="RoomShare"){yield return Submit(app,"room-picture");yield return Submit(app,"room-details-share");}
            if(variant=="RoomToolsMuted")yield return Submit(app,"room-tools-tab-basic");
            if(variant=="RoomMusic"){yield return Submit(app,"room-tools-tab-basic");yield return Submit(app,"room-tool-music");}
            if(variant=="ExitOptions")yield return Submit(app,"room-exit");
            if(variant=="AudienceList")yield return Submit(app,"chatbar-members");
            if(variant=="ComposerDraft"||variant=="ChatPreview")
            {
                app.View.Q<TextField>("room-chat-input").value=lang==UiLanguage.Darija?"مرحبا 123":lang==UiLanguage.French?"Salut 123":"Hello 123";
                if(variant=="ChatPreview")yield return Submit(app,"room-chat-send");
            }
            if(variant=="GameInvite"||variant=="GameInviteReply")
            {
                yield return Submit(app,"ronda-player-2");yield return Submit(app,"seat-picker-P4");
                if(variant=="GameInviteReply")yield return Submit(app,"seat-preview-game-P4");
            }
            if(variant=="MicInviteReply"){yield return Submit(app,ViewerButton(app,"P4"));yield return Submit(app,"room-person-more");yield return Submit(app,"seat-invite-mic-P4");yield return Submit(app,"seat-preview-mic-P4");}
            if(variant=="ReplacementQueued")
            {
                yield return Submit(app,"ronda-player-2");yield return Submit(app,"room-person-more");yield return Submit(app,"seat-demo-leave");yield return Submit(app,"ronda-player-2");yield return Submit(app,"seat-picker-P5");yield return Submit(app,"seat-preview-game-P5");yield return Submit(app,"seat-accept-game");
            }
            if(variant=="DragHold"){yield return null;yield return null;yield return DragRondaCard(app,app.RondaPractice.PlayerView.OwnHand[0].Id,hold:true);}
            yield return null;yield return null;
            var scroll=app.View.Q<UnityEngine.UIElements.ScrollView>("screen-scroll");
            if(scroll!=null)scroll.scrollOffset=Vector2.zero;
            // This panel renders to its own texture. Allow completed ordinary
            // frames after layout instead of the Game-view-dependent screen wait.
            app.View.MarkDirtyRepaint();
            if(report.frames.Count==0)Debug.Log("JALSA_UI_FIRST_LAYOUT: "+app.View.worldBound);
            yield return null;yield return null;yield return null;
            string file=lang+"-"+route+(variant.Length>0?"-"+variant:"")+"-"+width+".png";
            var previous=RenderTexture.active;RenderTexture.active=texture;
            var pixels=new Texture2D(texture.width,texture.height,TextureFormat.RGBA32,false);pixels.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0);pixels.Apply();RenderTexture.active=previous;
            int blankRoomCovers=0;
            var headerCover=app.View.Q(className:"room-header-cover");
            if(headerCover!=null&&app.View.Q("active-overlay")==null)
            {
                var rootRect=app.View.worldBound;var rect=headerCover.worldBound;int white=0;
                foreach(float fy in new[]{.2f,.4f,.6f,.8f})foreach(float fx in new[]{.2f,.4f,.6f,.8f})
                {
                    int px=Mathf.Clamp(Mathf.RoundToInt((rect.x+rect.width*fx-rootRect.x)*texture.width/rootRect.width),0,texture.width-1);
                    int py=Mathf.Clamp(texture.height-1-Mathf.RoundToInt((rect.y+rect.height*fy-rootRect.y)*texture.height/rootRect.height),0,texture.height-1);
                    var color=pixels.GetPixel(px,py);if(color.r>.97f&&color.g>.97f&&color.b>.97f)white++;
                }
                if(white>=14){blankRoomCovers=1;report.errors.Add("Blank white room header cover: "+file);}
            }
            int blankHomeBanners=0;
            if(route==UiRoute.Home&&variant.Length==0)
            {
                var rootBounds=app.View.worldBound;var scrollBounds=app.View.Q<ScrollView>("screen-scroll").worldBound;
                foreach(var game in JalsaApp.Games)
                {
                    var banner=app.View.Q<Button>("game-"+JalsaApp.GameKey(game));if(banner==null)continue;
                    var rect=banner.worldBound;int white=0,sampled=0;
                    foreach(float fy in new[]{.18f,.35f,.52f})foreach(float fx in new[]{.25f,.5f,.75f})
                    {
                        var point=new Vector2(rect.x+rect.width*fx,rect.y+rect.height*fy);
                        if(!scrollBounds.Contains(point))continue;
                        int px=Mathf.Clamp(Mathf.RoundToInt((point.x-rootBounds.x)*texture.width/rootBounds.width),0,texture.width-1);
                        int py=Mathf.Clamp(texture.height-1-Mathf.RoundToInt((point.y-rootBounds.y)*texture.height/rootBounds.height),0,texture.height-1);
                        var color=pixels.GetPixel(px,py);sampled++;if(color.r>.97f&&color.g>.97f&&color.b>.97f)white++;
                    }
                    if(sampled>=6&&white>=sampled-1)blankHomeBanners++;
                }
                if(blankHomeBanners>0)report.errors.Add("Blank white Home artwork panels: "+file);
            }
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(output,file),pixels.EncodeToPNG());Object.Destroy(pixels);
            if(variant=="MicSettings"||variant=="MicPicker")
            {
                var micSheet=app.View.Q("active-sheet");bool picker=variant=="MicPicker";
                bool valid=micSheet!=null&&micSheet.ClassListContains(picker?"room-mic-invite-sheet":"room-mic-settings-sheet");
                if(micSheet!=null)
                {
                    valid&=micSheet.Q(className:"room-mic-crest")?.resolvedStyle.backgroundImage.texture==UiArtwork.Load<Texture2D>("JalsaMicArt/crest");
                    valid&=micSheet.worldBound.yMin>=app.View.worldBound.yMin-1&&micSheet.worldBound.yMax<=app.View.worldBound.yMax+1;
                    valid&=micSheet.Q(className:"room-drawer-bar")?.resolvedStyle.display==DisplayStyle.None;
                    if(picker)
                    {
                        valid&=micSheet.Q<ScrollView>("room-mic-invite-list")!=null&&micSheet.Q("mic-viewer-P4")!=null&&micSheet.Q("mic-viewer-P2")==null&&micSheet.Q("mic-viewer-P3")==null;
                        for(int tier=1;tier<=4;tier++)valid&=micSheet.Q("mic-viewer-Demo-0"+tier)!=null;
                        foreach(var row in micSheet.Query<VisualElement>(className:"room-mic-invite-person").ToList())
                        {
                            var action=row.Q<Button>(className:"room-mic-invite-action");var avatar=row.Q(className:"room-mic-invite-avatar");
                            valid&=!(row is Button)&&action!=null&&avatar!=null&&row.resolvedStyle.height<=57f&&row.resolvedStyle.height>=55f;
                            if(action!=null&&avatar!=null)
                                valid&=(!action.enabledSelf||action.resolvedStyle.backgroundImage.texture==UiArtwork.Load<Texture2D>("JalsaMicArt/invite-button"))&&action.worldBound.height>=43.5f&&action.worldBound.xMin>=row.worldBound.xMin-1&&action.worldBound.xMax<=row.worldBound.xMax+1&&(lang==UiLanguage.Darija?action.worldBound.center.x<avatar.worldBound.center.x:action.worldBound.center.x>avatar.worldBound.center.x);
                        }
                    }
                    else valid&=micSheet.Q("mic-take-slot")==null&&micSheet.Q("mic-lock-slot")!=null&&micSheet.Q("mic-open-invite")!=null&&micSheet.Q("mic-invite-P4")==null;
                    var crest=micSheet.Q(className:"room-mic-crest");var surface=micSheet.Q(className:"room-mic-drawer-surface");var title=micSheet.Q(className:"room-mic-art-title-row");
                    valid&=crest!=null&&surface!=null&&title!=null;
                    if(crest!=null&&surface!=null&&title!=null)valid&=crest.worldBound.yMin<surface.worldBound.yMin&&crest.worldBound.yMax>surface.worldBound.yMin&&title.worldBound.yMin>=crest.worldBound.yMax-1&&Mathf.Abs(crest.worldBound.center.x-micSheet.worldBound.center.x)<2f;
                }
                Check(report,valid,"social mic drawer layout "+variant+" "+lang+" "+width);
            }
            if(variant.StartsWith("Participant"))
            {
                bool actions=variant=="ParticipantActions";
                var sheet=app.View.Q("active-sheet");var grip=sheet?.Q("room-drawer-grip");
                bool valid=sheet!=null&&grip!=null&&sheet.Q("sheet-close")==null&&sheet.worldBound.yMin>=app.View.worldBound.yMin-1&&sheet.worldBound.yMax<=app.View.worldBound.yMax+1;
                if(actions)
                {
                    var rows=sheet?.Query<Button>(className:"room-manage-row").ToList();
                    valid&=rows!=null&&rows.Count>=5&&sheet.Q("seat-view-profile")==null&&sheet.Q("room-ban-person")!=null&&sheet.Q("room-person-follow")==null&&sheet.Q("room-person-chat")==null&&sheet.Q("seat-invite-game-P3")==null;
                    if(rows!=null)foreach(var row in rows)valid&=row.worldBound.height>=43f&&row.worldBound.height<=45f&&row.resolvedStyle.backgroundImage.texture!=null;
                }
                else
                {
                    var avatar=sheet?.Q<Button>("room-person-avatar");var more=sheet?.Q<Button>("room-person-more");var name=sheet?.Q<Label>("room-person-name");
                    valid&=avatar!=null&&(variant=="ParticipantSelf"?more==null:more!=null)&&name!=null&&sheet.Q("room-ban-person")==null&&sheet.Q("seat-view-profile")==null;
                    var surface=sheet?.Q("room-person-surface");var tiles=sheet?.Q("room-person-tiles");
                    valid&=surface!=null&&tiles!=null&&sheet.Q("room-person-frame")!=null&&sheet.Q("room-person-bio")!=null&&sheet.Q("room-person-metric-level-value")!=null&&sheet.Q("room-person-metric-vip-value")!=null&&sheet.Q("room-person-metrics")!=null&&sheet.Q(className:"room-mini-status")==null;
                    if(avatar!=null&&name!=null&&surface!=null&&tiles!=null)
                    {
                        valid&=Mathf.Abs(avatar.worldBound.center.x-sheet.worldBound.center.x)<=2f&&Mathf.Abs(avatar.worldBound.center.y-surface.worldBound.yMin)<=2f&&avatar.worldBound.yMin<surface.worldBound.yMin&&avatar.worldBound.yMax>surface.worldBound.yMin;
                        valid&=(more==null||more.worldBound.center.x>avatar.worldBound.center.x)&&name.worldBound.yMin>=avatar.worldBound.yMax-1f&&tiles.worldBound.yMax<=surface.worldBound.yMax-1f&&sheet.worldBound.height<=app.View.worldBound.height*.88f+1f;
                        var quick=sheet.Q("room-person-quick-actions");
                        if(variant=="ParticipantSelf")valid&=quick==null;
                        else if(quick!=null)
                        {
                            var quickButtons=quick.Query<Button>().ToList();valid&=quickButtons.Count==4&&quick.worldBound.yMin>=tiles.worldBound.yMax&&quick.worldBound.yMax<=surface.worldBound.yMax;
                            foreach(var button in quickButtons)valid&=button.worldBound.xMin>=sheet.worldBound.xMin&&button.worldBound.xMax<=sheet.worldBound.xMax&&button.worldBound.height>=47f&&button.resolvedStyle.backgroundImage.texture==null&&Mathf.Abs(button.worldBound.center.y-quickButtons[0].worldBound.center.y)<=1f;
                        }
                        else valid=false;
                        // Optional typography regression: Latin fixture IDs must not use Naskh,
                        // even when the screen language is Arabic. Arabic labels use the imported Naskh.
                        var choice=Resources.Load<TextAsset>("JalsaArabicChoice");
                        var naskh=choice!=null?Resources.Load<UnityEngine.TextCore.Text.FontAsset>(choice.text.Trim()):null;
                        if(naskh==null)naskh=Resources.Load<UnityEngine.TextCore.Text.FontAsset>("JalsaNaskhUI");
                        if(naskh!=null&&naskh.atlasPopulationMode!=UnityEngine.TextCore.Text.AtlasPopulationMode.Dynamic)naskh=null;
                        var latin=Resources.Load<UnityEngine.TextCore.Text.FontAsset>("JalsaRobotoUI");
                        if(latin==null)latin=Resources.Load<UnityEngine.TextCore.Text.FontAsset>("JalsaArabic");
                        if(naskh!=null&&app.Language==UiLanguage.Darija)
                        {
                            var idLabel=sheet.Q<Label>(className:"room-mini-id");
                            var arabicTileLabel=sheet.Q<Label>(className:"room-mini-tile-label");
                            Check(report,idLabel!=null&&idLabel.resolvedStyle.unityFontDefinition.fontAsset==latin&&arabicTileLabel!=null&&arabicTileLabel.resolvedStyle.unityFontDefinition.fontAsset==naskh,"mini profile uses separate Arabic and Latin font assets: "+file);
                            Check(report,arabicTileLabel!=null&&arabicTileLabel.resolvedStyle.fontSize>=16f&&arabicTileLabel.resolvedStyle.unityTextGenerator==TextGeneratorType.Advanced&&naskh.atlasPopulationMode==UnityEngine.TextCore.Text.AtlasPopulationMode.Dynamic,"mini profile resolves selected Arabic font readable size and dynamic ATG: "+file);
                            foreach(var label in sheet.Query<Label>(className:"room-mini-action-label").ToList())
                                Check(report,label.resolvedStyle.fontSize>=16f&&label.resolvedStyle.unityFontDefinition.fontAsset==naskh,"mini profile Arabic action font and size: "+file);
                        }
                        var carousel=tiles as ScrollView;
                        valid&=carousel!=null&&tiles.Query<VisualElement>(className:"room-mini-tile").ToList().Count==3&&tiles.worldBound.xMin>=sheet.worldBound.xMin&&tiles.worldBound.xMax<=sheet.worldBound.xMax;
                        foreach(var key in new[]{"vip","achievements","gifts","relationships"})valid&=sheet.Q<Label>("room-person-metric-"+key+"-value")?.text=="—";
                        int expectedTier=variant.StartsWith("ParticipantTier")?int.Parse(variant.Substring("ParticipantTier".Length)):variant=="ParticipantSelf"?2:1;
                        string expectedLevel=variant.StartsWith("ParticipantTier")?new[]{"3","6","10","15"}[expectedTier-1]:variant=="ParticipantSelf"?"4":"—";
                        valid&=sheet.Q<Label>("room-person-metric-level-value")?.text==expectedLevel;
                        valid&=sheet.ClassListContains("room-profile-tier-"+expectedTier)&&sheet.Q("room-tier-ring")!=null;
                        valid&=expectedTier==1?sheet.Q(className:"room-tier-profile-top")==null:sheet.Q(className:"room-tier-profile-top")!=null;
                        var banner=sheet.Q(className:"room-mini-banner");
                        valid&=banner!=null&&(expectedTier==1?banner.resolvedStyle.height<=1f:banner.resolvedStyle.height>=180f&&banner.resolvedStyle.backgroundImage.texture!=null);
                        if(expectedTier>1)
                        {
                            string artKey="JalsaProfileArt/tier"+expectedTier+"-";
                            var left=sheet.Q(className:"room-tier-edge-left");var right=sheet.Q(className:"room-tier-edge-right");
                            valid&=banner!=null&&banner.resolvedStyle.backgroundImage.texture==UiArtwork.Load<Texture2D>(artKey+"header-v2");
                            valid&=left!=null&&left.resolvedStyle.backgroundImage.texture==UiArtwork.Load<Texture2D>(artKey+"edge-left-v2");
                            valid&=right!=null&&right.resolvedStyle.backgroundImage.texture==UiArtwork.Load<Texture2D>(artKey+"edge-right-v2");
                        }
                        valid&=more==null||more.resolvedStyle.backgroundColor.a<.01f;
                        valid&=sheet.Q(className:"room-drawer-bar")?.resolvedStyle.display==DisplayStyle.None;
                        var metrics=sheet.Q("room-person-metrics");
                        valid&=metrics!=null&&metrics.Query<VisualElement>(className:"room-mini-metric").ToList().Count==5;
                        if(metrics!=null)foreach(var chip in metrics.Query<VisualElement>(className:"room-mini-metric").ToList())
                        {
                            string kind=chip.name.Substring("room-person-metric-".Length);
                            valid&=chip.Query<Label>().ToList().Count==1&&chip.resolvedStyle.backgroundImage.texture==UiArtwork.Load<Texture2D>("JalsaMicArt/social-chip-"+kind);
                        }
                        foreach(var kind in new[]{"achievements","gifts","relationships"})
                        {
                            var tile=sheet.Q("room-person-"+kind);
                            valid&=tile!=null&&tile.resolvedStyle.backgroundImage.texture==UiArtwork.Load<Texture2D>("JalsaMicArt/social-card-"+kind);
                        }
                        if(carousel!=null&&carousel.contentViewport.worldBound.width<486)
                            valid&=carousel.horizontalScroller.highValue>0;
                    }
                }
                Check(report,valid,"mini profile and compact action drawer bounds: "+file);
            }
            int buttons=app.View.Query<UnityEngine.UIElements.Button>().ToList().Count;
            var bounds=app.View.worldBound;
            bool fullProfile=route==UiRoute.FullProfile||route==UiRoute.PersonProfile;
            var themedHeader=app.View.Q(className:JalsaApp.IsGame(route)||route==UiRoute.LiveRoom?"room-identity-toolbar":fullProfile?"fp-top":"header");
            if(!app.View.ClassListContains("v4")||themedHeader==null||(fullProfile?themedHeader.resolvedStyle.backgroundColor.a<.9f:route!=UiRoute.Home&&!JalsaApp.IsGame(route)&&route!=UiRoute.LiveRoom&&themedHeader.resolvedStyle.backgroundImage.texture==null))
                report.errors.Add("V4 header/theme missing: "+lang+"/"+route+"/"+width);
            if(route==UiRoute.Home)
            {
                var logo=app.View.Q<Image>("home-logo");
                if(logo==null||logo.image==null||logo.image.name!="logo"||app.View.resolvedStyle.backgroundImage.texture==null||app.View.resolvedStyle.backgroundImage.texture.name!="background")report.errors.Add("Home logo/background missing: "+file);
                foreach(var game in JalsaApp.Games)
                {var banner=app.View.Q<Button>("game-"+JalsaApp.GameKey(game));if(banner==null||banner.resolvedStyle.backgroundImage.texture==null||banner.resolvedStyle.backgroundImage.texture.name!=JalsaApp.GameKey(game))report.errors.Add("Home game artwork missing: "+game+" / "+file);}
                if(app.View.Q<Button>("home-events")?.resolvedStyle.backgroundImage.texture==null)report.errors.Add("Event artwork missing: "+file);
                var eventBounds=app.View.Q<Button>("home-events").worldBound;
                var titleBounds=app.View.Q<Label>("home-event-title").worldBound;
                if(titleBounds.yMin<eventBounds.yMin||titleBounds.yMax>eventBounds.yMax-2||titleBounds.xMin<eventBounds.xMin||titleBounds.xMax>eventBounds.xMax)
                    report.errors.Add("Event heading outside banner: "+file);
            }
            var navigation=app.View.Q(className:"bottom-nav");
            if(navigation!=null)
                foreach(var button in navigation.Query<Button>().ToList())
                    if(string.IsNullOrWhiteSpace(button.tooltip)||button.Q<Label>(className:"nav-label")?.resolvedStyle.display!=DisplayStyle.None||button.worldBound.height<43.5f||button.Q<SymbolElement>().resolvedStyle.width<(button.name=="nav-home"?55.5f:41.5f))
                        report.errors.Add("Icon navigation label/size failed: "+button.name+" / "+file);
            foreach(var symbol in app.View.Query<SymbolElement>().ToList())
                if(!symbol.UsesPaintedArt)report.errors.Add("Painted symbol missing: "+symbol.Symbol+" / "+file);
            foreach(var button in app.View.Query<Button>().ToList())
                if((button.ClassListContains("primary")||button.ClassListContains("secondary")||button.ClassListContains("ref-accept")||button.ClassListContains("ref-decline"))&&button.resolvedStyle.backgroundImage.texture==null)
                    report.errors.Add("Painted button missing: "+button.name+" / "+file);
            int overflow=0;
            foreach(var button in app.View.Query<UnityEngine.UIElements.Button>().ToList())
                if(!button.ClassListContains("wire-mic")&&button.resolvedStyle.display!=UnityEngine.UIElements.DisplayStyle.None&&button.worldBound.width>0&&(button.worldBound.xMin<bounds.xMin-2||button.worldBound.xMax>bounds.xMax+2))overflow++;
            var footer=app.View.Q(className:JalsaApp.IsGame(route)||route==UiRoute.LiveRoom?"chatbar":route==UiRoute.FullProfile||route==UiRoute.PersonProfile?"fp-footer":"bottom-nav");
            bool footerVisible=footer!=null&&footer.worldBound.yMax<=bounds.yMax+2&&footer.worldBound.yMin>=bounds.yMin;
            if(!footerVisible)report.errors.Add("Footer outside viewport: "+lang+"/"+route+"/"+width);
            if(JalsaApp.IsGame(route)||route==UiRoute.LiveRoom)
            {
                var table=app.View.Q("shared-room-table");var audience=app.View.Q("room-audience");
                var chat=app.View.Q("room-chat");var stage=app.View.Q("room-game-stage");var mics=app.View.Q<ScrollView>("room-mics");
                bool compact=app.View.ClassListContains("room-compact");
                bool valid=table!=null&&audience!=null&&chat!=null&&stage!=null&&mics!=null;
                float chatMinimum=compact?80:100;
                if(valid)valid=table.worldBound.height>=300&&table.worldBound.height<=490.5f&&chat.worldBound.height>=chatMinimum-.5f&&stage.worldBound.height>60&&
                    table.worldBound.yMax<=mics.worldBound.yMin+2&&mics.worldBound.yMax<=audience.worldBound.yMin+2&&audience.worldBound.yMax<=chat.worldBound.yMin+2&&chat.worldBound.yMax<=bounds.yMax+2;
                if(mics!=null)
                {
                    var guests=mics.Query<Button>(className:"wire-mic").ToList();
                    if(guests.Any(b=>{var dot=b.Q(className:"wire-mic-dot");return dot==null||Mathf.Abs(dot.resolvedStyle.width-30)>1||Mathf.Abs(dot.resolvedStyle.height-30)>1||dot.Query<RoomGlyph>().ToList().Any(g=>(g.Icon==RoomIcon.Plus||g.Icon==RoomIcon.Lock)&&g.resolvedStyle.width>12.5f);}))
                        report.errors.Add("Compact guest mic icon geometry failed: "+file);
                    if(guests.Count!=10||guests.Any(b=>b.worldBound.width<43.5f||b.worldBound.height<43.5f)||mics.worldBound.height<(compact?43.5f:87.5f)||(!compact&&guests.Any(b=>b.worldBound.xMin<mics.worldBound.xMin-1||b.worldBound.xMax>mics.worldBound.xMax+1)))
                        report.errors.Add("Guest mic strip geometry failed: "+file);
                }
                if(app.CurrentRoute==UiRoute.LiveRoom&&table!=null&&table.worldBound.height>420.5f)report.errors.Add("Compact lobby exceeds its budget: "+file);
                if(chat?.Q<Label>("room-chat-rules")==null||chat?.Q<Label>("room-chat-welcome")==null)report.errors.Add("Room system notes missing: "+file);
                if(!valid)report.errors.Add("Shared room layout failed: "+file+" ("+width+"x"+height+") table="+table?.worldBound+" stage="+stage?.worldBound+" audience="+audience?.worldBound+" chat="+chat?.worldBound+" viewport="+bounds);
                if(Mathf.Abs(bounds.width-width)>.5f||Mathf.Abs(bounds.height-height)>.5f)report.errors.Add("Capture did not test requested logical viewport: "+file);
                if(!app.View.ClassListContains("room-social")||app.View.resolvedStyle.backgroundImage.texture?.name!="garden"||themedHeader.resolvedStyle.backgroundImage.texture!=null||app.View.Q<TextField>("room-chat-input")==null||themedHeader.Q<RoomGlyph>()==null)
                    report.errors.Add("Garden room style or inline composer missing: "+file);
                foreach(var headerLabel in themedHeader.Query<Label>().ToList())
                    if(headerLabel.worldBound.yMin<themedHeader.worldBound.yMin-1||headerLabel.worldBound.yMax>themedHeader.worldBound.yMax+1)
                        report.errors.Add("Room header text outside toolbar: "+file);
                var inputBounds=app.View.Q<TextField>("room-chat-input").worldBound;
                if(inputBounds.width<80||inputBounds.height<33||inputBounds.yMin<footer.worldBound.yMin-1||inputBounds.yMax>footer.worldBound.yMax+1)
                    report.errors.Add("Room text input is cramped or outside the footer: "+file);
                foreach(var corner in app.View.Query<VisualElement>(className:"table-corner").ToList())
                {
                    if(!table.worldBound.Contains(corner.worldBound.min)||!table.worldBound.Contains(corner.worldBound.max))report.errors.Add("Table corner outside surface: "+file);
                    int position=int.Parse(corner.name.Substring("table-corner-".Length));
                    if((corner.worldBound.center.x>table.worldBound.center.x)!=(position==0||position==1)||(corner.worldBound.center.y>table.worldBound.center.y)!=(position==0||position==3))report.errors.Add("Physical corner mirrored or misplaced: "+file);
                    var board=app.View.Q<BoardElement>();if(board!=null&&board.worldBound.Overlaps(corner.worldBound))report.errors.Add("Board overlaps a player corner: "+file);
                }
                var grid=app.View.Q(className:"table-game-grid");var seatCount=app.View.Q(className:"table-seat-count");
                if(grid!=null&&seatCount!=null)
                {
                    var tiles=grid.Query<Button>().ToList();
                    if(tiles.Select(t=>Mathf.RoundToInt(t.worldBound.yMin)).Distinct().Count()!=2)report.errors.Add("Seven lobby games must use two rows: "+file);
                    foreach(var tile in tiles)
                    {
                        if(tile.worldBound.yMax>seatCount.worldBound.yMin+1||tile.worldBound.yMin<stage.worldBound.yMin-1||tile.worldBound.yMax>stage.worldBound.yMax+1)report.errors.Add("Lobby game tile overlaps count or escapes center: "+file);
                        var title=tile.Q<Label>();if(title.worldBound.yMax>tile.worldBound.yMax+1)report.errors.Add("Game name clipped by its tile: "+file);
                    }
                }
                var chairs=app.View.Query<Button>(className:"table-seat-avatar").ToList();chairs.AddRange(app.View.Query<Button>(className:"ronda-seat-avatar").ToList());
                foreach(var chair in chairs)
                {
                    if(chair.worldBound.width<44||chair.worldBound.height<44)report.errors.Add("Player mic target too small: "+file);
                    if(app.View.Q("active-sheet")==null)
                    {
                        var picked=app.View.panel.Pick(chair.worldBound.center);
                        if(picked!=chair&&!chair.Contains(picked))report.errors.Add("Player microphone covered or not hittable: "+chair.name+" / "+file);
                    }
                    foreach(var board in app.View.Query<BoardElement>().ToList())if(board.worldBound.Overlaps(chair.worldBound))report.errors.Add("Board covers microphone: "+file);
                    foreach(var card in app.View.Query<Button>(className:"ronda-card").ToList())if(card.worldBound.Overlaps(chair.worldBound))report.errors.Add("Card covers microphone: "+file);
                    if(grid!=null)foreach(var tile in grid.Query<Button>().ToList())if(tile.worldBound.Overlaps(chair.worldBound))report.errors.Add("Game picker covers microphone: "+file);
                }
                if(route==UiRoute.Ronda&&app.View.Q("ronda-hand")!=null)
                {
                    var hand=app.View.Q("ronda-hand");var center=app.View.Q("ronda-center");
                    foreach(var card in app.View.Query<Button>(className:"ronda-card").ToList())
                    {
                        var area=card.ClassListContains("ronda-own-card")?hand:center;
                        if(area==null||card.worldBound.xMin<area.worldBound.xMin-2||card.worldBound.xMax>area.worldBound.xMax+2||card.worldBound.yMin<area.worldBound.yMin-6||card.worldBound.yMax>area.worldBound.yMax+2)
                            report.errors.Add("Ronda card outside its layout area: "+card.name+" / "+file);
                    }
                    if(app.View.Q<RondaFelt>()==null||hand==null||hand.worldBound.yMax>stage.worldBound.yMax||chat.worldBound.height<chatMinimum-.5f)
                        report.errors.Add("Ronda felt/hand/chat geometry failed: "+file);
                    var felt=app.View.Q("ronda-felt-surface");
                    foreach(var card in hand.Query<Button>().ToList())if(card.worldBound.Overlaps(felt.worldBound))report.errors.Add("Ronda own hand overlaps the community surface: "+file);
                    var whole=app.View.Q<RondaFelt>().worldBound;
                    foreach(var seat in app.View.Query<VisualElement>(className:"ronda-seat").ToList())if(seat.worldBound.xMin<whole.xMin||seat.worldBound.xMax>whole.xMax||seat.worldBound.yMin<whole.yMin||seat.worldBound.yMax>whole.yMax)report.errors.Add("Player outside the enclosing felt: "+file);
                    if(hand.worldBound.xMin<whole.xMin||hand.worldBound.xMax>whole.xMax||hand.worldBound.yMax>whole.yMax)report.errors.Add("Hand outside enclosing felt: "+file);
                }
            }
            var frameTable=app.View.Q("shared-room-table");var frameStage=app.View.Q("room-game-stage");var frameChat=app.View.Q("room-chat");
            var community=app.View.Query<Button>(className:"ronda-table-card").ToList();
            report.frames.Add(new FrameEvidence {route=route.ToString(),variant=variant,language=lang.ToString(),file=file,width=texture.width,height=texture.height,buttons=buttons,contentWidth=bounds.width,contentHeight=bounds.height,tableHeight=frameTable?.worldBound.height??0,stageHeight=frameStage?.worldBound.height??0,chatHeight=frameChat?.worldBound.height??0,minCommunityCardHeight=community.Count>0?community.Min(c=>c.worldBound.height):0,horizontalOverflow=overflow,footerVisible=footerVisible,blankHomeBanners=blankHomeBanners,blankRoomCovers=blankRoomCovers});
            // Preserve partial evidence if a later legacy fixture fails.
            System.IO.File.WriteAllText(System.IO.Path.Combine(output,"unity-ui-review.json"),JsonUtility.ToJson(report,true));
            panel.targetTexture=null;panel.scaleMode=previousScaleMode;panel.scale=previousScale;texture.Release();Object.Destroy(texture);
        }

        private static void Check(Report report,bool success,string description)
        {if(success)report.checks.Add("PASS: "+description);else report.errors.Add(description);}

        private static Jalsa.Rules.Cards.SpanishCard[] CrowdedRondaDeck()
        {
            var cards=new System.Collections.Generic.List<Jalsa.Rules.Cards.SpanishCard>();
            foreach(int rank in new[]{2,4,6})cards.Add(Jalsa.Rules.Cards.SpanishCard.From(Jalsa.Rules.Cards.SpanishSuit.Coins,rank));
            foreach(int rank in new[]{10,11,12})cards.Add(Jalsa.Rules.Cards.SpanishCard.From(Jalsa.Rules.Cards.SpanishSuit.Cups,rank));
            foreach(int rank in new[]{1,3,5,7})cards.Add(Jalsa.Rules.Cards.SpanishCard.From(Jalsa.Rules.Cards.SpanishSuit.Coins,rank));
            foreach(var card in Jalsa.Rules.Cards.SpanishCard.Deck())if(!cards.Contains(card))cards.Add(card);
            return cards.ToArray();
        }
        private static void FinishRondaPractice(JalsaApp app)
        {
            int guard=0;
            while(!app.RondaPractice.Closed&&guard++<36)
            {
                if(app.RondaPractice.PublicView.TurnSeat==0)app.RondaPractice.Play(app.RondaPractice.PlayerView.OwnHand[0]);
                else app.RondaPractice.PlayComputer();
            }
        }
        private static Jalsa.Rules.Cards.SpanishCard RondaCaptureChoice(JalsaApp app)
        {
            var view=app.RondaPractice.PlayerView;var choice=view.OwnHand[0];int best=-1;
            foreach(var card in view.OwnHand)
            {int count=Jalsa.Rules.Ronda.RondaRules.Capture(view.Table,card).Count;if(count>best){best=count;choice=card;}}
            return choice;
        }
        private static System.Collections.IEnumerator RondaPracticeChecks(JalsaApp app,Report report)
        {
            app.ResetSocialPreview();
            app.PauseRondaComputerForReview=true;app.ResetRondaPracticeForReview();app.SetLanguage(UiLanguage.English);app.Show(UiRoute.Ronda);yield return null;yield return null;
            var practice=app.RondaPractice;
            Check(report,practice.PlayerView.OwnHand.Count==3&&practice.PublicView.Table.Count==4&&app.View.Q("ronda-opponent-backs").Query<Image>().ToList().Count==0,"Ronda starts with actual local hands and hides the computer faces");
            var selected=RondaCaptureChoice(app);int id=selected.Id;
            int predicted=Jalsa.Rules.Ronda.RondaRules.Capture(practice.PublicView.Table,selected).Count;
            yield return Submit(app,"ronda-hand-"+id);
            Check(report,app.View.Q<Button>("ronda-hand-"+id).ClassListContains("ronda-selected")&&app.View.Q("ronda-play")==null&&practice.PublicView.Revision==0,"tapping selects a card without playing it or showing a second confirmation button");
            Check(report,predicted>0&&app.View.Query<Button>(className:"ronda-capture-target").ToList().Count==predicted,"Ronda highlights exactly the visible cards the selected card will capture");
            yield return DragRondaCard(app,id);
            var revision=practice.PublicView.Revision;yield return DragRondaCard(app,practice.PlayerView.OwnHand[0].Id);
            Check(report,revision==1&&practice.PublicView.Revision==1&&practice.PlayerView.OwnHand.Count==2,"dropping on the table reaches the rule engine once and blocks a second move on the computer turn");
            app.PauseRondaComputerForReview=false;app.Show(UiRoute.Ronda);app.Show(UiRoute.Home);yield return new WaitForSeconds(.85f);
            Check(report,practice.PublicView.Revision==revision,"leaving Ronda cancels the pending computer move and preserves the local round");
            app.Show(UiRoute.Ronda);yield return Submit(app,"chatbar-members");yield return new WaitForSeconds(.85f);
            Check(report,practice.PublicView.Revision==revision&&app.View.Q("active-sheet")!=null,"room sheets pause the Ronda computer instead of being dismissed by its reply");
            yield return Submit(app,"sheet-close");yield return new WaitForSeconds(.85f);
            Check(report,app.RondaPractice==practice&&practice.PublicView.Revision==revision+1&&practice.PublicView.TurnSeat==0,"returning to Ronda resumes the same round and schedules one legal computer reply");
            app.PauseRondaComputerForReview=true;
            int guard=0;
            while(!practice.Closed&&guard++<36)
            {
                if(practice.PublicView.TurnSeat==0)
                {
                    int card=practice.PlayerView.OwnHand[0].Id;yield return DragRondaCard(app,card);
                }
                else {practice.PlayComputer();app.Show(UiRoute.Ronda);yield return null;}
            }
            Check(report,practice.Closed&&practice.PublicView.CapturedCounts[0]+practice.PublicView.CapturedCounts[1]==40&&app.View.Q<Button>("ronda-next")!=null,"native card selection and play controls complete a local round and show its outcome");
            var before=practice.PublicView;yield return Submit(app,"ronda-next");
            Check(report,practice.RoundNumber==2&&practice.PublicView.DealerSeat!=before.DealerSeat&&practice.PublicView.Scores[0]>=before.Scores[0]&&practice.PublicView.Scores[1]>=before.Scores[1],"next Ronda round preserves points and rotates the dealer");
            yield return Submit(app,"ronda-restart");
            Check(report,app.RondaPractice==practice&&app.View.Q<Button>("ronda-restart-confirm")!=null,"restarting Ronda first presents an explicit confirmation");
            yield return Submit(app,"ronda-restart-confirm");
            Check(report,app.RondaPractice!=practice&&app.RondaPractice.RoundNumber==1&&app.RondaPractice.PublicView.Revision==0,"confirmed restart replaces only the local practice session");
        }

        private static string ViewerButton(JalsaApp app,string person)
        {
            return app.View.Query<Button>(className:"wire-audience-person").ToList().FirstOrDefault(b=>b.tooltip!=null&&b.tooltip.EndsWith(" • "+person))?.name??"missing-viewer-"+person;
        }

        private static System.Collections.IEnumerator RoomLayoutChecks(JalsaApp app,Report report)
        {
            Check(report,JalsaApp.ResolveTextDirection("مرحبا 123 / Salut",LanguageDirection.LTR)==LanguageDirection.RTL,"Arabic-first mixed text remains RTL in any locale");
            Check(report,JalsaApp.ResolveTextDirection("Salut 123 / مرحبا",LanguageDirection.RTL)==LanguageDirection.LTR,"French-first mixed text remains LTR in any locale");
            Check(report,JalsaApp.ResolveTextDirection("ID: P6",LanguageDirection.RTL)==LanguageDirection.LTR,"Latin identifiers remain LTR");
            Check(report,JalsaApp.ResolveTextDirection("123 / 456",LanguageDirection.LTR)==LanguageDirection.LTR,"neutral numeric string respects explicit LTR fallback");

            app.ResetSocialPreview();app.SetLanguage(UiLanguage.English);app.Show(UiRoute.LiveRoom);yield return null;yield return null;
            bool circles=true;
            foreach(var mic in app.View.Query<Button>(className:"table-seat-avatar").ToList())circles&=mic.worldBound.width>=43.5f&&mic.worldBound.height>=43.5f&&mic.Q<Label>()==null;
            circles&=app.View.Query<Button>(className:"table-seat-avatar").ToList().Count==4&&app.View.Q("room-mics")?.Query<Button>(className:"wire-mic").ToList().Count==10;
            Check(report,circles&&app.View.Q("wire-request-mic")==null&&app.View.Q(className:"room-info")==null&&app.View.Q("room-chat").Q<Label>(className:"wire-caption")==null,"room uses larger image-only mic circles without redundant room or chat headings");
            bool single=app.View.Q("room-minimize")==null;yield return Submit(app,"room-exit");
            single&=app.View.Q<Button>("room-exit").resolvedStyle.visibility==Visibility.Hidden&&app.View.Query<Button>("room-keep").ToList().Count==1&&app.View.Query<Button>("room-leave").ToList().Count==1;
            yield return Submit(app,"sheet-close");
            Check(report,single&&app.View.Q<Button>("room-exit").resolvedStyle.visibility==Visibility.Visible,"one room exit trigger opens one Keep and Exit choice and restores after closing");
            foreach(int total in new[]{0,10,11,43})
            {
                var ids=app.Preview.Room.AudienceIds;ids.Clear();for(int i=0;i<total;i++)ids.Add("preview-viewer-"+i);
                app.Show(UiRoute.LiveRoom);yield return null;
                var more=app.View.Q<Label>("room-audience-more");
                Check(report,app.View.Query<Button>(className:"wire-audience-person").ToList().Count==Mathf.Min(10,total+1)&&(total+1>10?more!=null&&more.text=="+"+(total+1-10):more==null),"audience row caps at ten and displays exact overflow for "+total+" local fixtures");
            }
            app.Preview.ActiveRoom="room-p2";var viewers=app.Preview.Room.AudienceIds;viewers.Clear();for(int i=0;i<43;i++)viewers.Add("preview-viewer-"+i);
            app.Show(UiRoute.LiveRoom);yield return Submit(app,"chatbar-members");
            Check(report,!app.Preview.MayTakeMic&&app.View.Query<VisualElement>(className:"room-audience-row").ToList().Count==44&&app.View.Q<Label>("room-audience-total").text=="44","a visitor can open the complete scrollable audience list");
            app.ResetSocialPreview();app.Show(UiRoute.LiveRoom);yield return null;
            Check(report,ViewerButton(app,"P1")!="missing-viewer-P1","owner is visible as an unseated spectator");
            yield return Submit(app,"room-guest-mic-0");
            Check(report,app.View.Q("room-person-avatar")!=null&&app.View.Q("room-person-more")!=null&&app.View.Q("room-force-mute")==null&&app.View.Q("sheet-close")==null,"occupied guest opens a mini profile first, without inline actions or close button");
            yield return DragRoomDrawer(app,12);
            Check(report,app.View.Q("room-person-avatar")!=null,"short drawer drag snaps back without dismissal");
            yield return DragRoomDrawer(app,120);
            Check(report,app.View.Q("active-overlay")==null,"downward drawer drag dismisses the profile");
            yield return Submit(app,"room-guest-mic-0");yield return TapRoomDrawerBackdrop(app);
            Check(report,app.View.Q("active-overlay")==null,"outside tap dismisses the profile");
            yield return Submit(app,"room-guest-mic-0");yield return Submit(app,"room-person-avatar");
            Check(report,app.CurrentRoute==UiRoute.PersonProfile&&app.Preview.Person=="P2","mini profile avatar opens the full account directly");
            app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-guest-mic-0");yield return Submit(app,"room-person-more");
            Check(report,app.View.Q("room-force-mute")!=null&&app.View.Q("seat-view-profile")==null&&app.View.Q("room-person-follow")==null&&app.View.Q("room-person-chat")==null&&app.View.Q("seat-invite-game-P2")==null,"three dots retain room actions without duplicate quick actions");
            var sameDrawer=app.View.Q("active-sheet");yield return Submit(app,"room-local-listen-toggle");
            Check(report,app.Preview.Room.LocallySilenced.Contains("P2")&&!app.Preview.Room.ForcedMuted.Contains("P2")&&ReferenceEquals(sameDrawer,app.View.Q("active-sheet")),"listener-only mute is independent and retains drawer");
            yield return Submit(app,"room-local-listen-toggle");yield return Submit(app,"room-force-mute");
            Check(report,app.Preview.Room.ForcedMuted.Contains("P2")&&ReferenceEquals(sameDrawer,app.View.Q("active-sheet")),"owner can force-mute a guest locally without rebuilding drawer");
            yield return Submit(app,"room-force-mute");yield return Submit(app,"room-lower-mic");
            Check(report,!app.Preview.Room.ForcedMuted.Contains("P2")&&app.Preview.Room.MicSeats.SeatOf("P2")==-1&&ViewerButton(app,"P2")!="missing-viewer-P2","allow mic and move guest to audience are independent actions");
            yield return Submit(app,ViewerButton(app,"P2"));yield return Submit(app,"room-person-more");yield return Submit(app,"room-kick-day");yield return Submit(app,"room-confirm-moderation");
            Check(report,app.Preview.Room.IsRestricted("P2",System.DateTimeOffset.UtcNow.ToUnixTimeSeconds())&&ViewerButton(app,"P2")=="missing-viewer-P2","24-hour exclusion removes participant and blocks local return");
            yield return Submit(app,"room-settings");yield return Submit(app,"room-settings-restrictions");yield return Submit(app,"room-lift-P2");yield return Submit(app,"room-return-P2");
            Check(report,!app.Preview.Room.AbsentParticipants.Contains("P2")&&!app.Preview.Room.RoomRestrictions.ContainsKey("P2"),"lifting restriction permits explicit simulated return");
            yield return Submit(app,"sheet-close");yield return Submit(app,ViewerButton(app,"P2"));yield return Submit(app,"room-person-more");yield return Submit(app,"room-ban-person");yield return Submit(app,"room-confirm-moderation");
            Check(report,app.Preview.Room.RoomRestrictions.TryGetValue("P2",out long ban)&&ban==long.MaxValue,"permanent exclusion has no automatic expiry");
            yield return Submit(app,"room-settings");yield return Submit(app,"room-settings-restrictions");yield return Submit(app,"room-lift-P2");yield return Submit(app,"room-return-P2");yield return Submit(app,"sheet-close");
            yield return Submit(app,ViewerButton(app,"P2"));yield return Submit(app,"room-person-more");yield return Submit(app,"room-remove-person");yield return Submit(app,"room-confirm-moderation");
            Check(report,app.Preview.Room.AbsentParticipants.Contains("P2")&&!app.Preview.Room.IsRestricted("P2",System.DateTimeOffset.UtcNow.ToUnixTimeSeconds()),"remove has no re-entry restriction");
            app.Preview.Room.RoomRestrictions["P2"]=100;
            Check(report,app.Preview.Room.IsRestricted("P2",99)&&!app.Preview.Room.IsRestricted("P2",100),"temporary restriction expires at its UTC boundary");
            app.ResetSocialPreview();app.PauseRondaComputerForReview=true;app.ResetRondaPracticeForReview();app.Show(UiRoute.Ronda);yield return Submit(app,"ronda-layout");yield return Submit(app,"ronda-mode-4");
            Check(report,app.RondaPractice.PlayerCount==4&&app.RondaPractice.RoundNumber==1&&app.Preview.Room.GameSeats.OccupiedCount==2&&!app.Preview.Room.GameSeats.Playing,"four-player selector opens a local lobby with two vacant chairs");
            app.ResetRondaPracticeForReview(players:4);app.Show(UiRoute.Ronda);yield return null;yield return null;
            bool imageOnly=true;foreach(var seat in app.View.Query<Button>(className:"ronda-seat-avatar").ToList())imageOnly&=seat.Q<RoomGlyph>()?.Icon==RoomIcon.Avatar&&seat.Q<Label>()==null;
            Check(report,imageOnly&&app.View.Query<Button>(className:"ronda-seat-avatar").ToList().Count==4&&app.View.Query<VisualElement>(className:"ronda-back").ToList().Count==9&&app.View.Q("ronda-opponent-backs").Q<Image>()==null,"four neutral avatar seats show score and collected groups while all three other hands stay face down");
            var own=app.View.Q("ronda-hand").Query<Button>().ToList();
            Check(report,own.Count==3&&own[0].worldBound.Overlaps(own[1].worldBound)&&own[1].worldBound.Overlaps(own[2].worldBound)&&own[0].worldBound.yMin>=app.View.Q("ronda-felt-surface").worldBound.yMax-2,"local hand is fanned beside its seat and outside the community surface");
            var session=app.RondaPractice;yield return DragRondaCard(app,session.PlayerView.OwnHand[0].Id);
            app.PauseRondaComputerForReview=false;app.Show(UiRoute.Ronda);yield return new WaitForSeconds(2.5f);
            Check(report,session.PublicView.Revision==4&&session.PublicView.TurnSeat==0,"three scheduled computer seats return the turn to the local player without duplicate moves");
            app.PauseRondaComputerForReview=true;app.ResetSocialPreview();app.ResetRondaPracticeForReview();
        }

        private static void PrepareTableFrame(JalsaApp app,string variant)
        {
            app.ResetSocialPreview();app.PauseRondaComputerForReview=true;var room=app.Preview.Room;
            room.Lobby=new Jalsa.Rules.Sessions.TableLobby("P1");room.GameSeats=room.Lobby.Seats;
            room.GameSeats.Provision(new[]{"P1","P2","P3","P4","P5"},new string[0]);
            int count=variant=="TableTwo"||variant=="TableRondaSeatOne"?2:variant=="TableThree"?3:4;
            string[] people=variant=="TableRondaSeatOne"?new[]{"P2","P1"}:new[]{"P1","P2","P3","P4"};
            int[] corners=count==2?new[]{0,2}:count==3?new[]{0,1,2}:new[]{0,1,2,3};
            for(int i=0;i<count;i++)room.GameSeats.TakeOpenSeat(people[i],corners[i],true,0);
            room.Game=variant=="TableRondaSeatOne"?UiRoute.Ronda:UiRoute.Parchisi;room.Lobby.Select("P1",JalsaApp.GameKey(room.Game));
        }
        private static System.Collections.IEnumerator ConfirmTableFrame(JalsaApp app,bool choose=true)
        {
            if(choose){app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-start");}
            foreach(string id in app.Preview.Room.Lobby.Proposal.Players.ToArray())yield return Submit(app,"table-ready-"+id);
            yield return Submit(app,"table-start-confirm");
        }
        private static bool LobbyStartVisible(JalsaApp app)
        {
            var button=app.View.Q<Button>("room-start");
            return button!=null&&button.resolvedStyle.display!=DisplayStyle.None;
        }
        private static System.Collections.IEnumerator TableLobbyChecks(JalsaApp app,Report report)
        {
            app.ResetSocialPreview();app.SetLanguage(UiLanguage.English);app.Show(UiRoute.LiveRoom);yield return null;yield return null;
            var room=app.Preview.Room;var lobby=room.Lobby;
            Check(report,lobby.Game==null&&room.GameSeats.OccupiedCount==0&&app.View.Query<Button>(className:"table-seat-avatar").ToList().Count==4&&app.View.Query<Button>(className:"table-game-tile").ToList().Count==7&&!LobbyStartVisible(app)&&app.View.Q("ronda-hand")==null,"room entry opens four vacant corners and seven games without dealing or starting");
            yield return Submit(app,"table-game-parchisi");
            Check(report,lobby.Game=="parchisi"&&!lobby.Playing&&room.GameSeats.OccupiedCount==0&&!LobbyStartVisible(app),"selecting a game does not create players or start a match");
            yield return Submit(app,"table-player-0");yield return Submit(app,"table-take-seat");yield return Submit(app,"room-voice-toggle");
            Check(report,room.GameSeats.SeatOf("P1")==0&&!room.LocalMicMuted&&!app.Preview.SelfOnMic&&!LobbyStartVisible(app)&&app.View.Q("table-player-0").Query<RoomGlyph>().ToList().Any(g=>g.Icon==RoomIcon.Mic),"one corner combines player identity and mute state without admitting a separate guest microphone");
            yield return Submit(app,"table-player-2");yield return Submit(app,"seat-picker-P4");bool pending=room.GameSeats.SeatOf("P4")<0;yield return Submit(app,"seat-preview-game-P4");yield return Submit(app,"seat-accept-game");
            Check(report,pending&&room.GameSeats.SeatOf("P4")==2&&LobbyStartVisible(app),"a corner invitation requires recipient consent before the player enables a legal start");
            yield return ConfirmTableFrame(app);
            var a=app.View.Q("table-corner-0").worldBound;var b=app.View.Q("table-corner-2").worldBound;
            Check(report,app.CurrentRoute==UiRoute.Parchisi&&app.View.Query<Button>(className:"table-seat-avatar").ToList().Count==2&&a.center.x>b.center.x&&a.center.y>b.center.y,"two-player Parchisi uses only bottom-right and top-left chairs");
            PrepareTableFrame(app,"TableThree");app.Show(UiRoute.LiveRoom);yield return ConfirmTableFrame(app);
            Check(report,app.Preview.Room.Lobby.Proposal.Mode==Jalsa.Rules.Sessions.TableMode.Individuals&&app.Preview.Room.GameSeats.Capacity==3&&app.View.Query<Button>(className:"table-seat-avatar").ToList().Count==3&&app.View.Q("ronda-hand")==null,"three-player Parchisi opens an explicit individual preview with three people, not six");
            PrepareTableFrame(app,"TableFour");app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-start");
            Check(report,app.View.Q("table-mode-Teams")!=null&&app.View.Q("table-mode-Individuals")!=null&&!app.Preview.Room.Lobby.Playing,"four-player Parchisi asks teams versus individuals before starting");
            yield return Submit(app,"table-mode-Teams");yield return ConfirmTableFrame(app,false);
            Check(report,app.Preview.Room.Lobby.Proposal.Mode==Jalsa.Rules.Sessions.TableMode.Teams&&app.Preview.Room.MatchCorners.SequenceEqual(new[]{0,1,2,3})&&app.View.Query<Button>(className:"table-seat-avatar").ToList().Count==4,"team preview retains opposite partners in four fixed physical corners");
            PrepareTableFrame(app,"TableFour");app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-start");yield return Submit(app,"table-mode-Individuals");yield return ConfirmTableFrame(app,false);
            Check(report,app.Preview.Room.Lobby.Proposal.Mode==Jalsa.Rules.Sessions.TableMode.Individuals&&app.Preview.Room.GameSeats.Capacity==4,"the alternative four-player Parchisi preview keeps four independent participants");
            PrepareTableFrame(app,"TableThree");app.Show(UiRoute.LiveRoom);yield return Submit(app,"table-game-hez2");yield return Submit(app,"room-start");
            Check(report,app.View.Q("table-mode-Teams")==null&&app.Preview.Room.Lobby.Proposal.Mode==Jalsa.Rules.Sessions.TableMode.Individuals&&app.View.Q("table-start-confirm")!=null,"Hez2 with three players proposes individuals without an invented teams mode");
            app.Show(UiRoute.LiveRoom);yield return Submit(app,"table-game-touti");bool blocked=!LobbyStartVisible(app);yield return Submit(app,"table-game-chess");
            Check(report,blocked&&!LobbyStartVisible(app)&&app.Preview.Room.GameSeats.OccupiedCount==3,"Touti with three and chess with excess players cannot start or silently evict occupants");
            PrepareTableFrame(app,"TableTwo");app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-start");yield return Submit(app,"table-ready-P1");yield return Submit(app,"table-ready-P2");
            room=app.Preview.Room;room.GameSeats.Leave("P2",(long)(Time.realtimeSinceStartupAsDouble*1000));yield return Submit(app,"table-start-confirm");
            Check(report,app.CurrentRoute==UiRoute.LiveRoom&&!room.Lobby.Playing,"a participant leaving after agreement invalidates the stale start button");
            PrepareTableFrame(app,"TableRondaSeatOne");app.Show(UiRoute.LiveRoom);yield return ConfirmTableFrame(app);
            var session=app.RondaPractice;while(session.PublicView.TurnSeat!=session.LocalSeat)session.PlayComputer();app.Show(UiRoute.Ronda);yield return null;yield return null;
            int revision=(int)session.PublicView.Revision;yield return DragRondaCard(app,session.PlayerView.OwnHand[0].Id);
            Check(report,session.LocalSeat==1&&app.Preview.Room.GameSeats.SeatOf("P1")==1&&app.View.Q<Button>("ronda-player-0").tooltip=="P2"&&session.PublicView.Revision==revision+1&&app.View.Query<Button>(className:"ronda-own-card").ToList().Count==2,"Ronda maps local seat one to its own private hand and drag command rather than assuming seat zero");
            yield return Submit(app,"table-back-lobby");yield return Submit(app,"table-return-confirm");
            Check(report,app.CurrentRoute==UiRoute.LiveRoom&&!app.Preview.Room.Lobby.Playing&&app.Preview.Room.Lobby.Game==null&&app.Preview.Room.GameSeats.OccupiedCount==2&&app.Preview.Room.Practice==null,"returning to game selection preserves seated people and stops the practice");
            app.ResetSocialPreview();app.Preview.ActiveRoom="room-p2";app.Show(UiRoute.LiveRoom);yield return null;
            Check(report,!app.View.Q<Button>("table-game-ronda").enabledSelf&&!LobbyStartVisible(app),"a visitor cannot select the room game or start its table");
            PrepareTableFrame(app,"TableTwo");app.Show(UiRoute.LiveRoom);app.Preview.Room.GameSeats.Invite("P1","P3",1,(long)(Time.realtimeSinceStartupAsDouble*1000));yield return Submit(app,"room-start");
            Check(report,app.Preview.Room.Lobby.Proposal==null&&!app.Preview.Room.Lobby.Playing,"pending chair invitations cannot be silently discarded by starting a smaller match");
            app.ResetSocialPreview();app.Show(UiRoute.LiveRoom);yield return Submit(app,"table-game-chess");yield return Submit(app,"table-player-0");yield return Submit(app,"table-take-seat");yield return Submit(app,ViewerButton(app,"P4"));yield return Submit(app,"seat-invite-game-P4");
            Check(report,app.Preview.Room.GameSeats.View(2).InvitedPerson=="P4"&&app.Preview.Room.GameSeats.View(1).InvitedPerson==null,"a two-player game invitation reserves the allowed opposite chair, not a hidden third slot");
            PrepareTableFrame(app,"TableThree");app.Show(UiRoute.LiveRoom);yield return Submit(app,"table-game-ronda");yield return ConfirmTableFrame(app);
            Check(report,app.CurrentRoute==UiRoute.Ronda&&app.Preview.Room.Practice==null&&app.View.Q("ronda-hand")==null&&app.View.Query<Button>(className:"table-seat-avatar").ToList().Count==3,"documented three-player Ronda remains an explicit preview without launching the two-player engine");
            app.ResetSocialPreview();app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-guest-mic-2");
            Check(report,app.Preview.SelfOnMic&&app.Preview.Room.GameSeats.OccupiedCount==0&&!LobbyStartVisible(app),"a visible guest microphone does not count as a player or enable game start");
            yield return Submit(app,"room-guest-mic-2");yield return Submit(app,"room-person-more");yield return Submit(app,"mic-leave-slot");
            Check(report,!app.Preview.SelfOnMic&&app.Preview.Room.MicSeats.SeatOf("P1")<0&&app.Preview.Room.GameSeats.OccupiedCount==0,"leaving a visible guest microphone preserves the game roster");
            PrepareTableFrame(app,"TableRondaSeatOne");app.Show(UiRoute.LiveRoom);yield return ConfirmTableFrame(app);var ownSession=app.RondaPractice;
            app.Preview.ActiveRoom="room-p2";app.ResetRondaPracticeForReview(seed:41);var otherSession=app.RondaPractice;app.Preview.ActiveRoom="own";app.Show(UiRoute.Ronda);yield return null;
            Check(report,!object.ReferenceEquals(ownSession,otherSession)&&object.ReferenceEquals(ownSession,app.RondaPractice)&&app.RondaPractice.LocalSeat==1,"room switching restores the correct per-room practice and local private-seat mapping");
            app.ResetSocialPreview();app.Preview.ActiveRoom="room-p2";app.Preview.ListeningRoom="room-p2";app.Show(UiRoute.Home);yield return Submit(app,"game-ronda");yield return Submit(app,"setup-practice");
            bool switchRequired=app.Preview.ActiveRoom=="room-p2"&&app.Preview.ListeningRoom=="room-p2"&&app.View.Q("room-switch-confirm")!=null;yield return Submit(app,"room-switch-confirm");
            Check(report,switchRequired&&app.Preview.ActiveRoom=="own"&&app.Preview.ListeningRoom=="own"&&app.CurrentRoute==UiRoute.Ronda,"explicit practice respects the existing one-room session switch before entering the owned room");
            PrepareTableFrame(app,"TableRondaSeatOne");app.Preview.ListeningRoom="own";app.Show(UiRoute.LiveRoom);yield return ConfirmTableFrame(app);ownSession=app.RondaPractice;
            app.Show(UiRoute.Home);yield return Submit(app,"game-chess");yield return Submit(app,"setup-practice");
            Check(report,app.CurrentRoute==UiRoute.Ronda&&object.ReferenceEquals(ownSession,app.RondaPractice)&&app.Preview.Room.Lobby.Playing&&!app.View.Q<Button>("ronda-layout").enabledSelf&&!app.View.Q<Button>("ronda-restart").enabledSelf,"a Home practice shortcut cannot silently replace an agreed active lobby match");
            app.ResetSocialPreview();app.ResetRondaPracticeForReview();
        }
        private static System.Collections.IEnumerator RoomChromeChecks(JalsaApp app,Report report)
        {
            app.ResetSocialPreview();app.SetLanguage(UiLanguage.English);app.Show(UiRoute.LiveRoom);yield return null;yield return null;
            var texture=UiArtwork.Load<Texture2D>("JalsaRoomV1/garden");
            var importer=UnityEditor.AssetImporter.GetAtPath(UnityEditor.AssetDatabase.GetAssetPath(texture)) as UnityEditor.TextureImporter;
            Check(report,texture!=null&&texture.width<=1024&&texture.height<=1024&&importer!=null&&!importer.mipmapEnabled&&!importer.isReadable&&importer.npotScale==UnityEditor.TextureImporterNPOTScale.None&&app.View.Q("room-exit").Q<RoomGlyph>()?.Icon==RoomIcon.Power,"room background uses bounded non-readable NPOT art and original line toolbar icons");
            var room=app.Preview.Room;var input=app.View.Q<TextField>("room-chat-input");yield return Submit(app,"room-chat-send");
            Check(report,input.maxLength==300&&input.textEdition.placeholder.Length>0&&room.Chat.Messages.Count==0&&app.View.Q("room-chat-send").resolvedStyle.display==DisplayStyle.None,"empty inline room draft has a placeholder and cannot create a local preview message");
            input.value="  مرحبا 123 / Salut  ";input.Focus();yield return null;
            Check(report,app.View.Q("room-gift").resolvedStyle.display==DisplayStyle.None&&app.View.Q("room-tools").resolvedStyle.display==DisplayStyle.None,"focused composer hides side tools");app.Show(UiRoute.LiveRoom);yield return null;yield return null;
            var restored=app.View.Q<TextField>("room-chat-input");var focus=app.View.panel.focusController.focusedElement as VisualElement;
            bool retained=restored.value==room.ChatDraft&&focus!=null&&(focus==restored||restored.Contains(focus));
            app.Preview.ActiveRoom="room-p2";app.Show(UiRoute.LiveRoom);yield return null;bool separate=app.View.Q<TextField>("room-chat-input").value=="";
            app.Preview.ActiveRoom="own";app.Show(UiRoute.LiveRoom);yield return null;
            Check(report,retained&&separate&&app.View.Q<TextField>("room-chat-input").value=="  مرحبا 123 / Salut  ","mixed-language room drafts survive redraw and remain isolated per preview room");
            restored=app.View.Q<TextField>("room-chat-input");
            yield return Submit(app,"room-chat-send");
            Check(report,room.Chat.Messages.Count==1&&room.Chat.Messages[0].Text=="مرحبا 123 / Salut"&&app.Preview.Rooms.Find(r=>r.Id=="room-p2").Chat.Messages.Count==0&&app.View.Q<Label>(className:"room-chat-preview-tag")!=null&&room.ChatDraft==""&&app.View.Q("room-gift").resolvedStyle.display!=DisplayStyle.None,"room send creates only a tagged local preview and clears its draft without cross-room delivery");
            Check(report,ReferenceEquals(restored,app.View.Q<TextField>("room-chat-input")),"send keeps the same room composer tree");
            var history=app.View.Q<ScrollView>("room-chat-history");
            Check(report,history!=null&&history.contentContainer.childCount==room.Chat.Messages.Count+2&&history.Q<Label>("room-chat-rules")!=null&&history.Q<Label>("room-chat-welcome")!=null,"system notes are separate from messages and preserve the model capacity");
            var sent=room.Chat.Messages[0];
            Check(report,app.View.Q("room-chat-message-"+sent.Id+"-reply")==null,"no duplicate reply action on a message");
            restored.value="draft stays";yield return Submit(app,ViewerButton(app,"Demo-04"));yield return Submit(app,"room-person-mention");yield return null;
            Check(report,room.ChatMentionTarget=="Demo-04"&&restored.value=="draft stays"&&app.View.Q<Label>("room-chat-mention-prefix")?.text.StartsWith("@Karim")==true&&ReferenceEquals(restored,app.View.Q<TextField>("room-chat-input")),"profile mention preserves native composer and existing draft");
            yield return Submit(app,"room-chat-mention-clear");restored.value="";restored.Blur();yield return null;
            Check(report,room.ChatMentionTarget==null&&room.Chat.Messages.Count==1,"cancel mention does not send a message");
            restored.Focus();restored.value="@Kar";yield return null;
            Check(report,app.View.Q("room-mention-suggestion-Demo-04")!=null,"typed mention opens matching room participant list");
            yield return Submit(app,"room-mention-suggestion-Demo-04");
            Check(report,room.ChatMentionTarget=="Demo-04"&&restored.value=="","typed suggestion selects the same stable ID without sending");
            yield return Submit(app,"room-chat-mention-clear");restored.Blur();yield return null;
            yield return Submit(app,"room-daily-tasks");
            Check(report,app.View.Q(className:"tasks-reference")!=null,"room calendar opens the existing daily-task preview");
            yield return Submit(app,"sheet-close");yield return Submit(app,"room-gift");
            Check(report,app.View.Q("active-sheet")!=null&&app.View.Q("gift-send")==null&&app.View.Q("gift-purchase")==null&&room.Chat.Messages.Count==1,"gift icon opens a descriptive preview without a delivery or purchase action");
            app.Preview.ActiveRoom="room-p2";app.Preview.SelfOnMic=false;app.Show(UiRoute.LiveRoom);bool blocked=!app.Preview.SelfOnMic&&app.View.Q("room-voice-toggle")==null;
            app.Preview.ActiveRoom="own";app.Show(UiRoute.LiveRoom);bool staysOff=!app.Preview.SelfOnMic&&app.View.Q("room-voice-toggle")==null;
            yield return Submit(app,"room-guest-mic-2");yield return Submit(app,"room-voice-toggle");bool open=app.Preview.SelfOnMic&&!app.Preview.Room.LocalMicMuted;yield return Submit(app,"room-voice-toggle");
            Check(report,blocked&&staysOff&&open&&app.Preview.SelfOnMic&&app.Preview.Room.LocalMicMuted,"footer microphone only toggles mute on an existing seat and never joins or leaves it");
            app.ResetSocialPreview();app.Show(UiRoute.LiveRoom);
            app.OpenMicSettingsForReview(2);yield return new WaitForSecondsRealtime(.24f);
            var stableSheet=app.View.Q("active-sheet");var stableOverlay=app.View.Q("active-overlay");var stableTable=app.View.Q("shared-room-table");var stableSwitch=app.View.Q("room-mic-lock-switch");
            yield return Submit(app,"mic-lock-slot");
            Check(report,stableSheet!=null&&stableSwitch!=null&&app.Preview.Room.MicSeats.IsLocked(2)&&app.View.Q("mic-take-slot")==null&&app.View.Q("active-sheet")==stableSheet&&app.View.Q("active-overlay")==stableOverlay&&app.View.Q("shared-room-table")==stableTable&&app.View.Q("room-mic-lock-switch")==stableSwitch&&stableSwitch.ClassListContains("room-mic-switch-on")&&app.View.Q("room-guest-mic-2").Query<RoomGlyph>().ToList().Any(g=>g.Icon==RoomIcon.Lock),"lock updates the same switch, drawer, overlay and room table without navigation");
            yield return Submit(app,"mic-lock-slot");
            Check(report,!app.Preview.Room.MicSeats.IsLocked(2)&&app.View.Q("active-sheet")==stableSheet&&app.View.Q("room-mic-lock-switch")==stableSwitch&&!stableSwitch.ClassListContains("room-mic-switch-on"),"unlock is an in-place update without replaying drawer animation");
            yield return TapRoomDrawerBackdrop(app);yield return Submit(app,"room-guest-mic-2");
            Check(report,app.View.Q("active-sheet")==null&&app.View.Q("room-voice-toggle")!=null&&app.Preview.Room.LocalMicMuted&&app.Preview.Room.MicSeats.SeatOf("P1")==2,"owner short tap directly joins open guest mic muted, with no intermediate drawer");
            yield return Submit(app,"room-guest-mic-3");
            Check(report,app.Preview.Room.MicSeats.SeatOf("P1")==2&&app.View.Q("mic-lock-slot")!=null&&app.View.Q("mic-take-slot")==null,"already seated owner can manage another vacant mic without duplicating admission");
            app.ResetSocialPreview();app.Show(UiRoute.LiveRoom);app.OpenMicSettingsForReview(2);yield return new WaitForSecondsRealtime(.24f);yield return Submit(app,"mic-lock-slot");
            yield return TapRoomDrawerBackdrop(app);yield return Submit(app,"room-guest-mic-2");
            Check(report,app.Preview.Room.MicSeats.SeatOf("P1")<0&&app.View.Q("mic-lock-slot")!=null,"locked mic remains unavailable for direct self-join even to owner");
            yield return Submit(app,"mic-open-invite");
            var micPicker=app.View.Q("room-mic-invite-list");var micRoster=app.Preview.Room.MicSeats;
            bool eligible=micPicker!=null&&micPicker.Q("mic-viewer-P4")!=null&&micPicker.Q("mic-viewer-P5")!=null&&micPicker.Q("mic-viewer-P2")==null&&micPicker.Q("mic-viewer-P3")==null&&micPicker.Q("mic-viewer-P1")==null;
            yield return Submit(app,"mic-invite-P4");yield return Submit(app,"mic-invite-P5");
            Check(report,eligible&&app.View.Q("room-mic-invite-list")==micPicker&&micRoster.View(2).Person==null&&micRoster.Invitations.Count(v=>v.Seat==2&&v.Status==Jalsa.Rules.Sessions.SeatInviteStatus.Pending)==2&&app.View.Q<Button>("mic-invite-P4")?.enabledSelf==false,"locked mic spectator picker permits competing non-reserving invites and keeps the list open");
            yield return Submit(app,"mic-invite-back");Check(report,app.View.Q("mic-lock-slot")!=null&&app.View.Q("mic-take-slot")==null,"back returns to the same locked mic settings");
            yield return TapRoomDrawerBackdrop(app);yield return Submit(app,ViewerButton(app,"P5"));yield return Submit(app,"room-person-more");yield return Submit(app,"seat-preview-mic-P5");yield return Submit(app,"seat-accept-mic");
            Check(report,micRoster.View(2).Person=="P5"&&micRoster.Invitations.Any(v=>v.Target=="P4"&&v.Status==Jalsa.Rules.Sessions.SeatInviteStatus.Cancelled),"first accepted mic invite wins and invalidates other invitations");
            app.ResetSocialPreview();app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-guest-mic-0");yield return Submit(app,"room-person-more");
            Check(report,app.View.Q("mic-lock-occupied")==null&&app.View.Q("room-force-mute")!=null,"person actions no longer duplicate seat lock");
            yield return TapRoomDrawerBackdrop(app);app.OpenMicSettingsForReview(0);yield return new WaitForSecondsRealtime(.24f);
            var occupiedSheet=app.View.Q("active-sheet");yield return Submit(app,"mic-lock-slot");
            Check(report,app.Preview.Room.MicSeats.IsLocked(0)&&app.View.Q("active-sheet")==occupiedSheet&&app.View.Q("mic-open-invite")==null,"occupied lock stays with mic settings and does not rebuild");
            app.ResetSocialPreview();app.Show(UiRoute.Requests);yield return null;
            Check(report,app.View.Q("membership-accept-room-p2")!=null&&app.View.Q("membership-accept-room-p5-Admin")!=null&&app.View.Q("membership-accept-room-p3-SuperAdmin")!=null,"role invitations use Notifications center");
            yield return Submit(app,"membership-accept-room-p5-Admin");app.Preview.ActiveRoom="room-p5";app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-tools");
            Check(report,app.Preview.Room.Staff("P1")&&app.View.Q("room-tools-restrictions")!=null&&app.View.Q<Button>("table-game-chess")?.enabledSelf==true&&app.View.Q("room-tools-settings")==null,"accepted admin uses direct table selection and can manage restrictions but not identity");
            app.ResetSocialPreview();app.Show(UiRoute.LiveRoom);yield return Submit(app,ViewerButton(app,"Demo-04"));yield return Submit(app,"room-person-mention");yield return null;
            var mentionInput=app.View.Q<TextField>("room-chat-input");mentionInput.value="مرحبا";yield return Submit(app,"room-chat-send");
            var tagged=app.Preview.Room.Chat.Messages.LastOrDefault();
            Check(report,tagged!=null&&tagged.MentionTarget=="Demo-04"&&tagged.Text=="مرحبا"&&tagged.ReplyId==0&&app.Preview.Room.ChatMentionTarget==null,"sent mention stores stable target and no quoted reply");
            if(tagged!=null){yield return Submit(app,"room-chat-message-"+tagged.Id+"-mention");Check(report,app.View.Q<Label>("room-person-name")?.text.StartsWith("Karim")==true,"sent yellow mention opens correct mini profile");}
            app.ResetSocialPreview();
        }

        private static System.Collections.IEnumerator RoomSeatAndDragChecks(JalsaApp app,Report report)
        {
            app.ResetSocialPreview();app.PauseRondaComputerForReview=true;app.ResetRondaPracticeForReview();app.Show(UiRoute.Ronda);yield return null;yield return null;
            int card=app.RondaPractice.PlayerView.OwnHand[0].Id;
            yield return DragRondaCard(app,card,outside:true);
            Check(report,app.RondaPractice.PublicView.Revision==0&&app.View.Q("ronda-drag-ghost")==null,"a card released outside the play zone returns without issuing a move");
            yield return DragRondaCard(app,card,cancel:true);
            Check(report,app.RondaPractice.PublicView.Revision==0&&app.View.Q("ronda-drag-ghost")==null&&app.View.Query<Button>(className:"ronda-selected").ToList().Count==0,"pointer cancellation removes drag art and restores the original hand");
            var held=app.View.Q<Button>("ronda-hand-"+card);yield return DragRondaCard(app,card,hold:true);app.RondaPractice.Play(new Jalsa.Rules.Cards.SpanishCard(card));
            using(var e=PointerUpEvent.GetPooled(new Event{type=EventType.MouseUp,button=0,mousePosition=app.View.Q("ronda-center").worldBound.center})){e.target=held;held.SendEvent(e);}
            yield return null;
            Check(report,app.RondaPractice.PublicView.Revision==1&&app.View.Q("ronda-drag-ghost")==null,"a stale drag cannot issue a second move after its captured revision changes");
            app.ResetRondaPracticeForReview();app.Show(UiRoute.Ronda);yield return null;yield return DragRondaCard(app,app.RondaPractice.PlayerView.OwnHand[0].Id,hold:true);app.Show(UiRoute.Home);yield return null;
            Check(report,app.RondaPractice.PublicView.Revision==0&&app.View.Q("ronda-drag-ghost")==null,"navigation cancels captured card dragging without playing");
            app.Show(UiRoute.Ronda);yield return null;yield return DragRondaCard(app,app.RondaPractice.PlayerView.OwnHand[0].Id,hold:true);yield return Submit(app,"room-tools");
            Check(report,app.RondaPractice.PublicView.Revision==0&&app.View.Q("ronda-drag-ghost")==null&&app.View.Q("active-sheet")!=null,"opening a sheet cancels an active drag without leaving a ghost");
            yield return Submit(app,"sheet-close");held=app.View.Q<Button>("ronda-hand-"+app.RondaPractice.PlayerView.OwnHand[0].Id);
            using(var e=KeyDownEvent.GetPooled(new Event{type=EventType.KeyDown,keyCode=KeyCode.Return})){e.target=held;held.SendEvent(e);}yield return null;
            Check(report,app.RondaPractice.PublicView.Revision==1&&app.View.Q("ronda-play")==null,"focused-card Enter is a keyboard alternative without a touch confirmation button");
            app.ResetRondaLobbyForReview();app.Show(UiRoute.Ronda);yield return null;yield return Submit(app,"ronda-player-2");yield return Submit(app,"seat-picker-P4");
            var roster=app.Preview.Room.GameSeats;
            Check(report,roster.OccupiedCount==2&&roster.View(2).InvitedPerson=="P4"&&roster.View(2).Person==null,"a game invitation reserves an empty chair without adding a player before consent");
            yield return Submit(app,"seat-preview-game-P4");yield return Submit(app,"seat-accept-game");
            yield return Submit(app,"ronda-player-3");yield return Submit(app,"seat-picker-P5");yield return Submit(app,"seat-preview-game-P5");yield return Submit(app,"seat-accept-game");yield return Submit(app,"ronda-start-seats");
            Check(report,roster.Ready&&roster.Playing&&roster.SeatOf("P4")==2&&roster.SeatOf("P5")==3,"two accepted preview invitations fill a four-seat lobby and enable its explicit start");
            yield return Submit(app,"room-guest-mic-1");
            Check(report,app.View.Q<Button>("seat-invite-game-P3")?.enabledSelf==false&&roster.Invite("P1","P3",0,0)==0&&roster.OccupiedCount==4,"a full table disables another participant invitation and rejects an occupied-slot claim");
            app.Preview.ActiveRoom="room-p2";app.Preview.Room.Joined=true;app.ResetRondaLobbyForReview();app.Show(UiRoute.Ronda);yield return Submit(app,ViewerButton(app,"P4"));bool member=app.View.Q<Button>("seat-invite-game-P4")?.enabledSelf==true;
            app.Preview.Room.Joined=false;app.Show(UiRoute.Ronda);yield return Submit(app,ViewerButton(app,"P4"));
            Check(report,member&&app.View.Q<Button>("seat-invite-game-P4")?.enabledSelf==false&&app.View.Q<Button>("ronda-layout")?.enabledSelf==false&&app.View.Q<Button>("ronda-restart")?.enabledSelf==false,"accepted members may invite game players; ordinary visitors cannot, and only the owner changes capacity or restarts");
            app.ResetSocialPreview();app.ResetRondaLobbyForReview();app.Show(UiRoute.Ronda);yield return Submit(app,ViewerButton(app,"P4"));yield return Submit(app,"room-person-more");yield return Submit(app,"seat-invite-mic-P4");
            bool waits=app.Preview.Room.MicSeats.SeatOf("P4")==-1;yield return Submit(app,"seat-preview-mic-P4");yield return Submit(app,"seat-accept-mic");
            Check(report,waits&&app.Preview.Room.MicSeats.SeatOf("P4")>=0&&app.Preview.Room.GameSeats.SeatOf("P4")==-1&&!app.Preview.SelfOnMic,"spectator microphone invitation requires consent and does not grant a game chair or the local microphone");
            app.ResetRondaPracticeForReview(players:4);app.Show(UiRoute.Ronda);yield return Submit(app,"ronda-player-2");yield return Submit(app,"room-person-more");yield return Submit(app,"seat-demo-leave");yield return Submit(app,"ronda-player-2");yield return Submit(app,"seat-picker-P5");yield return Submit(app,"seat-preview-game-P5");yield return Submit(app,"seat-accept-game");
            roster=app.Preview.Room.GameSeats;bool queued=roster.View(2).Person==null&&roster.View(2).NextPerson=="P5"&&roster.View(2).BotUntilBoundary;
            FinishRondaPractice(app);app.Show(UiRoute.Ronda);yield return null;
            Check(report,queued&&roster.View(2).Person=="P5"&&roster.View(2).NextPerson==null,"mid-round replacement stays queued behind the computer and enters only at the round boundary");
            app.ResetRondaPracticeForReview();app.Show(UiRoute.Ronda);yield return Submit(app,"ronda-player-0");yield return Submit(app,"room-person-more");yield return Submit(app,"seat-demo-leave");
            bool hidden=app.View.Query<Button>(className:"ronda-own-card").ToList().Count==0;
            app.PauseRondaComputerForReview=false;app.Show(UiRoute.Ronda);yield return new WaitForSeconds(.85f);app.PauseRondaComputerForReview=true;app.Show(UiRoute.Ronda);
            Check(report,hidden&&app.RondaPractice.PublicView.Revision==1&&app.View.Query<Button>(className:"ronda-own-card").ToList().Count==0,"leaving the local game seat hides its private hand and lets the computer cover its turn");
            app.ResetRondaPracticeForReview();app.Show(UiRoute.Ronda);yield return Submit(app,"ronda-player-0");yield return Submit(app,"room-person-more");yield return Submit(app,"seat-demo-connection");
            hidden=app.View.Query<Button>(className:"ronda-own-card").ToList().Count==0&&app.Preview.Room.GameSeats.View(0).Disconnected;
            yield return Submit(app,"ronda-player-0");yield return Submit(app,"room-person-more");yield return Submit(app,"seat-demo-connection");
            Check(report,hidden&&!app.Preview.Room.GameSeats.View(0).Disconnected&&app.View.Query<Button>(className:"ronda-own-card").ToList().Count==3,"a simulated local disconnect hides the hand and a timely same-identity reconnect restores it");
            app.ResetSocialPreview();app.ResetRondaPracticeForReview();
        }

        private static System.Collections.IEnumerator SocialChecks(JalsaApp app,Report report)
        {
            app.ResetSocialPreview();app.SetLanguage(UiLanguage.English);
            var state=app.Preview;
            state.Person="P3";app.Show(UiRoute.Conversation);yield return null;
            Check(report,app.View.Q("dm-send")==null&&app.View.Q("dm-locked")!=null,"unrelated contacts cannot compose private messages");
            state.Contact.Following=true;app.Show(UiRoute.Conversation);yield return null;
            Check(report,app.View.Q("dm-send")==null,"one-way outgoing follow does not unlock private chat");
            state.Person="P4";app.Show(UiRoute.Conversation);yield return null;
            Check(report,app.View.Q("dm-send")==null,"one-way incoming follow does not unlock private chat");
            app.Show(UiRoute.PersonProfile);yield return Submit(app,"fp-follow");app.Show(UiRoute.Conversation);yield return null;
            Check(report,app.View.Q("dm-send")!=null,"following back unlocks mutual-follower composer");
            var input=app.View.Q<TextField>("dm-input");if(input!=null)input.value="local permission check";
            state.Contact.Following=false;yield return Submit(app,"dm-send");
            Check(report,state.Contact.DraftMessages.Count==0&&app.View.Q("dm-locked")!=null,"send handler rechecks permission after follow removal");
            state.Person="P2";app.Show(UiRoute.Conversation);yield return null;
            input=app.View.Q<TextField>("dm-input");if(input!=null)input.value="local draft";
            yield return Submit(app,"dm-send");
            Check(report,state.Contact.DraftMessages.Count==1,"mutual followers can add a local draft without network delivery");
            state.FriendTab="followers";app.Show(UiRoute.Friends);yield return null;
            Check(report,app.View.Q("friend-P4")!=null&&app.View.Q("friend-P3")==null,"followers list is based on incoming follows");
            yield return Submit(app,"friend-follow-P4");
            state.Person="P4";app.Show(UiRoute.Friends);yield return Submit(app,"friends-tab-friends");
            Check(report,state.Contact.Friend&&app.View.Q("friend-P4")!=null&&app.View.Q("friend-P3")==null,"following back creates friendship and filters the mutual list");
            yield return Submit(app,"friends-tab-followingCount");
            Check(report,app.View.Q("friend-P3")!=null&&app.View.Q("friend-P4")!=null,"following list includes one-way and mutual follows");
            app.Show(UiRoute.PersonProfile);yield return Submit(app,"fp-invite");
            Check(report,app.View.Q("confirm-game-invite")!=null,"mutual friends can open a play invitation preview");
            app.Show(UiRoute.PersonProfile);yield return Submit(app,"fp-more");yield return Submit(app,"fp-block");app.Show(UiRoute.Conversation);yield return null;
            Check(report,app.View.Q("dm-send")==null,"blocking overrides mutual following for private messaging");
            app.ResetSocialPreview();state=app.Preview;app.Show(UiRoute.LiveRoom);yield return Submit(app,ViewerButton(app,"P4"));
            Check(report,app.View.Q("room-person-follow")!=null&&app.View.Q("room-person-chat")!=null&&app.View.Q("room-person-mention")!=null&&app.View.Q("seat-invite-game-P4")!=null&&app.View.Q("room-person-friend")==null,"mini profile provides four compact social actions without friend request");
            yield return Submit(app,"room-person-follow");
            Check(report,state.People["P4"].Friend&&app.View.Q("room-person-quick-actions")!=null,"mini profile follow updates mutual status without opening More");
            yield return Submit(app,"room-person-chat");
            Check(report,app.CurrentRoute==UiRoute.Conversation&&state.Person=="P4"&&app.View.Q("dm-send")!=null,"mini profile message opens the existing private chat");
            app.Show(UiRoute.Profile);yield return Submit(app,"profile-my-room");
            var own=state.Room;
            app.Show(UiRoute.Rooms);yield return Submit(app,"rooms-my-room");
            Check(report,object.ReferenceEquals(own,state.Room)&&state.ActiveRoom=="own","profile and room list reopen the same session room identity");
            state.ActiveRoom="room-p2";state.SelfOnMic=false;app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-guest-mic-2");
            Check(report,!state.SelfOnMic&&!state.MayTakeMic,"visitor cannot self-grant a microphone");
            state.RoomTab="discover";app.Show(UiRoute.Rooms);yield return Submit(app,"room-follow-room-p2");yield return Submit(app,"rooms-tab-followed");
            Check(report,app.View.Q("room-card-room-p2")!=null,"following a room adds it to Following");
            app.Show(UiRoute.Requests);yield return Submit(app,"membership-accept-room-p2");
            state.RoomTab="joined";app.Show(UiRoute.Rooms);yield return null;
            Check(report,app.View.Q("room-card-room-p2")!=null,"accepted membership adds the room to Joined");
            yield return Submit(app,"room-enter-room-p2");yield return Submit(app,"room-switch-confirm");yield return Submit(app,"room-guest-mic-2");
            Check(report,state.SelfOnMic&&state.Room.Joined&&app.View.Q("active-sheet")==null,"accepted room member can take a local mic with one tap and no drawer or fresh approval");
            app.Show(UiRoute.Rooms);yield return null;
            Check(report,app.View.Q("rooms-create")==null&&app.View.Q("rooms-my-room")!=null,"existing room replaces the create-room entry");
            int roomCount=state.Rooms.Count;state.HasOwnRoom=false;app.Show(UiRoute.Rooms);yield return null;
            Check(report,app.View.Q("rooms-create")!=null&&app.View.Q("rooms-my-room")==null,"create-room entry appears only without an owned room");
            yield return Submit(app,"rooms-create");yield return Submit(app,"create-confirm");yield return Submit(app,"room-switch-confirm");app.Show(UiRoute.Rooms);yield return null;
            Check(report,state.HasOwnRoom&&state.Rooms.Count==roomCount&&app.View.Q("rooms-create")==null,"creating the preview room replaces creation with the existing-room card");
            app.Show(UiRoute.Requests);yield return null;
            Check(report,app.View.Q("membership-accept-room-p4")==null&&state.Rooms.Find(r=>r.Id=="room-p4").Invitation=="expired","expired invitation has no acceptance control");
            Check(report,app.View.Q("membership-accept-room-p2")==null&&state.Rooms.Find(r=>r.Id=="room-p2").Invitation=="accepted","processed invitation cannot be accepted twice");
            app.Show(UiRoute.Messages);yield return Submit(app,"messages-filter-unread");
            Check(report,app.View.Q("conversation-P5")!=null&&app.View.Q("conversation-P2")==null,"Unread filter contains only unread preview conversations");
            yield return Submit(app,"conversation-P5");app.Show(UiRoute.Messages);yield return null;
            Check(report,!state.People["P5"].Unread&&app.View.Q("conversation-P5")==null,"opening a conversation clears its local unread marker");
            state.RoomTab="discover";app.Show(UiRoute.Rooms);yield return Submit(app,"room-enter-room-p4");yield return Submit(app,"room-switch-confirm");app.Show(UiRoute.Rooms);yield return Submit(app,"rooms-tab-recents");
            Check(report,app.View.Q("room-card-room-p4")!=null,"visited rooms appear in Recents");
            app.Show(UiRoute.Home);yield return null;
            Check(report,app.View.Q("home-my-room")==null&&app.View.Query<Button>(className:"social-game").ToList().Count==7,"home removes My room while retaining all seven game entries");
            Check(report,app.View.Q("home-rooms")==null&&app.View.Q("home-practice")==null&&app.View.Q("nav-rooms")!=null,"home removes Rooms and Practice shortcuts while preserving Rooms navigation");
            var dailyShortcut=app.View.Q("home-daily");var eventBanner=app.View.Q("home-events");
            Check(report,dailyShortcut!=null&&dailyShortcut.ClassListContains("home-daily-shortcut")&&eventBanner!=null&&eventBanner.ClassListContains("home-event-banner"),"daily tasks use a top utility button and Events retain a banner");
            yield return Submit(app,"home-daily");
            var tasks=app.View.Q("daily-task-list");
            Check(report,tasks!=null&&tasks.childCount==3&&app.View.Q("daily-claim")==null,"daily task sheet shows three proposed tasks without a reward claim");
            app.Show(UiRoute.Home);yield return null;yield return Submit(app,"home-event-dot-0");
            var nav=app.View.Q(className:"bottom-nav");var homeNav=app.View.Q<Button>("nav-home");
            Check(report,nav.Query<Button>().ToList()[2]==homeNav&&Mathf.Abs(homeNav.worldBound.center.x-nav.worldBound.center.x)<2&&homeNav.Q<SymbolElement>().resolvedStyle.width==56,"Home is centered and larger inside the shared sculpted icon dock");
            Check(report,app.View.Q("home-logo")!=null&&app.View.Q("home-ad")!=null&&app.View.Q("home-daily")?.parent.ClassListContains("header")==true&&app.View.Q("header-settings")==null&&app.View.Q(className:"home-utility-bar")==null,"Home keeps logo with icon-only Tasks and ad preview controls in the header");
            yield return Submit(app,"home-event-next");bool advanced=app.View.Q<Button>("home-events").resolvedStyle.backgroundImage.texture.name=="event-parchisi";
            yield return Submit(app,"home-event-prev");yield return Submit(app,"home-event-prev");
            Check(report,advanced&&app.View.Q<Button>("home-events").resolvedStyle.backgroundImage.texture.name=="event-friends","event arrows switch concepts and wrap in both directions");
            yield return Submit(app,"home-event-dot-0");
            Check(report,app.View.Q<Label>("home-event-title").text==UiCopy.Get("eventCards",UiLanguage.English)&&app.View.Q<Label>("home-event-title").resolvedStyle.unityFontDefinition.fontAsset?.name=="JalsaDisplay","event dots select localized titles using the licensed display font");
            yield return SwipeHomeEvent(app,new Vector2(-90,2));
            Check(report,app.View.Q<Button>("home-events").resolvedStyle.backgroundImage.texture.name=="event-parchisi"&&app.View.Q("active-sheet")==null,"horizontal event swipe changes the banner without opening its sheet");
            yield return SwipeHomeEvent(app,new Vector2(3,20));yield return SwipeHomeEvent(app,new Vector2(-80,1),true);
            Check(report,app.View.Q<Button>("home-events").resolvedStyle.backgroundImage.texture.name=="event-parchisi"&&app.View.Q("active-sheet")==null,"vertical and cancelled event gestures leave the selected concept unchanged");
            yield return Submit(app,"home-ad");
            Check(report,app.View.Q("home-ad-preview")!=null&&app.View.Q("ad-claim")==null&&app.View.Q("ad-play")==null,"ad control opens an explicit preview without playback or reward actions");
            app.Show(UiRoute.Profile);yield return null;
            Check(report,app.View.Q("profile-vip")!=null&&app.View.Q("profile-level")!=null&&app.View.Q("profile-shop")!=null&&app.View.Q("profile-results")!=null,"account exposes VIP level store and results previews");
            yield return Submit(app,"profile-daily");
            Check(report,app.View.Q("daily-task-list")?.childCount==3&&app.View.Query<Button>(className:"tasks-row").ToList().Count==3,"account opens the shared reference-style daily task list");
            app.Show(UiRoute.Home);yield return Submit(app,"home-events");
            Check(report,app.View.Q("events-placeholder")!=null&&app.View.Q("event-register")==null,"event card opens a placeholder without fabricated registration");
            yield return Submit(app,"mini-room-close");
            app.Show(UiRoute.Profile);yield return null;
            var roomCard=app.View.Q("profile-my-room");var wallet=app.View.Q("profile-wallet");
            Check(report,roomCard!=null&&wallet!=null&&roomCard.worldBound.yMax<=wallet.worldBound.yMin&&app.View.Q("profile-room-settings")==null,"profile room picture card precedes wallet and has no room settings row");
            yield return Submit(app,"profile-my-room");yield return Submit(app,"room-picture");
            Check(report,app.View.Q("room-details-settings")==null&&app.View.Q("room-edit-name")==null,"room details does not duplicate toolbar settings");
            var memberPreview=app.View.Query<VisualElement>(className:"room-details-member-face").ToList();
            Check(report,app.View.Q("room-details-members")!=null&&app.View.Q("room-details-viewers")==null&&memberPreview.Count>0&&memberPreview.All(v=>v.Q(className:"room-tier-frame")==null),"details shows plain accepted room member portraits, not spectator frames");
            yield return Submit(app,"room-details-members");
            Check(report,app.View.Q("room-member-list")!=null&&app.View.Q("room-registered-member-"+state.Room.Owner)!=null,"member list includes room owner");
            yield return Submit(app,"sheet-close");yield return Submit(app,"room-settings");
            Check(report,app.View.Q("room-settings-management")==null,"no extra management center in room settings");
            var stableSettings=app.View.Q("active-sheet");
            yield return new WaitForSecondsRealtime(.35f);
            float settingsHeight=stableSettings.resolvedStyle.height;
            yield return new WaitForSecondsRealtime(.8f);
            Check(report,settingsHeight>0&&Mathf.Abs(settingsHeight-stableSettings.resolvedStyle.height)<.5f&&stableSettings==app.View.Q("active-sheet"),"settings drawer height stays stable across layout frames");

            yield return Submit(app,"sheet-close");yield return Submit(app,ViewerButton(app,"Demo-04"));yield return Submit(app,"room-person-more");
            Check(report,app.View.Q("room-role-invite-Member")!=null&&app.View.Q("room-role-invite-Admin")==null&&app.View.Q("room-role-invite-SuperAdmin")==null,"visitor sees membership first directly from mini profile");
            yield return Submit(app,"room-role-invite-Member");
            Check(report,state.Room.Rank("Demo-04")==RoomRank.Visitor&&app.View.Q("room-role-preview-Member")!=null,"sending does not grant membership");
            yield return Submit(app,"room-role-preview-Member");yield return Submit(app,"room-role-reply-accept");
            Check(report,state.Room.Rank("Demo-04")==RoomRank.Member&&app.View.Q("room-role-invite-Admin")!=null&&app.View.Q("room-role-invite-SuperAdmin")!=null,"accepted member can receive promotion invitations");
            yield return Submit(app,"room-role-invite-Admin");yield return Submit(app,"room-role-preview-Admin");yield return Submit(app,"room-role-reply-decline");
            Check(report,state.Room.Rank("Demo-04")==RoomRank.Member,"declined admin invite preserves membership");
            yield return Submit(app,"room-role-invite-Admin");yield return Submit(app,"room-role-preview-Admin");yield return Submit(app,"room-role-reply-accept");
            Check(report,state.Room.Rank("Demo-04")==RoomRank.Admin&&app.View.Q("room-remove-role")!=null,"accepted promotion exposes direct removal");
            yield return Submit(app,"room-role-invite-SuperAdmin");yield return Submit(app,"room-role-preview-SuperAdmin");yield return Submit(app,"room-role-reply-accept");
            Check(report,state.Room.Rank("Demo-04")==RoomRank.SuperAdmin,"accepted super admin promotion");
            yield return Submit(app,"room-remove-role");
            Check(report,state.Room.Rank("Demo-04")==RoomRank.Member&&app.View.Q("room-remove-role-confirm")==null,"one-tap staff demotion preserves accepted membership");
            yield return Submit(app,"room-remove-role");
            Check(report,state.Room.Rank("Demo-04")==RoomRank.Visitor&&app.View.Q("room-role-invite-Member")!=null,"one-tap membership removal returns to visitor");
            yield return Submit(app,"sheet-close");yield return Submit(app,"room-settings");
            Check(report,app.View.Q("room-settings-cover")!=null&&app.View.Q("room-settings-banner")!=null&&app.View.Q("room-cover-choice-0")==null,"separate device image routes without artwork suggestions");
            var savedName=state.Room.Name;var name=app.View.Q<TextField>("room-edit-name");if(name!=null)name.value="discarded draft";
            yield return Submit(app,"sheet-close");
            Check(report,state.Room.Name==savedName,"closing room identity discards unsaved changes");
            yield return Submit(app,"room-settings");name=app.View.Q<TextField>("room-edit-name");if(name!=null)name.value=" ";yield return Submit(app,"room-save-details");
            bool rejected=app.View.Q<TextField>("room-edit-name")!=null&&!string.IsNullOrEmpty(app.View.Q<Label>("room-edit-error")?.text);
            name=app.View.Q<TextField>("room-edit-name");if(name!=null)name.value="Local room";
            var bio=app.View.Q<TextField>("room-edit-bio");if(bio!=null)bio.value="Local bio";
            Check(report,name?.value=="Local room"&&bio?.value=="Local bio"&&bio.multiline&&app.View.Q("room-edit-welcome")==null&&app.View.Q("room-edit-private")==null&&app.View.Q(className:"field-label")==null&&app.View.Q("room-settings-copy-id")!=null,"native compact fields without duplicated labels, switch or welcome");
            yield return Submit(app,"room-save-details");
            Check(report,rejected&&state.Room.Name=="Local room"&&state.Room.Bio=="Local bio"&&!state.Room.Private,"room save validates name and leaves admission untouched");
            yield return Submit(app,"room-tools");yield return Submit(app,"room-tool-welcome");var welcome=app.View.Q<TextField>("room-edit-welcome");if(welcome!=null)welcome.value="Local welcome";
            yield return Submit(app,"room-save-welcome");yield return Submit(app,"room-tools");var lockSheet=app.View.Q("active-sheet");yield return Submit(app,"room-tool-lock");
            Check(report,state.Room.Welcome=="Local welcome"&&app.View.Q<Label>("room-chat-welcome")?.text=="Local welcome"&&state.Room.Private&&app.View.Q("active-sheet")==lockSheet,"welcome saved separately and owner locks in-place");yield return Submit(app,"room-tool-lock");
            Check(report,!state.Room.Private&&app.View.Q("active-sheet")==lockSheet,"owner unlocks without rebuilding drawer");
            state.ActiveRoom="room-p2";app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-picture");
            Check(report,app.View.Q("room-edit-name")==null&&app.View.Q("room-save-details")==null&&app.View.Q("room-settings")==null,"visitor room information exposes no owner editing controls");
            yield return Submit(app,"sheet-close");bool wasFollowed=state.Room.Following;yield return Submit(app,"room-follow-current");
            Check(report,state.Room.Following!=wasFollowed,"heart button toggles local room following");
            state.ActiveRoom="own";app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-tools");
            Check(report,app.View.Query<Button>(className:"room-tool-tile").ToList().Count==3&&app.View.Q("room-edit-name")==null&&app.View.Q("room-tools-settings")==null&&app.View.Q("room-tools-viewers")==null&&app.View.Q("room-tool-share")==null&&app.View.Q("room-voice-guests")==null&&app.View.Q("room-tool-background")!=null,"management tab exposes three matching unique tools and no duplicate settings/viewers/share");
            var stableTools=app.View.Q("active-sheet");
            yield return Submit(app,"room-tools-tab-basic");
            Check(report,app.View.Q("active-sheet")==stableTools&&app.View.Q("room-tool-mute")!=null&&app.View.Q("room-tool-music")!=null&&app.View.Q("room-tool-lock")==null&&app.View.Q("room-tool-background")==null,"basic tab only shows its two tools, no new drawer");
            yield return Submit(app,"room-tools-tab-management");
            Check(report,app.View.Q("active-sheet")==stableTools&&app.View.Q("room-tool-lock")!=null&&app.View.Q("room-tool-mute")==null,"management tab returns in-place without duplicate tools");
            yield return new WaitForSecondsRealtime(.35f);
            float toolsHeight=stableTools.resolvedStyle.height;
            Check(report,Mathf.Abs(stableTools.parent.resolvedStyle.opacity-1f)<.02f&&Mathf.Abs(stableTools.Q(className:"room-tools-compact-grid").resolvedStyle.opacity-1f)<.02f,"drawer and tab animation finish at full opacity");
            var toolCircles=stableTools.Query<VisualElement>(className:"room-tool-circle").ToList();
            Check(report,toolCircles.Count==3&&toolCircles.All(c=>Mathf.Abs(c.resolvedStyle.width-36)<1&&Mathf.Abs(c.resolvedStyle.height-36)<1&&c.resolvedStyle.backgroundImage.texture?.name=="invite-button"&&c.Q<RoomGlyph>()!=null&&c.Q<RoomGlyph>().Ink==Color.white&&c.Q<RoomGlyph>().resolvedStyle.width<=18.5f),"all management tools retain the approved purple skin and compact white glyphs");
            yield return new WaitForSecondsRealtime(.8f);
            Check(report,toolsHeight>0&&Mathf.Abs(toolsHeight-stableTools.resolvedStyle.height)<.5f&&stableTools==app.View.Q("active-sheet"),"tools drawer height stays stable across layout frames");

            yield return Submit(app,"room-tool-background");
            var bgSheet=app.View.Q("active-sheet");var bgTable=app.View.Q("shared-room-table");
            var bgRows=app.View.Query<VisualElement>(className:"room-bg-row").ToList();
            Check(report,bgRows.Count==2&&bgRows.All(r=>r.childCount==3)&&app.View.Q(className:"room-bg-title")==null&&app.View.Q(className:"room-bg-detail")==null,"gallery has two three-column image-only rows");
            var bgCards=app.View.Query<Button>(className:"room-bg-card").ToList();
            Check(report,bgCards.Count==6&&bgCards.All(c=>{
                var image=c.Q(className:"room-bg-preview");
                var r=c.layout;
                return r.width>0&&r.height>0&&Mathf.Abs(r.width/r.height-.45f)<.015f&&image!=null&&Mathf.Abs(image.layout.width-r.width)<1.5f&&Mathf.Abs(image.layout.height-r.height)<1.5f;
            }),"portrait background cards and image surfaces share aspect ratio and bounds");
            Check(report,bgSheet!=null&&app.View.Q<Button>("room-background-garden")?.ClassListContains("room-bg-selected")==true&&app.View.Q<Button>("room-background-moon")?.enabledSelf==false&&app.View.Q("room-background-status-moon")?.Q<RoomGlyph>()?.Icon==RoomIcon.Lock,"default garden selected and next level locked");
            yield return Submit(app,"room-background-moon");
            Check(report,state.Room.BackgroundId=="garden","locked background cannot change room");
            state.Room.RoomLevel=2;app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-tools");yield return Submit(app,"room-tool-background");
            bgSheet=app.View.Q("active-sheet");bgTable=app.View.Q("shared-room-table");
            yield return Submit(app,"room-background-moon");
            Check(report,state.Room.BackgroundId=="moon"&&app.View.Q("active-sheet")==bgSheet&&app.View.Q("shared-room-table")==bgTable&&app.View.Q<Button>("room-background-moon")?.ClassListContains("room-bg-selected")==true&&app.View.Q<Button>("room-background-oasis")?.enabledSelf==false,"level two unlock changes only background and selection in place");
            yield return Submit(app,"sheet-close");state.ActiveRoom="room-p2";app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-tools");
            Check(report,state.Room.BackgroundId=="garden"&&app.View.Q("room-tool-background")==null,"background is per room and visitors cannot edit");
            // Use an existing foreign room to exercise the local identity P1's actual ranks.
            // Isolate this rank matrix from earlier room/member invitation scenarios.
            var foreign=new PreviewRoom{Id="review-background-room",Owner="P2",Game=UiRoute.Parchisi};
            state.Rooms.Add(foreign);state.ActiveRoom=foreign.Id;
            long backgroundTestNow=System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var roles=new[]{RoomRank.Member,RoomRank.Admin,RoomRank.SuperAdmin};
            foreach(var role in roles)
            {
                int invitation=foreign.Authority.Invite(foreign.Owner,"P1",role,backgroundTestNow);
                bool accepted=invitation>0&&foreign.Authority.Respond("P1",invitation,true,backgroundTestNow);
                app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-tools");
                Check(report,accepted&&foreign.Rank("P1")==role&&(app.View.Q("room-tool-background")!=null)==(role==RoomRank.SuperAdmin)&&app.View.Q("room-tool-lock")==null,"background tool permission and owner-only lock: "+role+" (accepted="+accepted+", rank="+foreign.Rank("P1")+", background="+(app.View.Q("room-tool-background")!=null)+", lock="+(app.View.Q("room-tool-lock")!=null)+")");
            }
            foreign.RoomLevel=2;yield return Submit(app,"room-tool-background");
            var foreignGallery=app.View.Q("active-sheet");
            Check(report,foreignGallery!=null&&app.View.Q<Button>("room-background-moon")?.enabledSelf==true,"super admin can open gallery and select unlocked backgrounds");
            yield return Submit(app,"room-background-moon");
            Check(report,foreign.BackgroundId=="moon","super admin may change background");
            bool revoked=foreign.Authority.Remove(foreign.Owner,"P1",backgroundTestNow);
            yield return Submit(app,"room-background-garden");
            Check(report,revoked&&foreign.Rank("P1")==RoomRank.Member&&foreign.BackgroundId=="moon","stale gallery cannot change background after rank removal");
            foreign.Authority.Remove(foreign.Owner,"P1",backgroundTestNow);
            foreign.RoomLevel=1;foreign.BackgroundId="garden";
            state.ActiveRoom="own";app.Show(UiRoute.LiveRoom);yield return null;
            Check(report,state.Room.BackgroundId=="moon"&&app.View.resolvedStyle.backgroundImage.texture?.name=="moon","selected background retained on re-entry");
            state.Room.RoomLevel=1;app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-tools");
            Check(report,state.Room.BackgroundId=="garden","invalid selection falls back to unlocked garden");
            state.Room.MicSeats.TakeOpenSeat("P1",2,true,(long)(Time.realtimeSinceStartupAsDouble*1000));state.SelfOnMic=true;bool granted=state.MicGranted;yield return Submit(app,"room-tools-tab-basic");yield return Submit(app,"room-tool-mute");
            bool muted=state.MutedRooms.Contains("own")&&state.SelfOnMic&&state.MicGranted==granted;
            state.ActiveRoom="room-p2";app.Show(UiRoute.LiveRoom);bool separate=app.View.Q<Label>("room-listening-status")?.text.StartsWith("ID:")==true;
            state.ActiveRoom="own";app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-tools");yield return Submit(app,"room-tools-tab-basic");yield return Submit(app,"room-tool-mute");
            Check(report,muted&&separate&&!state.MutedRooms.Contains("own")&&state.SelfOnMic,"listening mute is reversible per room and does not change microphone permission or publishing state");
            int drafts=state.People["P2"].DraftMessages.Count;bool wasPrivate=state.Room.Private;yield return Submit(app,"sheet-close");yield return Submit(app,"room-picture");yield return Submit(app,"room-details-share");yield return Submit(app,"room-share-native");
            Check(report,app.View.Q("room-share-preview")!=null&&state.People["P2"].DraftMessages.Count==drafts&&state.Room.Private==wasPrivate,"share preview does not send a private message or change room privacy");
            app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-tools");yield return Submit(app,"room-tools-tab-basic");yield return Submit(app,"room-tool-music");yield return Submit(app,"room-music-choose");
            Check(report,app.View.Q("room-music-empty")!=null&&app.View.Q("room-music-choose")!=null&&app.View.Q("music-play")==null,"music remains a labeled empty preview without file selection playback or broadcast");
            app.Show(UiRoute.LiveRoom);yield return Submit(app,"table-game-chess");
            Check(report,app.CurrentRoute==UiRoute.LiveRoom&&state.Room.Game==UiRoute.Chess,"owner selects game directly on table");
            state.ActiveRoom="room-p2";app.Show(UiRoute.LiveRoom);bool visitorBlocked=app.View.Q<Button>("table-game-chess")?.enabledSelf==false;
            state.ActiveRoom="own";app.Show(UiRoute.Chess);yield return Submit(app,"room-tools");
            Check(report,visitorBlocked&&app.View.Q("room-tools-games")==null,"game switching is not duplicated in tools and visitors cannot select games");
            app.ResetSocialPreview();state=app.Preview;app.Show(UiRoute.Profile);yield return Submit(app,"profile-my-room");state.Room.Game=UiRoute.Chess;app.Show(UiRoute.LiveRoom);yield return Submit(app,"room-guest-mic-2");
            state.MicGranted=true;yield return Submit(app,"room-exit");yield return Submit(app,"room-keep");
            Check(report,app.CurrentRoute==UiRoute.Rooms&&state.RoomMinimized&&state.ListeningRoom=="own"&&state.SelfOnMic&&state.MicGranted&&app.View.Q("mini-room-card")!=null,"Keep minimizes the session without revoking local microphone state");
            app.Show(UiRoute.Messages);yield return null;yield return null;yield return DragMini(app,new Vector2(-10000,-10000));
            var mini=app.View.Q("mini-room-card");
            Check(report,app.CurrentRoute==UiRoute.Messages&&mini!=null&&state.MiniX<.01f&&state.MiniY<.01f&&mini.worldBound.xMin>=app.View.worldBound.xMin&&mini.worldBound.yMin>=app.View.worldBound.yMin,"native pointer drag moves and clamps the card without restoring the room");
            float miniX=state.MiniX,miniY=state.MiniY;app.Show(UiRoute.Profile);yield return null;yield return null;
            Check(report,app.View.Q("mini-room-card")!=null&&Mathf.Abs(state.MiniX-miniX)<.01f&&Mathf.Abs(state.MiniY-miniY)<.01f&&state.ListeningRoom=="own","minimized room and card position survive screen navigation");
            yield return DragMini(app,Vector2.zero);
            Check(report,app.CurrentRoute==UiRoute.LiveRoom&&!state.RoomMinimized&&state.ListeningRoom=="own"&&state.SelfOnMic&&app.View.Q("mini-room-card")==null,"tapping the card restores the same lobby and session");
            yield return SwipeRoom(app,new Vector2(10,110));
            Check(report,app.CurrentRoute==UiRoute.LiveRoom&&!state.RoomMinimized,"vertical edge movement does not minimize the room");
            yield return SwipeRoom(app,new Vector2(-120,0));
            Check(report,app.CurrentRoute==UiRoute.LiveRoom&&!state.RoomMinimized,"right to left edge movement does not minimize the room");
            yield return SwipeRoom(app,new Vector2(120,8));
            Check(report,app.CurrentRoute==UiRoute.Rooms&&state.RoomMinimized&&state.SelfOnMic&&state.RoomResumeRoute==UiRoute.LiveRoom,"left to right edge swipe minimizes while preserving the game and session");
            yield return Submit(app,"mini-room-restore");
            Check(report,app.CurrentRoute==UiRoute.LiveRoom&&!state.RoomMinimized,"swipe minimized session restores the same table");
            yield return Submit(app,"room-exit");yield return Submit(app,"room-keep");yield return Submit(app,"mini-room-close");
            Check(report,string.IsNullOrEmpty(state.ListeningRoom)&&!state.RoomMinimized&&!state.SelfOnMic&&!state.MicGranted&&state.HasOwnRoom&&state.Rooms[0].Id=="own"&&app.View.Q("mini-room-card")==null,"floating X ends local presence and microphone state without deleting the owned room");
            app.Show(UiRoute.Profile);yield return Submit(app,"profile-my-room");yield return Submit(app,"room-exit");yield return Submit(app,"room-leave");
            Check(report,app.CurrentRoute==UiRoute.Rooms&&string.IsNullOrEmpty(state.ListeningRoom)&&state.HasOwnRoom,"explicit Exit leaves the session rather than minimizing it");
            app.Show(UiRoute.Profile);yield return Submit(app,"profile-my-room");yield return Submit(app,"room-exit");yield return Submit(app,"room-keep");state.RoomTab="discover";app.Show(UiRoute.Rooms);yield return Submit(app,"room-enter-room-p2");
            bool confirmation=app.View.Q("room-switch-confirm")!=null&&state.ListeningRoom=="own";yield return Submit(app,"room-switch-confirm");
            Check(report,confirmation&&state.ListeningRoom=="room-p2"&&state.ActiveRoom=="room-p2"&&!state.RoomMinimized,"joining a different room confirms replacement of the single local session");

            // 10.5: compare model identity and state, not just visible controls.
            app.ResetSocialPreview();state=app.Preview;app.Show(UiRoute.Profile);yield return Submit(app,"profile-my-room");
            var owned=state.Room;var micRoster=owned.MicSeats;var lobbyRoster=owned.GameSeats;var lobby=owned.Lobby;
            long now=(long)(Time.realtimeSinceStartupAsDouble*1000),utc=System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            yield return Submit(app,"room-guest-mic-2");owned.LocalMicMuted=false;
            owned.ChatDraft="unsent draft";owned.Chat.TrySendMention("P1","local history",null,null,now,new[]{"P1","P4"},out var sent);
            int micOffer=micRoster.Invite("P1","Demo-01",3,now);
            int gameOffer=lobbyRoster.Invite("P1","Demo-02",0,now);
            int roleOffer=owned.Authority.InviteFromProfile("P1","Demo-03",RoomRank.Member,utc);
            yield return Submit(app,"room-exit");yield return Submit(app,"room-keep");app.Show(UiRoute.Home);
            Check(report,state.RoomMinimized&&micRoster.IsPresent("P1")&&micRoster.SeatOf("P1")==2&&!owned.LocalMicMuted&&owned.ChatDraft=="unsent draft"&&owned.Chat.Messages.Contains(sent)&&micRoster.Invitations.Any(i=>i.Id==micOffer&&i.Status==SeatInviteStatus.Pending),"minimize keeps exact voice roster, local mute, draft, history and mic offer");
            state.RoomTab="discover";app.Show(UiRoute.Rooms);yield return Submit(app,"room-enter-room-p2");yield return Submit(app,"sheet-close");
            Check(report,state.ListeningRoom=="own"&&state.RoomMinimized&&micRoster.SeatOf("P1")==2,"cancelled switch retains the existing session");
            yield return Submit(app,"room-enter-room-p2");var restricted=state.Rooms.Find(r=>r.Id=="room-p2");restricted.RoomRestrictions["P1"]=long.MaxValue;
            yield return Submit(app,"room-switch-confirm");
            Check(report,state.ListeningRoom=="own"&&state.RoomMinimized&&micRoster.SeatOf("P1")==2,"target restricted after switch prompt cannot evict the current session");
            yield return Submit(app,"sheet-close");restricted.RoomRestrictions.Remove("P1");
            yield return Submit(app,"room-enter-room-p2");restricted.TrySetClosed(restricted.Owner,true,utc);
            yield return Submit(app,"room-switch-confirm");
            Check(report,state.ListeningRoom=="own"&&state.RoomMinimized&&micRoster.SeatOf("P1")==2,"closing target during confirmation cannot evict current session");
            yield return Submit(app,"sheet-close");yield return Submit(app,"room-enter-room-p2");
            Check(report,state.ListeningRoom=="own"&&app.View.Q("room-switch-confirm")==null,"closed room refuses new entry before switch prompt");
            restricted.TrySetClosed(restricted.Owner,false,utc);yield return Submit(app,"mini-room-restore");
            Check(report,object.ReferenceEquals(lobby,owned.Lobby)&&object.ReferenceEquals(micRoster,owned.MicSeats)&&object.ReferenceEquals(lobbyRoster,owned.GameSeats)&&app.View.Q<TextField>("room-chat-input")?.value=="unsent draft","restore reuses lobby and voice models, not a recreated session");
            yield return Submit(app,"room-exit");yield return Submit(app,"room-leave");
            Check(report,owned.AbsentParticipants.Contains("P1")&&!micRoster.IsPresent("P1")&&!lobbyRoster.IsPresent("P1")&&micRoster.SeatOf("P1")<0&&owned.LocalMicMuted&&micOffer>0&&gameOffer>0&&micRoster.Invitations.Any(i=>i.Id==micOffer&&i.Status==SeatInviteStatus.Cancelled)&&lobbyRoster.Invitations.Any(i=>i.Id==gameOffer&&i.Status==SeatInviteStatus.Cancelled)&&roleOffer>0&&owned.Authority.Invitations.Any(i=>i.Id==roleOffer&&i.State==RoleInviteState.Pending)&&owned.Owner=="P1"&&owned.Joined,"leave releases presence and seat offers but preserves ownership, membership and offline role offer");
            Check(report,!owned.Private&&owned.CanJoin("visitor-new",utc)&&owned.CanJoin("P2",utc)&&owned.AbsentParticipants.Contains(owned.Owner),"open room remains joinable with owner absent");
            Check(report,micRoster.IsPresent("P2")&&object.ReferenceEquals(lobby,owned.Lobby),"owner departure preserves other participants and lobby");
            app.Show(UiRoute.Profile);yield return Submit(app,"profile-my-room");
            Check(report,!owned.AbsentParticipants.Contains("P1")&&micRoster.IsPresent("P1")&&micRoster.SeatOf("P1")<0&&owned.ChatDraft=="unsent draft"&&owned.LocalMicMuted,"re-entry restores presence without auto-claiming microphone or unmuting");

            // Exercise delegated permissions with the permanent owner explicitly absent.
            var independent=new PreviewRoom {Id="independent",Owner="Owner",Game=UiRoute.Ronda};
            var auth=independent.Authority;
            int superInvite=auth.Invite("Owner","Super",RoomRank.SuperAdmin,utc);
            int adminInvite=auth.Invite("Owner","Admin",RoomRank.Admin,utc);
            bool assigned=auth.Respond("Super",superInvite,true,utc)&&auth.Respond("Admin",adminInvite,true,utc);
            independent.AbsentParticipants.Add("Owner");
            var independentLobby=new TableLobby("Owner");independent.Lobby=independentLobby;
            independentLobby.Seats.Provision(new[]{"Super","Admin","Player","Guest"},new[]{"Super","Admin","Player"},new[]{"Super","Admin"});
            var voice=new SeatRoster("Owner",10,voice:true);independent.MicSeats=voice;
            voice.Provision(new[]{"Super","Admin","Player","Guest"},new[]{"Super","Admin","Player"},new[]{"Super","Admin"});
            int voiceInvite=voice.Invite("Admin","Guest",0,now);
            bool voiceWorks=voiceInvite>0&&voice.Respond("Guest",voiceInvite,true,now);
            bool gameWorks=independentLobby.Select("Super","ronda")&&independentLobby.Seats.TakeOpenSeat("Admin",0,true,now)&&independentLobby.Seats.TakeOpenSeat("Player",2,true,now);
            var proposal=independentLobby.Choose("Admin",TableMode.Duel,now);
            gameWorks=gameWorks&&proposal!=null&&independentLobby.Accept("Admin",proposal,now)&&independentLobby.Accept("Player",proposal,now)&&independentLobby.Start("Super",proposal,now);
            Check(report,assigned&&voiceWorks&&gameWorks&&independent.Owner=="Owner"&&!independentLobby.Seats.IsPresent("Owner"),"delegated staff invite and start with owner offline");
            Check(report,!independent.TrySetClosed("Super",true,utc)&&!independent.TrySetClosed("Admin",true,utc)&&independent.TrySetClosed("Owner",true,utc)&&!independent.CanJoin("NewVisitor",utc)&&!independent.CanJoin("Admin",utc)&&independent.CanJoin("Owner",utc)&&independent.CanRemain("Guest",utc)&&independentLobby.Playing,"owner-only closure blocks new admissions not existing players or match");
            Check(report,independent.TrySetClosed("Owner",false,utc)&&independent.CanJoin("NewVisitor",utc)&&independent.CanJoin("Admin",utc),"reopening permits entry without owner online");

            PrepareTableFrame(app,"TableRondaSeatOne");state=app.Preview;state.ListeningRoom="own";app.Show(UiRoute.LiveRoom);yield return ConfirmTableFrame(app);
            owned=state.Room;var match=owned.Practice;var matchRoster=owned.GameSeats;var consentRoster=owned.Lobby.Seats;int localSeat=matchRoster.SeatOf("P1");long matchRevision=match.PublicView.Revision;
            yield return Submit(app,"room-exit");yield return Submit(app,"room-keep");app.Show(UiRoute.Home);yield return new WaitForSecondsRealtime(.8f);yield return Submit(app,"mini-room-restore");
            Check(report,app.CurrentRoute==UiRoute.Ronda&&object.ReferenceEquals(match,owned.Practice)&&object.ReferenceEquals(matchRoster,owned.GameSeats)&&match.PublicView.Revision==matchRevision&&matchRoster.SeatOf("P1")==localSeat,"minimizing an agreed match retains engine, seat and revision");
            app.PauseRoomForReview(true);app.PauseRoomForReview(false);yield return null;yield return null;
            Check(report,app.CurrentRoute==UiRoute.Ronda&&object.ReferenceEquals(match,owned.Practice)&&match.PublicView.Revision==matchRevision&&state.ListeningRoom=="own","app pause/resume preserves the same local match and session");
            yield return Submit(app,"room-exit");yield return Submit(app,"room-leave");
            Check(report,localSeat>=0&&matchRoster.SeatOf("P1")<0&&matchRoster.View(localSeat).BotUntilBoundary&&consentRoster.SeatOf("P1")<0&&!consentRoster.IsPresent("P1")&&owned.Practice==match,"leaving an active match releases both rosters and retains the existing computer-cover rule");
            app.Show(UiRoute.Profile);yield return Submit(app,"profile-my-room");
            Check(report,app.CurrentRoute==UiRoute.Ronda&&owned.Practice==match&&matchRoster.SeatOf("P1")<0&&app.View.Query<Button>(className:"ronda-own-card").ToList().Count==0,"rejoin of departed running match is spectator-only without exposing the old hand");
            app.ResetSocialPreview();state=app.Preview;state.RoomTab="discover";app.Show(UiRoute.Rooms);yield return Submit(app,"room-enter-room-p2");
            var other=state.Room;other.AbsentParticipants.Add(other.Owner);
            yield return Submit(app,"room-exit");yield return Submit(app,"room-keep");other.TrySetClosed(other.Owner,true,utc);
            yield return Submit(app,"mini-room-restore");
            Check(report,state.ListeningRoom==other.Id&&app.CurrentRoute==UiRoute.LiveRoom,"already admitted minimized visitor restores after room closes");
            yield return Submit(app,"room-exit");yield return Submit(app,"room-leave");state.RoomTab="discover";app.Show(UiRoute.Rooms);yield return Submit(app,"room-enter-room-p2");
            Check(report,string.IsNullOrEmpty(state.ListeningRoom)&&app.CurrentRoute==UiRoute.Rooms,"departed visitor cannot re-enter closed room");
        }
#endif
    }
}
