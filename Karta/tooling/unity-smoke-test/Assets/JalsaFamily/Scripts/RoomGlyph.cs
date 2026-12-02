using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public enum RoomIcon { Avatar, Plus, Power, Settings, Calendar, Heart, People, Chat, Grid, Pencil, Mic, Gift, Cards, Send, Minimize, MicMuted, Close, ChevronLeft, ChevronRight, Down, Exit, Clock, Ban, Profile, Share, Speaker, SpeakerMuted, Music, Shield, More, Lock, At, Image, Check, LockOpen, Copy }

    // Shared room-only functional icons; local painter remains an offline fallback.
    public sealed class RoomGlyph : VisualElement
    {
        public RoomIcon Icon { get; }
        private Color ink=Color.white;
        private Image vector;
        public Color Ink { get=>ink; set {ink=value;if(vector!=null)vector.tintColor=value;else MarkDirtyRepaint();} }
        private static readonly System.Collections.Generic.Dictionary<RoomIcon,VectorImage> Cache=new System.Collections.Generic.Dictionary<RoomIcon,VectorImage>();
        public static void ClearLucideCache()=>Cache.Clear();
        public static string LucideName(RoomIcon icon)
        {
            switch(icon)
            {
                case RoomIcon.Plus:return "plus";
                case RoomIcon.Power:return "power";
                case RoomIcon.Settings:return "settings";
                case RoomIcon.Calendar:return "calendar";
                case RoomIcon.Heart:return "heart";
                case RoomIcon.People:return "users";
                case RoomIcon.Chat:return "message-circle";
                case RoomIcon.Grid:return "layout-grid";
                case RoomIcon.Pencil:return "pencil";
                case RoomIcon.Mic:return "mic";
                case RoomIcon.Send:return "send";
                case RoomIcon.Minimize:return "minimize-2";
                case RoomIcon.MicMuted:return "mic-off";
                case RoomIcon.Close:return "x";
                case RoomIcon.ChevronLeft:return "chevron-left";
                case RoomIcon.ChevronRight:return "chevron-right";
                case RoomIcon.Down:return "arrow-down";
                case RoomIcon.Exit:return "log-out";
                case RoomIcon.Clock:return "clock";
                case RoomIcon.Ban:return "ban";
                case RoomIcon.Profile:return "user-round";
                case RoomIcon.Share:return "share-2";
                case RoomIcon.Speaker:return "volume-2";
                case RoomIcon.SpeakerMuted:return "volume-x";
                case RoomIcon.Music:return "music";
                case RoomIcon.Shield:return "shield";
                case RoomIcon.More:return "ellipsis";
                case RoomIcon.Lock:return "lock";
                case RoomIcon.At:return "at-sign";
                case RoomIcon.Image:return "image";
                case RoomIcon.Check:return "check";
                case RoomIcon.LockOpen:return "lock-open";
                case RoomIcon.Copy:return "copy";
                default:return null;
            }
        }
        private static VectorImage GetLucide(RoomIcon icon)
        {
            string name=LucideName(icon);if(name==null)return null;
            if(!Cache.TryGetValue(icon,out var asset)){asset=UiArtwork.Load<VectorImage>("JalsaLucide/"+name);Cache[icon]=asset;}
            return asset;
        }
        public RoomGlyph(RoomIcon icon,float size=24)
        {
            Icon=icon;AddToClassList("room-glyph");style.width=size;style.height=size;style.flexShrink=0;pickingMode=PickingMode.Ignore;
            var asset=GetLucide(icon);
            if(asset!=null)
            {
                vector=new Image{vectorImage=asset,scaleMode=ScaleMode.ScaleToFit,tintColor=ink,pickingMode=PickingMode.Ignore};
                vector.style.width=Length.Percent(100);vector.style.height=Length.Percent(100);Add(vector);
            }
            else generateVisualContent+=Draw;
        }
        private void Draw(MeshGenerationContext context)
        {
            float s=Mathf.Min(contentRect.width,contentRect.height);if(s<=0)return;
            var p=context.painter2D;p.strokeColor=Ink;p.lineWidth=s*.075f;p.lineCap=LineCap.Round;p.lineJoin=LineJoin.Round;
            Vector2 V(float x,float y)=>new Vector2(x*s,y*s);
            void Line(float x,float y,float a,float b){p.BeginPath();p.MoveTo(V(x,y));p.LineTo(V(a,b));p.Stroke();}
            void Circle(float x,float y,float r,bool fill=false){p.BeginPath();p.Arc(V(x,y),r*s,0,360);if(fill)p.Fill();else p.Stroke();}
            void Rect(float x,float y,float w,float h,float r=.07f)
            {
                p.BeginPath();p.MoveTo(V(x+r,y));p.LineTo(V(x+w-r,y));p.QuadraticCurveTo(V(x+w,y),V(x+w,y+r));
                p.LineTo(V(x+w,y+h-r));p.QuadraticCurveTo(V(x+w,y+h),V(x+w-r,y+h));p.LineTo(V(x+r,y+h));
                p.QuadraticCurveTo(V(x,y+h),V(x,y+h-r));p.LineTo(V(x,y+r));p.QuadraticCurveTo(V(x,y),V(x+r,y));p.ClosePath();p.Stroke();
            }
            switch(Icon)
            {
                case RoomIcon.Avatar:
                    p.fillColor=new Color32(194,184,204,255);Circle(.5f,.5f,.49f,true);
                    p.fillColor=new Color32(87,78,107,255);Circle(.5f,.37f,.16f,true);
                    p.BeginPath();p.MoveTo(V(.2f,.84f));p.BezierCurveTo(V(.21f,.52f),V(.79f,.52f),V(.8f,.84f));p.ClosePath();p.Fill();break;
                case RoomIcon.Copy:Rect(.32f,.32f,.48f,.52f,.07f);Line(.62f,.16f,.16f,.16f);Line(.16f,.16f,.16f,.68f);break;
                case RoomIcon.LockOpen:Rect(.22f,.43f,.56f,.45f);p.BeginPath();p.MoveTo(V(.34f,.43f));p.LineTo(V(.34f,.31f));p.QuadraticCurveTo(V(.34f,.10f),V(.50f,.10f));p.QuadraticCurveTo(V(.66f,.10f),V(.66f,.29f));p.Stroke();break;
                case RoomIcon.Lock:Rect(.22f,.43f,.56f,.45f);p.BeginPath();p.MoveTo(V(.34f,.43f));p.LineTo(V(.34f,.31f));p.QuadraticCurveTo(V(.34f,.10f),V(.50f,.10f));p.QuadraticCurveTo(V(.66f,.10f),V(.66f,.31f));p.LineTo(V(.66f,.43f));p.Stroke();break;
                case RoomIcon.At:Circle(.48f,.50f,.15f);p.BeginPath();p.Arc(V(.5f,.5f),s*.37f,45,360);p.Stroke();Line(.63f,.35f,.63f,.64f);Line(.63f,.64f,.83f,.64f);break;
                case RoomIcon.More:p.fillColor=Ink;foreach(float x in new[]{.24f,.5f,.76f})Circle(x,.5f,.065f,true);break;
                case RoomIcon.Plus:Line(.5f,.2f,.5f,.8f);Line(.2f,.5f,.8f,.5f);break;
                case RoomIcon.Power:p.BeginPath();p.Arc(V(.5f,.52f),s*.34f,310,590);p.Stroke();Line(.5f,.08f,.5f,.48f);break;
                case RoomIcon.Settings:
                    Circle(.5f,.5f,.28f);Circle(.5f,.5f,.1f);for(int i=0;i<8;i++){float a=i*Mathf.PI/4;Line(.5f+Mathf.Cos(a)*.28f,.5f+Mathf.Sin(a)*.28f,.5f+Mathf.Cos(a)*.39f,.5f+Mathf.Sin(a)*.39f);}break;
                case RoomIcon.Calendar:Rect(.18f,.22f,.64f,.63f);Line(.18f,.42f,.82f,.42f);Line(.34f,.12f,.34f,.3f);Line(.66f,.12f,.66f,.3f);break;
                case RoomIcon.Heart:
                    p.BeginPath();p.MoveTo(V(.5f,.85f));p.BezierCurveTo(V(-.1f,.42f),V(.15f,-.03f),V(.5f,.3f));p.BezierCurveTo(V(.85f,-.03f),V(1.1f,.42f),V(.5f,.85f));p.ClosePath();p.Stroke();break;
                case RoomIcon.People:Circle(.36f,.3f,.14f);p.BeginPath();p.MoveTo(V(.12f,.83f));p.BezierCurveTo(V(.1f,.49f),V(.62f,.49f),V(.61f,.83f));p.Stroke();p.BeginPath();p.Arc(V(.68f,.31f),s*.12f,270,450);p.Stroke();p.BeginPath();p.MoveTo(V(.69f,.55f));p.QuadraticCurveTo(V(.9f,.57f),V(.88f,.83f));p.Stroke();break;
                case RoomIcon.Chat:Rect(.14f,.16f,.72f,.59f);Line(.26f,.75f,.25f,.92f);Line(.25f,.92f,.47f,.76f);p.BeginPath();p.MoveTo(V(.32f,.46f));p.QuadraticCurveTo(V(.5f,.65f),V(.68f,.46f));p.Stroke();break;
                case RoomIcon.Image:Rect(.13f,.16f,.74f,.68f);Circle(.34f,.36f,.07f);Line(.16f,.72f,.44f,.48f);Line(.44f,.48f,.61f,.65f);Line(.61f,.65f,.73f,.54f);Line(.73f,.54f,.85f,.66f);break;
                case RoomIcon.Check:Line(.18f,.50f,.41f,.73f);Line(.41f,.73f,.84f,.27f);break;
                case RoomIcon.Grid:foreach(float x in new[]{.16f,.57f})foreach(float y in new[]{.16f,.57f})Rect(x,y,.26f,.26f,.03f);break;
                case RoomIcon.Pencil:Line(.18f,.8f,.65f,.2f);Line(.65f,.2f,.81f,.33f);Line(.81f,.33f,.35f,.9f);Line(.18f,.8f,.15f,.94f);Line(.15f,.94f,.35f,.9f);Line(.51f,.9f,.87f,.9f);break;
                case RoomIcon.Mic:case RoomIcon.MicMuted:Rect(.37f,.12f,.26f,.47f,.12f);p.BeginPath();p.Arc(V(.5f,.45f),s*.29f,0,180);p.Stroke();Line(.5f,.74f,.5f,.9f);Line(.34f,.9f,.66f,.9f);if(Icon==RoomIcon.MicMuted)Line(.15f,.16f,.86f,.88f);break;
                case RoomIcon.Gift:
                    p.fillColor=new Color32(131,72,231,255);Circle(.5f,.5f,.49f,true);p.fillColor=new Color32(160,105,246,255);Circle(.44f,.4f,.36f,true);
                    p.lineWidth=s*.065f;Rect(.24f,.44f,.52f,.36f,.03f);Rect(.2f,.34f,.6f,.13f,.03f);Line(.5f,.35f,.5f,.8f);
                    p.strokeColor=new Color32(255,216,98,255);p.BeginPath();p.MoveTo(V(.49f,.34f));p.BezierCurveTo(V(.1f,.3f),V(.38f,-.02f),V(.49f,.34f));p.BezierCurveTo(V(.75f,-.02f),V(.88f,.34f),V(.49f,.34f));p.Stroke();break;
                case RoomIcon.Cards:Rect(.17f,.25f,.48f,.61f);Rect(.37f,.12f,.46f,.63f);Circle(.6f,.43f,.08f);break;
                case RoomIcon.Send:Line(.14f,.21f,.88f,.5f);Line(.88f,.5f,.14f,.8f);Line(.14f,.8f,.3f,.5f);Line(.3f,.5f,.14f,.21f);Line(.3f,.5f,.88f,.5f);break;
                case RoomIcon.Close:Line(.23f,.23f,.77f,.77f);Line(.77f,.23f,.23f,.77f);break;
                case RoomIcon.ChevronLeft:Line(.65f,.2f,.35f,.5f);Line(.35f,.5f,.65f,.8f);break;
                case RoomIcon.ChevronRight:Line(.35f,.2f,.65f,.5f);Line(.65f,.5f,.35f,.8f);break;
                case RoomIcon.Down:Line(.5f,.16f,.5f,.83f);Line(.25f,.58f,.5f,.83f);Line(.5f,.83f,.75f,.58f);break;
                case RoomIcon.Exit:Rect(.12f,.13f,.48f,.74f);Line(.43f,.5f,.9f,.5f);Line(.7f,.3f,.9f,.5f);Line(.9f,.5f,.7f,.7f);break;
                case RoomIcon.Clock:Circle(.5f,.5f,.36f);Line(.5f,.5f,.5f,.28f);Line(.5f,.5f,.68f,.61f);break;
                case RoomIcon.Ban:Circle(.5f,.5f,.36f);Line(.25f,.25f,.75f,.75f);break;
                case RoomIcon.Profile:Circle(.5f,.3f,.18f);p.BeginPath();p.MoveTo(V(.15f,.88f));p.BezierCurveTo(V(.15f,.47f),V(.85f,.47f),V(.85f,.88f));p.Stroke();break;
                case RoomIcon.Share:Line(.18f,.45f,.18f,.85f);Line(.18f,.85f,.82f,.85f);Line(.82f,.85f,.82f,.59f);Line(.42f,.59f,.81f,.19f);Line(.57f,.19f,.81f,.19f);Line(.81f,.19f,.81f,.43f);break;
                case RoomIcon.Speaker:case RoomIcon.SpeakerMuted:
                    p.BeginPath();p.MoveTo(V(.12f,.38f));p.LineTo(V(.32f,.38f));p.LineTo(V(.58f,.18f));p.LineTo(V(.58f,.82f));p.LineTo(V(.32f,.62f));p.LineTo(V(.12f,.62f));p.ClosePath();p.Stroke();
                    if(Icon==RoomIcon.SpeakerMuted){Line(.72f,.35f,.92f,.65f);Line(.92f,.35f,.72f,.65f);}else{p.BeginPath();p.Arc(V(.58f,.5f),s*.28f,310,410);p.Stroke();}break;
                case RoomIcon.Music:Line(.4f,.72f,.4f,.2f);Line(.4f,.2f,.82f,.12f);Line(.82f,.12f,.82f,.61f);Circle(.27f,.72f,.13f);Circle(.69f,.61f,.13f);break;
                case RoomIcon.Shield:p.BeginPath();p.MoveTo(V(.5f,.12f));p.LineTo(V(.84f,.25f));p.LineTo(V(.81f,.58f));p.QuadraticCurveTo(V(.75f,.8f),V(.5f,.91f));p.QuadraticCurveTo(V(.25f,.8f),V(.19f,.58f));p.LineTo(V(.16f,.25f));p.ClosePath();p.Stroke();break;
                case RoomIcon.Minimize:Rect(.14f,.16f,.72f,.58f);Rect(.55f,.55f,.34f,.3f);break;
            }
        }
    }
}
