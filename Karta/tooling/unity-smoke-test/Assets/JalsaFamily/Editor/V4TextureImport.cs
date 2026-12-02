using UnityEditor;

namespace Jalsa.Family.Editor
{
    // Scoped UI artwork only; never changes unrelated game textures.
    public sealed class V4TextureImport:AssetPostprocessor
    {
        // Assets can arrive before this editor assembly recompiles. Repair only this
        // folder so the first import cannot leave NPOT icons stretched to powers of two.
        public static void EnsurePaintedImports()
        {
            foreach(var folder in new[]{"Assets/JalsaFamily/Resources/JalsaPainted","Assets/JalsaFamily/Resources/JalsaReferenceV2"})
            {
                if(!AssetDatabase.IsValidFolder(folder))continue;
                foreach(var guid in AssetDatabase.FindAssets("t:Texture2D",new[]{folder}))
                {
                var importer=AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter;
                if(importer!=null&&(importer.npotScale!=TextureImporterNPOTScale.None||importer.mipmapEnabled||!importer.alphaIsTransparency||importer.textureCompression!=TextureImporterCompression.Uncompressed||importer.maxTextureSize!=256))
                    importer.SaveAndReimport();
                }
            }
        }
        private void OnPreprocessTexture()
        {
            bool painted=assetPath.StartsWith("Assets/JalsaFamily/Resources/JalsaPainted/")||assetPath.StartsWith("Assets/JalsaFamily/Resources/JalsaReferenceV2/");
            if(!painted&&!assetPath.StartsWith("Assets/JalsaFamily/Resources/JalsaV4/"))return;
            var importer=(TextureImporter)assetImporter;
            importer.textureType=TextureImporterType.Default;importer.alphaIsTransparency=true;
            importer.mipmapEnabled=false;importer.isReadable=false;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.maxTextureSize=painted?256:assetPath.Contains("/Icons/")?128:1024;
            if(painted){importer.npotScale=TextureImporterNPOTScale.None;importer.filterMode=UnityEngine.FilterMode.Bilinear;}
            importer.wrapMode=UnityEngine.TextureWrapMode.Clamp;
        }
    }
}
