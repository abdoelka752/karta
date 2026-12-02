using UnityEditor;
using UnityEngine;

namespace Jalsa.Family.Editor
{
    public sealed class CardTextureImport : AssetPostprocessor
    {
        private const string Folder = "Assets/JalsaFamily/Resources/JalsaCards/RedrawnV1/";
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder)) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Default;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false; importer.isReadable = false;
            importer.maxTextureSize = 512;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.filterMode = FilterMode.Bilinear; importer.wrapMode = TextureWrapMode.Clamp;
        }
    }
}
