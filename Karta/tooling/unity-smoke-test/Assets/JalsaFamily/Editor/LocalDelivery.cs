using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Jalsa.Family.Editor
{
    public static class LocalDelivery
    {
        [MenuItem("Jalsa Family/Open game scene")]
        public static void OpenGame()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(UiProjectSetup.ScenePath);
        }

        [MenuItem("Jalsa Family/Run fresh UI review")]
        public static void Review()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(UiProjectSetup.ScenePath);
            Directory.CreateDirectory("Temp");
            File.WriteAllText("Temp/JalsaUIReview.request", "capture");
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Jalsa Family/Build Android test APK")]
        public static void BuildAndroid()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            {
                EditorUtility.DisplayDialog("Android module required", "Install Android Build Support with SDK, NDK and OpenJDK in Unity Hub for this exact editor version.", "OK");
                return;
            }
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                EditorUtility.DisplayDialog("Switch build target", "Open File > Build Profiles, select Android and Switch Platform. Then run this menu again.", "OK");
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string path = EditorUtility.SaveFilePanel("Save Android test APK", "", "JalsaFamily-test", "apk");
            if (string.IsNullOrEmpty(path)) return;
            bool previousBundle = EditorUserBuildSettings.buildAppBundle;
            try
            {
                EditorUserBuildSettings.buildAppBundle = false;
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { UiProjectSetup.ScenePath },
                    locationPathName = path,
                    target = BuildTarget.Android,
                    options = BuildOptions.Development
                });
                if (report.summary.result == BuildResult.Succeeded)
                    EditorUtility.RevealInFinder(path);
                else Debug.LogError("JALSA_ANDROID_BUILD_" + report.summary.result + ": " + report.summary.totalErrors + " errors. See Console.");
            }
            finally { EditorUserBuildSettings.buildAppBundle = previousBundle; }
        }
    }
}
