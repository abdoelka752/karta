using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    [Serializable]
    public sealed class UiArtworkEntry
    {
        public string Key;
        public string AssetPath;
        public bool IsVector;
        // Original references stay lazy: catalog loading must not preload all330 textures.
        public UnityEngine.Object Original => IsVector ? (UnityEngine.Object)Resources.Load<VectorImage>(Key) : Resources.Load<Texture2D>(Key);
        public UnityEngine.Object Replacement;
        public UnityEngine.Object Current => Replacement != null ? Replacement : Original;
    }

    // Appearance only. No account data, permissions or game rules belong here.
    public sealed class UiArtworkCatalog : ScriptableObject
    {
        public List<UiArtworkEntry> Entries = new List<UiArtworkEntry>();
    }

    public static class UiArtwork
    {
        public const string CatalogKey = "JalsaArtworkCatalog";
        private static UiArtworkCatalog catalog;
        private static Dictionary<string, UiArtworkEntry> entries;
        public static UiArtworkCatalog Catalog
        {
            get
            {
                if(catalog!=null)return catalog;
#if UNITY_EDITOR
                // Use the editable imported asset, not an older Resources instance after reimport.
                catalog=UnityEditor.AssetDatabase.LoadAssetAtPath<UiArtworkCatalog>("Assets/JalsaFamily/Resources/JalsaArtworkCatalog.asset");
#else
                catalog=Resources.Load<UiArtworkCatalog>(CatalogKey);
#endif
                return catalog;
            }
        }
        public static T Load<T>(string key) where T : UnityEngine.Object
        {
            if (entries == null)
            {
                entries = new Dictionary<string, UiArtworkEntry>(StringComparer.Ordinal);
                if (Catalog != null)
                    foreach (var entry in Catalog.Entries)
                        if (!string.IsNullOrEmpty(entry.Key)) entries[entry.Key] = entry;
            }
            if (entries.TryGetValue(key, out var value) && value.Replacement is T replacement) return replacement;
            return Resources.Load<T>(key);
        }
        public static void Invalidate()
        {
            catalog = null; entries = null;
            SymbolElement.ClearArtworkCache(); RoomGlyph.ClearLucideCache(); CardArtwork.ClearArtworkCache();
        }
    }
}
