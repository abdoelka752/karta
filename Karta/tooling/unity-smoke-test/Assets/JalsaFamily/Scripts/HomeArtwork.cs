using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private static readonly Dictionary<string,Texture2D> homeArt=new Dictionary<string,Texture2D>();
        private static Texture2D HomeTexture(string key)
        {
            if(!homeArt.TryGetValue(key,out var texture))
            {texture=UiArtwork.Load<Texture2D>((key=="logo"?"JalsaHomeV1/":"JalsaHomeV2/")+key);homeArt[key]=texture;}
            return texture;
        }
        private Image HomeLogo()
        {
            var logo=new Image {name="home-logo",image=HomeTexture("logo"),scaleMode=ScaleMode.ScaleToFit,tooltip=L("brand"),pickingMode=PickingMode.Ignore};
            logo.AddToClassList("home-logo");return logo;
        }
    }
}
