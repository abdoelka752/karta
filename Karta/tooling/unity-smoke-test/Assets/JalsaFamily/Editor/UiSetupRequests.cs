using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Jalsa.Family.Editor
{
    // Local, project-scoped request file. No socket, service or OS UI automation.
    [InitializeOnLoad]
    public static class UiSetupRequests
    {
        private static double nextCheck;
        private static bool reviewBackground,previousBackground;
        static UiSetupRequests() { EditorApplication.update+=Poll;EditorApplication.playModeStateChanged+=ReviewPlayState; }
        private static void ReviewPlayState(PlayModeStateChange state)
        {
            if(state==PlayModeStateChange.EnteredPlayMode&&File.Exists("Temp/JalsaUIReview.request"))
            {
                previousBackground=Application.runInBackground;reviewBackground=true;
                Application.runInBackground=true;EditorApplication.isPaused=false;
            }
            else if(state==PlayModeStateChange.ExitingPlayMode&&reviewBackground)
            {Application.runInBackground=previousBackground;reviewBackground=false;}
        }
        private static void Poll()
        {
            if(EditorApplication.timeSinceStartup<nextCheck)return;
            nextCheck=EditorApplication.timeSinceStartup+2;
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            string resolve=Path.GetFullPath(Path.Combine(Application.dataPath,"../Temp/JalsaUPMResolve.request"));
            if(File.Exists(resolve))
            {
                if(EditorApplication.isPlayingOrWillChangePlaymode){EditorApplication.isPlaying=false;return;}
                File.Delete(resolve);
                UnityEditor.PackageManager.Client.Resolve();
                return;
            }
            string request=Path.GetFullPath(Path.Combine(Application.dataPath,"../Temp/JalsaUISetup.request"));
            if(!File.Exists(request))return;
            // Refresh and start on separate ticks: a domain reload can discard a
            // delayCall registered during AssetDatabase.Refresh. Keep the request
            // on disk until the refreshed editor can start the existing scene.
            string action=File.ReadAllText(request).Trim();
            if(EditorApplication.isPlayingOrWillChangePlaymode){EditorApplication.isPlaying=false;return;}
            if(action=="review-existing"||action=="profile-review-existing"||action=="art-review-existing"||action=="profile-edge-review-existing"||action=="profile-more-review-existing"||action=="profile-edit-review-existing"||action=="profile-perf-review-existing"||action=="rooms-list-review-existing"||action=="rooms-code-review-existing")
            {
                File.WriteAllText(request,action=="rooms-code-review-existing"?"rooms-code-start-existing":action=="rooms-list-review-existing"?"rooms-list-start-existing":action=="profile-perf-review-existing"?"profile-perf-start-existing":action=="profile-edit-review-existing"?"profile-edit-start-existing":action=="profile-more-review-existing"?"profile-more-start-existing":action=="profile-edge-review-existing"?"profile-edge-start-existing":action=="profile-review-existing"?"profile-start-existing":action=="art-review-existing"?"art-start-existing":"review-start-existing");
                AssetDatabase.Refresh();return;
            }
            if(action=="review-start-existing"||action=="profile-start-existing"||action=="art-start-existing"||action=="profile-edge-start-existing"||action=="profile-more-start-existing"||action=="profile-edit-start-existing"||action=="profile-perf-start-existing"||action=="rooms-list-start-existing"||action=="rooms-code-start-existing")
            {
                if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=UiProjectSetup.ScenePath)
                { File.Delete(request);Debug.LogError("JALSA_UI_REVIEW_FAIL: open the existing JalsaFamilyUI scene first; settings were preserved.");return; }
                File.Delete(request);
                File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath,"../Temp/JalsaUIReview.request")),action=="rooms-code-start-existing"?"rooms-code":action=="rooms-list-start-existing"?"rooms-list":action=="profile-perf-start-existing"?"profile-perf":action=="profile-edit-start-existing"?"profile-edit":action=="profile-more-start-existing"?"profile-more":action=="profile-edge-start-existing"?"profile-edge":action=="profile-start-existing"?"profile":action=="art-start-existing"?"art":"capture");
                var gameView=typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView");
                if(gameView!=null)EditorWindow.GetWindow(gameView).Focus();
                Debug.Log("JALSA_UI_REVIEW_EXISTING: entering Play Mode with existing scene/settings.");
                EditorApplication.isPaused=false;EditorApplication.isPlaying=true;
                EditorApplication.QueuePlayerLoopUpdate();return;
            }
            AssetDatabase.Refresh();
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)return;
            bool review=action=="review";
            File.Delete(request);
            if(review)File.WriteAllText(Path.GetFullPath(Path.Combine(Application.dataPath,"../Temp/JalsaUIReview.request")),"capture");
            try { UiProjectSetup.Install(); }
            catch(Exception e) { Debug.LogError("JALSA_UI_SETUP_FAIL: "+e); }
        }
    }
}
