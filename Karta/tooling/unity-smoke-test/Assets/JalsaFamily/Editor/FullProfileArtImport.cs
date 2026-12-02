using UnityEditor;
using UnityEngine;
namespace Jalsa.Family.Editor
{
    public sealed class FullProfileArtImport:AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if(!assetPath.StartsWith("Assets/JalsaFamily/Resources/JalsaFullProfileArtV1/"))return;
            var importer=(TextureImporter)assetImporter;
            importer.textureType=TextureImporterType.Default;importer.textureShape=TextureImporterShape.Texture2D;importer.npotScale=TextureImporterNPOTScale.None;
            importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.isReadable=false;
            string name=System.IO.Path.GetFileNameWithoutExtension(assetPath);
            importer.maxTextureSize=name.StartsWith("metric-")||name=="title-plaque"||name=="pedestal"?512:1024;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.filterMode=FilterMode.Bilinear;importer.wrapMode=TextureWrapMode.Clamp;
        }
    }
}
