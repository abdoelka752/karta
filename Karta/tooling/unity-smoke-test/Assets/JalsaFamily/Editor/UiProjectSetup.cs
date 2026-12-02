using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;
using Jalsa.Family.UI;

namespace Jalsa.Family.Editor
{
    public static class UiProjectSetup
    {
        private const string Base="Assets/JalsaFamily/";
        public const string ScenePath=Base+"Scenes/JalsaFamilyUI.unity";

        [MenuItem("Jalsa Family/Prepare UI scene")]
        public static void Install()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before preparing scene.");
            Directory.CreateDirectory(Base+"Resources");Directory.CreateDirectory(Base+"Scenes");
            AssetDatabase.Refresh();
            V4TextureImport.EnsurePaintedImports();
            HomeTextureImport.EnsureImports();
            RoomTextureImport.EnsureImports();
            EnableArabicGenerator();
            var font=AssetDatabase.LoadAssetAtPath<Font>(Base+"Fonts/NotoSansArabic.ttf");
            if(font==null)throw new InvalidOperationException("Noto Sans Arabic font is missing.");
            var asset=AssetDatabase.LoadAssetAtPath<FontAsset>(Base+"Resources/JalsaArabic.asset");
            if(asset==null)
            {
                asset=FontAsset.CreateFontAsset(font);asset.name="JalsaArabic";asset.atlasPopulationMode=AtlasPopulationMode.Dynamic;
                AssetDatabase.CreateAsset(asset,Base+"Resources/JalsaArabic.asset");
                if(asset.material!=null)AssetDatabase.AddObjectToAsset(asset.material,asset);
                foreach(var texture in asset.atlasTextures)if(texture!=null)AssetDatabase.AddObjectToAsset(texture,asset);
            }
            var text=AssetDatabase.LoadAssetAtPath<PanelTextSettings>(Base+"UI/JalsaText.asset");
            var displaySource=AssetDatabase.LoadAssetAtPath<Font>(Base+"Fonts/BalooBhaijaan2Bold.ttf");
            if(displaySource==null)throw new InvalidOperationException("Home display font is missing.");
            var display=AssetDatabase.LoadAssetAtPath<FontAsset>(Base+"Resources/JalsaDisplay.asset");
            if(display!=null&&display.sourceFontFile!=displaySource){AssetDatabase.DeleteAsset(Base+"Resources/JalsaDisplay.asset");display=null;}
            if(display==null)
            {
                display=FontAsset.CreateFontAsset(displaySource);display.name="JalsaDisplay";display.atlasPopulationMode=AtlasPopulationMode.Dynamic;
                AssetDatabase.CreateAsset(display,Base+"Resources/JalsaDisplay.asset");
                if(display.material!=null)AssetDatabase.AddObjectToAsset(display.material,display);
                foreach(var texture in display.atlasTextures)if(texture!=null)AssetDatabase.AddObjectToAsset(texture,display);
            }
            if(text==null){text=ScriptableObject.CreateInstance<PanelTextSettings>();AssetDatabase.CreateAsset(text,Base+"UI/JalsaText.asset");}
            text.defaultFontAsset=asset;EditorUtility.SetDirty(text);
            var panel=AssetDatabase.LoadAssetAtPath<PanelSettings>(Base+"UI/JalsaPanel.asset");
            if(panel==null){panel=ScriptableObject.CreateInstance<PanelSettings>();AssetDatabase.CreateAsset(panel,Base+"UI/JalsaPanel.asset");}
            panel.scaleMode=PanelScaleMode.ScaleWithScreenSize;panel.referenceResolution=new Vector2Int(390,844);
            panel.screenMatchMode=PanelScreenMatchMode.MatchWidthOrHeight;panel.match=.5f;
            panel.textSettings=text;panel.themeStyleSheet=AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Base+"UI/JalsaTheme.tss");
            panel.targetTexture=null;EditorUtility.SetDirty(panel);
            // A new stylesheet/texture can arrive after UXML's first import.
            // Rebind this shell after its artwork dependencies exist.
            if(File.Exists(Base+"UI/Home/HomeArtwork.uss"))AssetDatabase.ImportAsset(Base+"UI/Home/HomeArtwork.uss",ImportAssetOptions.ForceUpdate);
            if(File.Exists(Base+"UI/Home/HomeLounge.uss"))AssetDatabase.ImportAsset(Base+"UI/Home/HomeLounge.uss",ImportAssetOptions.ForceUpdate);
            if(File.Exists(Base+"UI/Room/RoomSocial.uss"))AssetDatabase.ImportAsset(Base+"UI/Room/RoomSocial.uss",ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset(Base+"UI/JalsaShell.uxml",ImportAssetOptions.ForceUpdate);
            var uxml=AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Base+"UI/JalsaShell.uxml");
            if(uxml==null)throw new InvalidOperationException("UI shell UXML did not import.");
            if(File.Exists(ScenePath))
            {
                if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().path!=ScenePath)EditorSceneManager.OpenScene(ScenePath);
            }
            else
            {
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var cameraObject=new GameObject("UI Background Camera");var camera=cameraObject.AddComponent<Camera>();camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color32(23,14,36,255);
                var root=new GameObject("Jalsa Family UI");var doc=root.AddComponent<UIDocument>();doc.panelSettings=panel;doc.visualTreeAsset=uxml;
                root.AddComponent<JalsaApp>();root.AddComponent<UiReviewCapture>();
                EditorSceneManager.SaveScene(scene,ScenePath);
            }
            PlayerSettings.companyName="Jalsa Family";PlayerSettings.productName="Jalsa Family UI Preview";
            PlayerSettings.defaultScreenWidth=390;PlayerSettings.defaultScreenHeight=844;
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToLandscapeLeft=false;PlayerSettings.allowedAutorotateToLandscapeRight=false;
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            AssetDatabase.SaveAssets();
            OpenGameView();
            Debug.Log("JALSA_UI_SETUP_PASS: native UI scene saved; no gameplay or backend.");
            if(File.Exists("Temp/JalsaUIReview.request"))EditorApplication.delayCall+=()=>EditorApplication.isPlaying=true;
        }

        // Explicit opt-in. Source fonts are obtained by the developer from their
        // official distributors and imported with their respective license files.
        [MenuItem("Jalsa Family/Install selected UI fonts")]
        public static void InstallSelectedUiFonts()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode first.");
            AssetDatabase.Refresh();
            var naskh=AssetDatabase.LoadAssetAtPath<Font>(Base+"Fonts/NotoNaskhArabicUI-Regular.ttf");
            var roboto=AssetDatabase.LoadAssetAtPath<Font>(Base+"Fonts/Roboto-Regular.ttf");
            var previous=AssetDatabase.LoadAssetAtPath<FontAsset>(Base+"Resources/JalsaArabic.asset");
            if(previous==null)
            {
                EditorUtility.DisplayDialog("UI fonts","The original JalsaArabic font asset is missing. Run Jalsa Family > Prepare UI scene first, then retry.","OK");
                return;
            }
            // Prefer the UI family, but allow the user's already imported regular Naskh.
            // The two variants are not identical; never silently rename the source file.
            if(naskh==null)
            {
                naskh=AssetDatabase.LoadAssetAtPath<Font>(Base+"Fonts/NotoNaskhArabic-Regular.ttf");
                if(naskh==null)
                {
                    EditorUtility.DisplayDialog("UI fonts","Import NotoNaskhArabicUI-Regular.ttf or NotoNaskhArabic-Regular.ttf into Assets/JalsaFamily/Fonts. The old font remains active.","OK");
                    return;
                }
                if(!EditorUtility.DisplayDialog("UI fonts","Found Noto Naskh Arabic Regular (not the UI variant). Use this font for Arabic?","Use imported font","Cancel"))return;
            }
            // Preserve any already-generated asset rather than deleting or replacing it silently.
            var existingArabic=AssetDatabase.LoadAssetAtPath<FontAsset>(Base+"Resources/JalsaNaskhUI.asset");
            var existingLatin=AssetDatabase.LoadAssetAtPath<FontAsset>(Base+"Resources/JalsaRobotoUI.asset");
            if((existingArabic!=null&&existingArabic.sourceFontFile!=naskh)||
                (roboto!=null&&existingLatin!=null&&existingLatin.sourceFontFile!=roboto))
            {
                EditorUtility.DisplayDialog("UI fonts","An optional generated font asset uses another source. Move that generated asset out of Resources (keep its .meta file), then retry. Original fonts are unchanged.","OK");
                return;
            }
            var arabic=EnsureOptionalFont(naskh,"JalsaNaskhUI");
            var latin=roboto!=null?EnsureOptionalFont(roboto,"JalsaRobotoUI"):null;
            // No reciprocal fallback cycle: Latin -> previous; Arabic -> Latin -> previous.
            if(latin!=null)
            {
                latin.fallbackFontAssetTable=new System.Collections.Generic.List<FontAsset>{previous};
                EditorUtility.SetDirty(latin);
            }
            arabic.fallbackFontAssetTable=latin!=null
                ?new System.Collections.Generic.List<FontAsset>{latin,previous}
                :new System.Collections.Generic.List<FontAsset>{previous};
            EditorUtility.SetDirty(arabic);
            AssetDatabase.SaveAssets();
            Debug.Log("Jalsa optional UI font assets ready: "+AssetDatabase.GetAssetPath(naskh)+". Restart Play Mode and review all locales; no visual test was performed.");
            EditorUtility.DisplayDialog("UI fonts","Arabic font ready: "+naskh.name+". "+(latin!=null?"Roboto is ready.":"French/English keep their existing font if no optional Latin asset is installed.")+" Enter Play Mode to review.","OK");
        }

        [MenuItem("Jalsa Family/Fonts/Use selected font for Arabic UI")]
        public static void UseSelectedArabicFont()
        {
            if(EditorApplication.isPlaying){EditorUtility.DisplayDialog("UI fonts","Stop Play Mode first.","OK");return;}
            var source=Selection.activeObject as Font;
            if(source==null){EditorUtility.DisplayDialog("UI fonts","Select the imported .ttf or .otf in the Project window first.","OK");return;}
            var path=AssetDatabase.GetAssetPath(source);
            var previous=AssetDatabase.LoadAssetAtPath<FontAsset>(Base+"Resources/JalsaArabic.asset");
            if(previous==null){EditorUtility.DisplayDialog("UI fonts","Run Prepare UI scene first.","OK");return;}
            if(!EditorUtility.DisplayDialog("UI fonts","Use "+source.name+" for Arabic? Select a licensed Arabic font, preferably a static UI Medium TTF. Existing fonts will be kept.","Use font","Cancel"))return;
            var key="JalsaArabic_"+AssetDatabase.AssetPathToGUID(path);
            var asset=EnsureOptionalFont(source,key);
            asset.atlasPopulationMode=AtlasPopulationMode.Dynamic;
            asset.fallbackFontAssetTable=new System.Collections.Generic.List<FontAsset>{previous};
            EditorUtility.SetDirty(asset);
            File.WriteAllText(Base+"Resources/JalsaArabicChoice.txt",key);
            AssetDatabase.ImportAsset(Base+"Resources/JalsaArabicChoice.txt",ImportAssetOptions.ForceUpdate);
            AssetDatabase.SaveAssets();
            Debug.Log("JALSA_FONT_CHOICE: "+path+" -> "+key);
            EditorUtility.DisplayDialog("UI fonts","Selected: "+source.name+". Enter Play Mode, then Jalsa Family > Fonts > Compare in Game View.","OK");
        }

        [MenuItem("Jalsa Family/Fonts/Use original Arabic font")]
        public static void RestoreOriginalArabicFont()
        {
            if(EditorApplication.isPlaying){EditorUtility.DisplayDialog("UI fonts","Stop Play Mode first.","OK");return;}
            File.WriteAllText(Base+"Resources/JalsaArabicChoice.txt","JalsaArabic");
            AssetDatabase.ImportAsset(Base+"Resources/JalsaArabicChoice.txt",ImportAssetOptions.ForceUpdate);
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Jalsa Family/Fonts/Compare in Game View")]
        public static void CompareArabicFonts()
        {
            if(!EditorApplication.isPlaying){EditorUtility.DisplayDialog("UI fonts","Enter Play Mode first.","OK");return;}
            var app=UnityEngine.Object.FindFirstObjectByType<JalsaApp>();
            if(app!=null)app.ShowTypographyComparison();
            else EditorUtility.DisplayDialog("UI fonts","Open the Jalsa Family UI scene first.","OK");
        }

        private static FontAsset EnsureOptionalFont(Font source,string name)
        {
            var path=Base+"Resources/"+name+".asset";
            var asset=AssetDatabase.LoadAssetAtPath<FontAsset>(path);
            if(asset!=null)
            {
                if(asset.sourceFontFile!=source)throw new InvalidOperationException("Existing font asset uses another source: "+path);
                return asset;
            }
            asset=FontAsset.CreateFontAsset(source);asset.name=name;asset.atlasPopulationMode=AtlasPopulationMode.Dynamic;
            AssetDatabase.CreateAsset(asset,path);
            if(asset.material!=null)AssetDatabase.AddObjectToAsset(asset.material,asset);
            foreach(var texture in asset.atlasTextures)if(texture!=null)AssetDatabase.AddObjectToAsset(texture,asset);
            return asset;
        }

        private static void EnableArabicGenerator()
        {
            var types=AppDomain.CurrentDomain.GetAssemblies().Where(a=>a.GetName().Name.StartsWith("Unity",StringComparison.Ordinal)).SelectMany(a=>
            {
                try { return a.GetTypes(); }
                catch(ReflectionTypeLoadException e){return e.Types.Where(t=>t!=null).ToArray();}
            }).ToArray();
            var type=types.FirstOrDefault(t=>t.Name=="UIToolkitProjectSettings");
            if(type==null)throw new InvalidOperationException("Cannot find UI Toolkit project settings for installed editor.");
            const BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance|BindingFlags.FlattenHierarchy;
            var property=type.GetProperty("enableAdvancedText",flags);
            if(property==null)throw new InvalidOperationException("Advanced text setting not available.");
            object target=null;
            if(!property.GetSetMethod(true).IsStatic)target=type.GetProperty("instance",flags)?.GetValue(null);
            property.SetValue(target,true);
            if(!(bool)property.GetValue(target))throw new InvalidOperationException("Advanced text did not enable.");
            Debug.Log("JALSA_ATG_ENABLED");
        }

        private static void OpenGameView()
        {
            var type=typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView");
            if(type==null)return;
            var window=EditorWindow.GetWindow(type);window.Show();window.Focus();
            // Editor-only sizing convenience; UI runtime does not rely on this internal API.
            try
            {
                var asm=typeof(UnityEditor.Editor).Assembly;
                var sizesType=asm.GetType("UnityEditor.GameViewSizes");
                var sizes=sizesType.GetProperty("instance",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.FlattenHierarchy).GetValue(null);
                var getGroup=sizesType.GetMethod("GetGroup");
                var group=getGroup.Invoke(sizes,new[]{Enum.Parse(getGroup.GetParameters()[0].ParameterType,"Standalone")});
                var groupType=group.GetType();
                int built=(int)groupType.GetMethod("GetBuiltinCount").Invoke(group,null);
                int custom=(int)groupType.GetMethod("GetCustomCount").Invoke(group,null);
                int index=-1;
                for(int i=0;i<built+custom;i++)
                {
                    var size=groupType.GetMethod("GetGameViewSize").Invoke(group,new object[]{i});
                    var w=size.GetType().GetProperty("width");var h=size.GetType().GetProperty("height");
                    if(w!=null&&h!=null&&(int)w.GetValue(size)==390&&(int)h.GetValue(size)==844){index=i;break;}
                }
                if(index<0)
                {
                    var sizeType=asm.GetType("UnityEditor.GameViewSize");var enumType=asm.GetType("UnityEditor.GameViewSizeType");
                    var size=Activator.CreateInstance(sizeType,new[]{Enum.Parse(enumType,"FixedResolution"),(object)390,844,"Jalsa portrait"});
                    groupType.GetMethod("AddCustomSize").Invoke(group,new[]{size});index=built+custom;
                }
                type.GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance)?.SetValue(window,index);
            }
            catch(Exception e){Debug.LogWarning("Jalsa Game view sizing convenience unavailable: "+e.GetType().Name);}
        }

        [MenuItem("Jalsa Family/Run UI review captures")]
        public static void Review()
        {
            Directory.CreateDirectory("Temp");File.WriteAllText("Temp/JalsaUIReview.request","capture");
            if(EditorApplication.isPlaying) {Debug.LogWarning("Restart Play Mode to consume UI review request.");return;}
            Install();
        }
    }
}
