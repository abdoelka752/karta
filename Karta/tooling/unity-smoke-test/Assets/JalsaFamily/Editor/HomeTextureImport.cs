using UnityEditor;
using UnityEngine;

namespace Jalsa.Family.Editor
{
    public sealed class HomeTextureImport:AssetPostprocessor
    {
        private const string Folder="Assets/JalsaFamily/Resources/JalsaHome";
        private void OnPreprocessTexture()
        {
            if(!assetPath.StartsWith(Folder+"V1/")&&!assetPath.StartsWith(Folder+"V2/"))return;
            var importer=(TextureImporter)assetImporter;
            importer.textureType=TextureImporterType.Default;importer.npotScale=TextureImporterNPOTScale.None;
            importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.isReadable=false;
            importer.maxTextureSize=1024;importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.filterMode=FilterMode.Bilinear;importer.wrapMode=TextureWrapMode.Clamp;
        }
        public static void EnsureImports()
        {
            foreach(var folder in new[]{Folder+"V1",Folder+"V2"})
            {
                if(!AssetDatabase.IsValidFolder(folder))continue;
                foreach(var guid in AssetDatabase.FindAssets("t:Texture2D",new[]{folder}))
                {
                    var importer=AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter;
                    if(importer!=null&&(importer.npotScale!=TextureImporterNPOTScale.None||importer.mipmapEnabled||!importer.alphaIsTransparency||importer.textureCompression!=TextureImporterCompression.Uncompressed||importer.maxTextureSize!=1024))importer.SaveAndReimport();
                }
            }
        }
    }
}
