using System.Collections.Generic;
using Jalsa.Rules.Cards;
using UnityEngine;

namespace Jalsa.Family.UI
{
    public static class CardArtwork
    {
        private static readonly Dictionary<int, Texture2D> textures = new Dictionary<int, Texture2D>();
        public static void ClearArtworkCache()=>textures.Clear();
        private static readonly string[] suits = { "coins", "cups", "swords", "clubs" };
        public static Texture2D Face(int rank, int suit)
        {
            int id = SpanishCard.From((SpanishSuit)suit,rank).Id;
            if (!textures.TryGetValue(id, out var texture))
            {
                string file = id.ToString("00") + "_" + suits[suit] + "_" + rank.ToString("00");
                texture = UiArtwork.Load<Texture2D>("JalsaCards/RedrawnV1/" + file);
                if (texture == null) Debug.LogError("Missing card artwork: " + file);
                textures[id] = texture;
            }
            return texture;
        }
    }
}
