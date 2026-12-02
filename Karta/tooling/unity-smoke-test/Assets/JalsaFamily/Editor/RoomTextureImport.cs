using UnityEditor;
using UnityEngine;

namespace Jalsa.Family.Editor
{
    public sealed class RoomTextureImport:AssetPostprocessor
    {
        private const string Folder="Assets/JalsaFamily/Resources/JalsaRoomV1/";
        private void OnPreprocessTexture()
        {
            if(!assetPath.StartsWith(Folder))return;
            Configure((TextureImporter)assetImporter);
        }
        private static void Configure(TextureImporter importer)
        {
            importer.textureType=TextureImporterType.Default;importer.npotScale=TextureImporterNPOTScale.None;
            importer.mipmapEnabled=false;importer.isReadable=false;importer.alphaIsTransparency=false;
            importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=1024;
            importer.filterMode=FilterMode.Bilinear;importer.wrapMode=TextureWrapMode.Clamp;
        }
        public static void EnsureImports()
        {
            if(!AssetDatabase.IsValidFolder(Folder.TrimEnd('/')))return;
            foreach(var guid in AssetDatabase.FindAssets("t:Texture2D",new[]{Folder.TrimEnd('/')}))
            {
                var importer=AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid)) as TextureImporter;
                if(importer!=null&&(importer.npotScale!=TextureImporterNPOTScale.None||importer.mipmapEnabled||importer.isReadable||importer.alphaIsTransparency||importer.maxTextureSize!=1024||importer.textureCompression!=TextureImporterCompression.Uncompressed))
                {Configure(importer);importer.SaveAndReimport();}
            }
        }
    }
}
