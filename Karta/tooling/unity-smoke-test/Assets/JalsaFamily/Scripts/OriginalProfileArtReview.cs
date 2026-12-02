using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
namespace Jalsa.Family.UI
{
    public sealed partial class UiReviewCapture
    {
#if UNITY_EDITOR
        private static readonly string[] OriginalArtKeys={"portrait-tier1","portrait-tier2","portrait-tier3","portrait-tier4","identity-backplate","metric-relationships","metric-gifts","metric-achievements","metric-level","metric-vip","honor-surround-warm","honor-surround-lilac","title-plaque","pedestal","room-entry"};
        private IEnumerator OriginalProfileArtReview(JalsaApp app,PanelSettings panel,Report report,string output)
        {
            report.scope="Original Full Profile artwork import and alpha preview only; not product layout approval";
            foreach(string key in OriginalArtKeys)
            {
                string resource="JalsaFullProfileArtV1/"+key;
                var tex=UiArtwork.Load<Texture2D>(resource);
                Check(report,tex!=null,"new original texture resolves: "+key);
                Check(report,UiArtwork.Catalog.Entries.Exists(e=>e.Key==resource&&!e.IsVector),"new key registered in shared editor catalog: "+key);
                var importer=UnityEditor.AssetImporter.GetAtPath("Assets/JalsaFamily/Resources/"+resource+".png") as UnityEditor.TextureImporter;
                int max=key.StartsWith("metric-")||key=="title-plaque"||key=="pedestal"?512:1024;
                Check(report,importer!=null&&importer.textureShape==UnityEditor.TextureImporterShape.Texture2D&&importer.alphaIsTransparency&&!importer.isReadable&&!importer.mipmapEnabled&&importer.npotScale==UnityEditor.TextureImporterNPOTScale.None&&importer.maxTextureSize==max&&importer.textureCompression==UnityEditor.TextureImporterCompression.Uncompressed,"mobile alpha import policy: "+key);
            }
            var root=app.View;root.Clear();root.style.backgroundImage=StyleKeyword.None;
            var board=new VisualElement();board.style.position=Position.Absolute;board.style.left=0;board.style.top=0;board.style.width=720;board.style.height=1040;board.style.backgroundColor=Color.white;root.Add(board);
            var probes=new List<Vector2>();
            board.Add(ArtLabel("ORIGINAL PROFILE FRAMES / light and dark",12,6,Color.black));
            for(int i=0;i<4;i++)for(int tone=0;tone<2;tone++)
            {
                float left=tone*360,top=40+i*245;
                var cell=new VisualElement();cell.style.position=Position.Absolute;cell.style.left=left;cell.style.top=top;cell.style.width=360;cell.style.height=245;cell.style.backgroundColor=(Color)(tone==0?new Color32(250,248,253,255):new Color32(34,27,47,255));board.Add(cell);
                cell.Add(ArtLabel("Tier "+(i+1),8,4,tone==0?Color.black:Color.white));
                var aperture=new VisualElement();aperture.style.position=Position.Absolute;aperture.style.left=132;aperture.style.top=88;aperture.style.width=96;aperture.style.height=96;aperture.style.backgroundColor=(Color)new Color32(40,185,90,255);aperture.style.borderTopLeftRadius=48;aperture.style.borderTopRightRadius=48;aperture.style.borderBottomLeftRadius=48;aperture.style.borderBottomRightRadius=48;cell.Add(aperture);
                cell.Add(ArtImage("portrait-tier"+(i+1),70,26,220,220));probes.Add(new Vector2(left+180,top+136));
            }
            yield return ArtBoardFrame(app,panel,report,output,"original-frames-light-dark.png",720,1040,probes);
            board.Clear();board.style.height=1320;board.Add(ArtLabel("ORIGINAL MODULAR MATERIALS / no baked labels",12,6,Color.black));
            var materials=new[]{"identity-backplate","honor-surround-warm","honor-surround-lilac","title-plaque","pedestal","room-entry"};
            for(int i=0;i<materials.Length;i++){board.Add(ArtLabel(materials[i],12,40+i*210,Color.black));board.Add(ArtImage(materials[i],30,66+i*210,660,174));}
            yield return ArtBoardFrame(app,panel,report,output,"original-modular-materials.png",720,1320,null);
            board.Clear();board.style.width=430;board.style.height=932;board.Add(ArtLabel("METRIC MATERIALS / large + mobile size",10,6,Color.black));
            var metrics=new[]{"relationships","gifts","achievements","level","vip"};
            for(int i=0;i<metrics.Length;i++)
            {
                board.Add(ArtLabel(metrics[i],12,45+i*170,Color.black));board.Add(ArtImage("metric-"+metrics[i],20,72+i*170,270,90));board.Add(ArtImage("metric-"+metrics[i],320,105+i*170,72,24));
                Color ink=i==2||i==4?(Color)new Color32(56,30,77,255):Color.white;
                board.Add(ArtLabel("12",128,94+i*170,ink));var smallLabel=ArtLabel("12",320,105+i*170,ink);smallLabel.style.width=72;smallLabel.style.height=24;smallLabel.style.fontSize=10;smallLabel.style.paddingTop=0;smallLabel.style.paddingBottom=0;smallLabel.style.paddingLeft=0;smallLabel.style.paddingRight=0;smallLabel.style.unityTextAlign=TextAnchor.MiddleCenter;board.Add(smallLabel);
            }
            yield return ArtBoardFrame(app,panel,report,output,"original-metrics-mobile.png",430,932,null);
        }
        private static Label ArtLabel(string text,float x,float y,Color ink)
        {
            var label=new Label(text);label.style.position=Position.Absolute;label.style.left=x;label.style.top=y;label.style.color=ink;label.style.fontSize=15;label.style.height=26;label.style.backgroundImage=StyleKeyword.None;return label;
        }
        private static Image ArtImage(string key,float x,float y,float w,float h)
        {
            var image=new Image{image=UiArtwork.Load<Texture2D>("JalsaFullProfileArtV1/"+key),scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};
            image.style.position=Position.Absolute;image.style.left=x;image.style.top=y;image.style.width=w;image.style.height=h;image.style.backgroundImage=StyleKeyword.None;return image;
        }
        private IEnumerator ArtBoardFrame(JalsaApp app,PanelSettings panel,Report report,string output,string name,int width,int height,List<Vector2> probes)
        {
            panel.scaleMode=PanelScaleMode.ConstantPixelSize;panel.scale=2;
            var target=new RenderTexture(width*2,height*2,0,RenderTextureFormat.ARGB32);target.Create();panel.targetTexture=target;
            yield return null;yield return null;yield return new WaitForSecondsRealtime(.15f);yield return new WaitForEndOfFrame();
            var previous=RenderTexture.active;RenderTexture.active=target;var image=new Texture2D(target.width,target.height,TextureFormat.RGBA32,false);image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply();
            if(probes!=null)foreach(var point in probes){var c=image.GetPixel((int)(point.x*2),image.height-1-(int)(point.y*2));Check(report,c.g>.45f&&c.r<.4f&&c.b<.5f,"native transparent aperture shows underlying portrait color at "+point);}
            int goldPixels=0;foreach(var pixel in image.GetPixels32())if(pixel.r>150&&pixel.g>80&&pixel.g<pixel.r*.95f&&pixel.b<pixel.g*.85f)goldPixels++;
            Check(report,goldPixels>200,"native board contains visible gold artwork: "+name);
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(output,name),image.EncodeToPNG());RenderTexture.active=previous;Destroy(image);panel.targetTexture=null;target.Release();Destroy(target);
            report.frames.Add(new FrameEvidence{route="ArtworkReview",language="English",file=name,variant="original-generated-assets",width=width,height=height});
        }
#endif
    }
}
