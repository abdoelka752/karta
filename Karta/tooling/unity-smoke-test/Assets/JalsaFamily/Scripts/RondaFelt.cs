using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    // Original scalable table graphic. No screen-sized mockup or baked card/text layer.
    public sealed class RondaFelt : VisualElement
    {
        public RondaFelt()
        {
            name="ronda-felt";pickingMode=PickingMode.Ignore;
            style.position=Position.Absolute;style.left=0;style.right=0;style.top=0;style.bottom=0;
            generateVisualContent+=Draw;
        }
        private void Draw(MeshGenerationContext context)
        {
            float w=contentRect.width,h=contentRect.height;if(w<24||h<24)return;
            var p=context.painter2D;
            void Panel(float inset,float radius,Color color)
            {
                float x=inset,y=inset,r=radius,right=w-inset,bottom=h-inset,k=.552285f;
                p.fillColor=color;p.BeginPath();p.MoveTo(new Vector2(x+r,y));p.LineTo(new Vector2(right-r,y));
                p.BezierCurveTo(new Vector2(right-r+k*r,y),new Vector2(right,y+r-k*r),new Vector2(right,y+r));
                p.LineTo(new Vector2(right,bottom-r));p.BezierCurveTo(new Vector2(right,bottom-r+k*r),new Vector2(right-r+k*r,bottom),new Vector2(right-r,bottom));
                p.LineTo(new Vector2(x+r,bottom));p.BezierCurveTo(new Vector2(x+r-k*r,bottom),new Vector2(x,bottom-r+k*r),new Vector2(x,bottom-r));
                p.LineTo(new Vector2(x,y+r));p.BezierCurveTo(new Vector2(x,y+r-k*r),new Vector2(x+r-k*r,y),new Vector2(x+r,y));p.ClosePath();p.Fill();
            }
            Panel(0,40,new Color32(38,33,57,255));
            Panel(2,38,new Color32(178,135,75,255));
            Panel(4,36,new Color32(55,50,65,255));
            Panel(7,33,new Color32(16,65,64,255));
            Panel(11,29,new Color32(26,91,84,255));
            // Quiet felt weave and inset stitching, kept behind the live card layout.
            p.strokeColor=new Color(0.63f,0.86f,0.71f,.075f);p.lineWidth=.6f;
            for(float y=22;y<h-20;y+=11)for(float x=22;x<w-20;x+=12)
            {p.BeginPath();p.MoveTo(new Vector2(x,y));p.LineTo(new Vector2(x+2,y+1));p.Stroke();}
            p.strokeColor=new Color32(133,168,128,110);p.lineWidth=.8f;
            for(float x=27;x<w-27;x+=9){p.BeginPath();p.MoveTo(new Vector2(x,16));p.LineTo(new Vector2(x+4,16));p.Stroke();}
        }
    }
}
