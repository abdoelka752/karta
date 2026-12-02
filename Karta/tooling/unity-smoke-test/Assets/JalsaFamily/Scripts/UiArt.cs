using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public enum UiSymbol { Home, Rooms, Friends, Shop, Profile, Settings, Back, Cards, Dice, Draughts, Chess, Mic, Chat, People, Coin, Cup, Sword, Club, Trophy, Plus, Lock, Bell, Heart, ToolsGrid, Share, Speaker, SpeakerMuted, Music, Minimize, Power, Tasks, Calendar, Crown, Level }

    // Generated painted artwork; code-drawn fallback is retained for missing resources.
    public sealed class SymbolElement : VisualElement
    {
        public UiSymbol Symbol { get; }
        private Color ink=new Color32(105,97,216,255);
        private bool mirror;
        private Image graphic;
        public bool UsesPaintedArt { get; private set; }
        private static readonly System.Collections.Generic.Dictionary<UiSymbol,Texture2D> textures=new System.Collections.Generic.Dictionary<UiSymbol,Texture2D>();
        public static void ClearArtworkCache()=>textures.Clear();
        public Color Ink { get=>ink;set {ink=value;if(graphic!=null)graphic.tintColor=UsesPaintedArt?Color.white:value;MarkDirtyRepaint();} }
        public bool Mirror { get=>mirror;set {mirror=value;if(graphic!=null)graphic.style.scale=new Scale(new Vector3(value?-1:1,1,1));} }

        public SymbolElement(UiSymbol symbol, float size = 24)
        {
            Symbol = symbol;
            style.width = size;
            style.height = size;
            style.flexShrink = 0;
            pickingMode = PickingMode.Ignore;
            if(!textures.TryGetValue(symbol,out var texture)){texture=UiArtwork.Load<Texture2D>("JalsaReferenceV2/Icons/"+(symbol==UiSymbol.Cup?UiSymbol.Trophy:symbol));textures[symbol]=texture;}
            UsesPaintedArt=texture!=null;
            if(texture!=null)
            {
                graphic=new Image{image=texture,tintColor=Color.white,scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};graphic.AddToClassList("painted-symbol");
                graphic.style.width=Length.Percent(100);graphic.style.height=Length.Percent(100);Add(graphic);
            }
            else generateVisualContent += Draw;
        }

        private void Draw(MeshGenerationContext context)
        {
            var p = context.painter2D;
            float s = Mathf.Min(contentRect.width, contentRect.height);
            if (s <= 0) return;
            p.strokeColor = Ink; p.fillColor = Ink; p.lineWidth = Mathf.Max(1.5f, s / 15);
            void Line(float x, float y, float u, float v) { if(Mirror){x=1-x;u=1-u;} p.BeginPath(); p.MoveTo(new Vector2(x * s, y * s)); p.LineTo(new Vector2(u * s, v * s)); p.Stroke(); }
            void Circle(float x, float y, float radius, bool fill = false) { p.BeginPath(); p.Arc(new Vector2(x*s, y*s), radius*s, 0, 360); if (fill) p.Fill(); else p.Stroke(); }
            void Box(float x, float y, float w, float h) { p.BeginPath(); p.MoveTo(new Vector2(x*s,y*s)); p.LineTo(new Vector2((x+w)*s,y*s)); p.LineTo(new Vector2((x+w)*s,(y+h)*s)); p.LineTo(new Vector2(x*s,(y+h)*s)); p.ClosePath(); p.Stroke(); }
            switch (Symbol)
            {
                case UiSymbol.Minimize:
                    Box(.1f,.15f,.8f,.65f);Box(.52f,.47f,.33f,.28f);break;
                case UiSymbol.Power:
                    p.BeginPath();p.Arc(new Vector2(.5f*s,.54f*s),.35f*s,310,590);p.Stroke();Line(.5f,.07f,.5f,.48f);break;
                case UiSymbol.ToolsGrid:
                    Box(.12f,.12f,.3f,.3f);Box(.58f,.12f,.3f,.3f);Box(.12f,.58f,.3f,.3f);Box(.58f,.58f,.3f,.3f);break;
                case UiSymbol.Share:
                    Line(.16f,.48f,.16f,.85f);Line(.16f,.85f,.82f,.85f);Line(.82f,.85f,.82f,.59f);
                    Line(.42f,.59f,.81f,.19f);Line(.55f,.19f,.81f,.19f);Line(.81f,.19f,.81f,.45f);break;
                case UiSymbol.Speaker: case UiSymbol.SpeakerMuted:
                    Box(.12f,.38f,.2f,.25f);Line(.32f,.38f,.58f,.18f);Line(.58f,.18f,.58f,.82f);Line(.58f,.82f,.32f,.63f);
                    if(Symbol==UiSymbol.SpeakerMuted){Line(.71f,.35f,.94f,.65f);Line(.71f,.65f,.94f,.35f);}
                    else {p.BeginPath();p.Arc(new Vector2(.58f*s,.5f*s),.3f*s,310,410);p.Stroke();}break;
                case UiSymbol.Music:
                    Line(.4f,.69f,.4f,.2f);Line(.4f,.2f,.82f,.1f);Line(.82f,.1f,.82f,.61f);Circle(.27f,.72f,.13f);Circle(.69f,.65f,.13f);break;
                case UiSymbol.Heart:
                    p.BeginPath();p.MoveTo(new Vector2(.5f*s,.87f*s));
                    p.BezierCurveTo(new Vector2(-.2f*s,.38f*s),new Vector2(.15f*s,-.08f*s),new Vector2(.5f*s,.28f*s));
                    p.BezierCurveTo(new Vector2(.85f*s,-.08f*s),new Vector2(1.2f*s,.38f*s),new Vector2(.5f*s,.87f*s));p.ClosePath();p.Stroke();break;
                case UiSymbol.Bell:
                    p.BeginPath();p.Arc(new Vector2(.5f*s,.42f*s),.26f*s,180,360);p.Stroke();
                    Line(.24f,.42f,.24f,.72f);Line(.76f,.42f,.76f,.72f);Line(.17f,.74f,.83f,.74f);Circle(.5f,.85f,.07f);Line(.5f,.08f,.5f,.16f);break;
                case UiSymbol.Home:
                    Line(.1f,.45f,.5f,.12f); Line(.5f,.12f,.9f,.45f); Box(.23f,.42f,.54f,.43f); Box(.44f,.61f,.15f,.24f); break;
                case UiSymbol.Rooms: case UiSymbol.Chat:
                    Box(.13f,.18f,.74f,.56f); Line(.3f,.74f,.22f,.93f); Line(.22f,.93f,.49f,.74f); Circle(.32f,.46f,.025f,true); Circle(.5f,.46f,.025f,true); Circle(.68f,.46f,.025f,true); break;
                case UiSymbol.Friends: case UiSymbol.People:
                    Circle(.35f,.31f,.15f); Circle(.74f,.35f,.12f); Line(.12f,.85f,.13f,.65f); Line(.13f,.65f,.35f,.54f); Line(.35f,.54f,.57f,.65f); Line(.57f,.65f,.59f,.85f); Line(.65f,.59f,.86f,.68f); Line(.86f,.68f,.9f,.84f); break;
                case UiSymbol.Shop:
                    Box(.18f,.43f,.64f,.43f); Box(.12f,.23f,.76f,.2f); Line(.25f,.12f,.75f,.12f); Line(.25f,.12f,.12f,.23f); Line(.75f,.12f,.88f,.23f); Box(.43f,.61f,.18f,.25f); break;
                case UiSymbol.Profile:
                    Circle(.5f,.31f,.19f); p.BeginPath(); p.Arc(new Vector2(.5f*s,.83f*s),.3f*s,180,360); p.Stroke(); break;
                case UiSymbol.Settings:
                    Circle(.5f,.5f,.28f); Circle(.5f,.5f,.1f); for (int i=0;i<8;i++) { float a=i*Mathf.PI/4; Line(.5f+Mathf.Cos(a)*.29f,.5f+Mathf.Sin(a)*.29f,.5f+Mathf.Cos(a)*.42f,.5f+Mathf.Sin(a)*.42f); } break;
                case UiSymbol.Back: Line(.68f,.16f,.31f,.5f); Line(.31f,.5f,.68f,.84f); break;
                case UiSymbol.Cards:
                    Box(.18f,.18f,.52f,.7f); Box(.35f,.1f,.48f,.68f); Circle(.59f,.42f,.1f); break;
                case UiSymbol.Dice:
                    Box(.12f,.12f,.76f,.76f); Circle(.3f,.3f,.045f,true); Circle(.5f,.5f,.045f,true); Circle(.7f,.7f,.045f,true); break;
                case UiSymbol.Draughts:
                    Box(.1f,.1f,.8f,.8f); Line(.37f,.1f,.37f,.9f); Line(.64f,.1f,.64f,.9f); Line(.1f,.37f,.9f,.37f); Line(.1f,.64f,.9f,.64f); Circle(.5f,.5f,.1f,true); break;
                case UiSymbol.Chess:
                    Line(.2f,.87f,.82f,.87f); Line(.25f,.77f,.75f,.77f); Line(.3f,.77f,.42f,.47f); Line(.7f,.77f,.58f,.47f); Circle(.5f,.37f,.14f); Line(.5f,.05f,.5f,.22f); Line(.42f,.12f,.58f,.12f); break;
                case UiSymbol.Mic:
                    Box(.36f,.12f,.28f,.48f); p.BeginPath(); p.Arc(new Vector2(.5f*s,.44f*s),.3f*s,0,180); p.Stroke(); Line(.5f,.74f,.5f,.9f); Line(.32f,.9f,.68f,.9f); break;
                case UiSymbol.Coin: Circle(.5f,.5f,.37f); Circle(.5f,.5f,.25f); Line(.5f,.31f,.5f,.69f); break;
                case UiSymbol.Cup: case UiSymbol.Trophy:
                    Line(.23f,.16f,.77f,.16f); Line(.23f,.16f,.3f,.54f); Line(.3f,.54f,.5f,.66f); Line(.5f,.66f,.7f,.54f); Line(.7f,.54f,.77f,.16f); Line(.5f,.66f,.5f,.85f); Line(.31f,.87f,.69f,.87f); break;
                case UiSymbol.Sword:
                    Line(.5f,.08f,.4f,.6f); Line(.5f,.08f,.6f,.6f); Line(.3f,.64f,.7f,.64f); Line(.5f,.64f,.5f,.91f); break;
                case UiSymbol.Club:
                    Line(.36f,.88f,.6f,.2f); Circle(.6f,.2f,.14f); Line(.44f,.82f,.68f,.2f); break;
                case UiSymbol.Plus: Line(.5f,.15f,.5f,.85f); Line(.15f,.5f,.85f,.5f); break;
                case UiSymbol.Lock: Box(.25f,.42f,.5f,.43f); p.BeginPath(); p.Arc(new Vector2(.5f*s,.4f*s),.18f*s,180,360); p.Stroke(); break;
            }
        }
    }

    public enum BoardKind { Parchisi, Draughts, Chess }

    public sealed class BoardElement : VisualElement
    {
        private readonly BoardKind kind;
        private Vector2Int selected = new Vector2Int(-1, -1);
        public BoardElement(BoardKind kind)
        {
            this.kind = kind;
            name = "game-board";
            AddToClassList("board");
            languageDirection = LanguageDirection.LTR;
            RegisterCallback<GeometryChangedEvent>(evt =>
            {
                if (Mathf.Abs(resolvedStyle.height - contentRect.width) > 1) style.height = contentRect.width;
            });
            RegisterCallback<PointerDownEvent>(evt =>
            {
                int n = kind == BoardKind.Chess ? 8 : kind == BoardKind.Draughts ? 10 : 15;
                float width = contentRect.width;
                if (width <= 0) return;
                selected = new Vector2Int(Mathf.FloorToInt(evt.localPosition.x*n/width), Mathf.FloorToInt(evt.localPosition.y*n/width));
                MarkDirtyRepaint(); // Selection preview only: no legal move or game-state mutation.
            });
            generateVisualContent += Paint;
        }

        private static void Rect(Painter2D p, Rect r, Color fill)
        {
            p.fillColor = fill; p.BeginPath(); p.MoveTo(r.min); p.LineTo(new Vector2(r.xMax,r.yMin)); p.LineTo(r.max); p.LineTo(new Vector2(r.xMin,r.yMax)); p.ClosePath(); p.Fill();
        }

        private static void Disc(Painter2D p, Vector2 center, float radius, Color fill, Color outline)
        {
            p.fillColor=fill; p.strokeColor=outline; p.lineWidth=2;
            p.BeginPath(); p.Arc(center,radius,0,360); p.Fill(); p.Stroke();
        }

        private void Paint(MeshGenerationContext ctx)
        {
            float size = contentRect.width;
            if (size < 1) return;
            var p=ctx.painter2D;
            if (kind==BoardKind.Parchisi) { Parchisi(p,size); return; }
            int n=kind==BoardKind.Chess?8:10; float cell=size/n;
            for(int y=0;y<n;y++) for(int x=0;x<n;x++)
            {
                bool dark=(x+y)%2==1;
                Rect(p,new Rect(x*cell,y*cell,cell+.3f,cell+.3f),dark?new Color32(125,88,130,255):new Color32(241,220,183,255));
                if(kind==BoardKind.Draughts && dark && (y<4 || y>=6))
                    Disc(p,new Vector2((x+.5f)*cell,(y+.5f)*cell),cell*.34f,y<4?new Color32(43,25,54,255):new Color32(255,244,213,255),new Color32(179,145,91,255));
                if(kind==BoardKind.Chess && (y==0||y==1||y==6||y==7))
                {
                    int[] back={3,1,2,4,5,2,1,3};
                    ChessPiece(p,new Rect(x*cell,y*cell,cell,cell),y==1||y==6?0:back[x],y<2);
                }
            }
            if(selected.x>=0 && selected.x<n && selected.y>=0 && selected.y<n)
            {
                Color c=new Color(.3f,.9f,.7f,.4f); Rect(p,new Rect(selected.x*cell,selected.y*cell,cell,cell),c);
            }
        }

        private static void ChessPiece(Painter2D p, Rect box, int type, bool black)
        {
            float s=box.width; Vector2 o=box.position;
            Vector2 V(float x,float y)=>o+new Vector2(x*s,y*s);
            p.fillColor=black?new Color32(41,24,49,255):new Color32(255,248,224,255);
            p.strokeColor=black?new Color32(192,157,202,255):new Color32(76,42,81,255); p.lineWidth=1;
            p.BeginPath();p.MoveTo(V(.21f,.83f));p.LineTo(V(.79f,.83f));p.LineTo(V(.7f,.7f));p.LineTo(V(.59f,.45f));p.LineTo(V(.41f,.45f));p.LineTo(V(.3f,.7f));p.ClosePath();p.Fill();p.Stroke();
            if(type==1)
            {
                p.BeginPath();p.MoveTo(V(.3f,.48f));p.LineTo(V(.29f,.27f));p.LineTo(V(.49f,.13f));p.LineTo(V(.7f,.25f));p.LineTo(V(.58f,.49f));p.ClosePath();p.Fill();p.Stroke();
            }
            else if(type==3)
            {
                Rect(p,new Rect(box.x+s*.27f,box.y+s*.19f,s*.46f,s*.28f),p.fillColor);
                for(int i=0;i<3;i++) Rect(p,new Rect(box.x+s*(.25f+i*.18f),box.y+s*.12f,s*.13f,s*.15f),p.fillColor);
            }
            else
            {
                p.BeginPath();p.Arc(V(.5f,.33f),s*(type==0?.13f:.17f),0,360);p.Fill();p.Stroke();
                if(type==5) { p.BeginPath();p.MoveTo(V(.5f,.05f));p.LineTo(V(.5f,.24f));p.MoveTo(V(.42f,.12f));p.LineTo(V(.58f,.12f));p.Stroke(); }
                if(type==4) for(int i=0;i<3;i++) { p.BeginPath();p.Arc(V(.32f+i*.18f,.15f),s*.045f,0,360);p.Fill(); }
                if(type==2) { p.BeginPath();p.MoveTo(V(.43f,.2f));p.LineTo(V(.56f,.4f));p.Stroke(); }
            }
        }

        // Deliberately schematic; not the authoritative Parchisi path map.
        private void Parchisi(Painter2D p,float size)
        {
            float c=size/15f;
            Color[] colors={new Color32(88,157,207,255),new Color32(237,199,89,255),new Color32(208,100,110,255),new Color32(98,174,137,255)};
            Rect(p,new Rect(0,0,size,size),new Color32(251,238,211,255));
            for(int y=0;y<15;y++) for(int x=0;x<15;x++)
            {
                if((x>=6&&x<=8)||(y>=6&&y<=8))
                {
                    Color tile=new Color32(245,230,202,255);
                    if(x==7&&y<6)tile=colors[1]; if(y==7&&x<6)tile=colors[0];
                    if(y==7&&x>8)tile=colors[3]; if(x==7&&y>8)tile=colors[2];
                    Rect(p,new Rect(x*c+1,y*c+1,c-2,c-2),tile);
                }
            }
            for(int i=0;i<4;i++)
            {
                int ox=i%2==0?0:9,oy=i<2?0:9;
                Rect(p,new Rect(ox*c+2,oy*c+2,6*c-4,6*c-4),colors[i]);
                Rect(p,new Rect((ox+1)*c,(oy+1)*c,4*c,4*c),new Color32(255,245,224,255));
                for(int j=0;j<4;j++) Disc(p,new Vector2((ox+2+j%2*2)*c,(oy+2+j/2*2)*c),c*.55f,colors[i],new Color32(70,43,67,255));
            }
            Vector2 center=new Vector2(size*.5f,size*.5f);
            Vector2[] corners={new Vector2(6*c,6*c),new Vector2(9*c,6*c),new Vector2(9*c,9*c),new Vector2(6*c,9*c)};
            for(int i=0;i<4;i++) {p.fillColor=colors[i];p.BeginPath();p.MoveTo(center);p.LineTo(corners[i]);p.LineTo(corners[(i+1)%4]);p.ClosePath();p.Fill();}
        }
    }
}
