using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class UiReviewCapture
    {
#if UNITY_EDITOR
        private IEnumerator FullProfileReview(JalsaApp app,PanelSettings panel,Report report,string output)
        {
            report.scope="Full Profile native UI integration; local fixtures only, not Android/backend validation";
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})
            foreach(var size in new[]{new Vector2Int(360,740),new Vector2Int(360,800),new Vector2Int(390,844),new Vector2Int(430,932)})
            foreach(var state in new[]{"self","friend","nonfriend","blocked","honor","missing"})
            {
                app.ResetSocialPreview();app.Show(UiRoute.Home);app.SetLanguage(lang);
                if(state=="self") {app.Show(UiRoute.Profile);app.OpenFullProfile("P1");}
                else {app.Show(UiRoute.Friends);app.OpenFullProfile(state=="nonfriend"?"P3":state=="missing"?"unknown":"P2");}
                if(state=="blocked"){app.Preview.People["P2"].Blocked=true;app.Show(UiRoute.PersonProfile);}
                if(state=="honor")yield return Submit(app,"fp-tab-honor");
                yield return ProfileFrame(app,panel,report,output,lang,size.x,size.y,state);
            }
            foreach(int level in new[]{3,6,10,15})
            {
                app.ResetSocialPreview();app.Show(UiRoute.Home);app.Preview.SelfProfile.Level=level;
                app.Preview.SelfProfile.PreviewAvatarAsset="demo-avatar-"+(level==3?1:level==6?2:level==10?3:4);
                app.OpenFullProfile("P1");
                yield return ProfileFrame(app,panel,report,output,app.Language,390,844,"tier-"+level);
            }
            app.ResetSocialPreview();app.Show(UiRoute.Profile);yield return Submit(app,"profile-edit");
            Check(report,app.CurrentRoute==UiRoute.FullProfile&&app.View.Q("fp-edit")!=null,"Account identity opens full self profile");
            yield return Submit(app,"fp-edit");
            app.View.Q<TextField>("fp-edit-name").value="Local profile test";app.View.Q<TextField>("fp-edit-bio").value="Local bio";
            yield return Submit(app,"fp-edit-save");
            Check(report,app.Preview.SelfProfile.DisplayName=="Local profile test"&&app.View.Q<Label>(className:"fp-name").text=="Local profile test","local edit saves in fixture and redraws");
            yield return Submit(app,"fp-back");yield return Submit(app,"profile-level");
            Check(report,app.CurrentRoute==UiRoute.Profile&&app.View.Q("full-person-profile")==null,"account level tool remains separate");
            app.Show(UiRoute.Friends);app.OpenFullProfile("P3");yield return Submit(app,"fp-message");
            Check(report,app.CurrentRoute==UiRoute.Conversation&&app.View.Q("dm-locked")!=null&&app.View.Q("dm-send")==null,"nonfriend message uses existing locked explanation");
            yield return Submit(app,"conversation-back");yield return Submit(app,"fp-follow");
            Check(report,app.Preview.People["P3"].Following,"follow updates original relationship fixture");
            app.Preview.People["P3"].Blocked=true;yield return Submit(app,"fp-follow");
            Check(report,app.Preview.People["P3"].Following,"stale follow callback rechecks block");
            app.Show(UiRoute.PersonProfile);
            Check(report,app.View.Q("fp-gallery")==null&&app.View.Q("fp-message")==null,"blocked view hides gallery and contact actions");
            yield return Submit(app,"fp-more");yield return Submit(app,"fp-block");
            Check(report,!app.Preview.People["P3"].Blocked&&app.View.Q("fp-gallery")!=null,"more action can unblock and restore presentation");
            yield return Submit(app,"fp-back");Check(report,app.CurrentRoute==UiRoute.Friends,"profile Back returns to original caller after locked conversation");
            app.Show(UiRoute.Friends);app.OpenFullProfile("P2");yield return Submit(app,"fp-tab-honor");
            yield return null;yield return null;
            var scroll=app.View.Q<ScrollView>("fp-scroll");scroll.scrollOffset=new Vector2(0,450);yield return null;yield return null;
            yield return new WaitForSecondsRealtime(.12f);
            float offset=scroll.scrollOffset.y;
            yield return Submit(app,"fp-message");Check(report,app.View.Q("dm-send")!=null,"mutual contact has original local composer");
            yield return Submit(app,"conversation-back");yield return new WaitForSecondsRealtime(.18f);yield return null;
            Check(report,app.View.Q<Button>("fp-tab-honor").ClassListContains("fp-active")&&Mathf.Abs(app.View.Q<ScrollView>("fp-scroll").scrollOffset.y-offset)<3,"tab and scroll survive conversation round trip (before="+offset+", after="+app.View.Q<ScrollView>("fp-scroll").scrollOffset.y+")");
            yield return ProfileFrame(app,panel,report,output,app.Language,390,844,"compact-honor");
            yield return Submit(app,"fp-pinned-relationships");
            yield return ProfileFrame(app,panel,report,output,app.Language,390,844,"relationships");
            app.Preview.People["P2"].Following=false;yield return Submit(app,"fp-invite");
            Check(report,app.View.Q("confirm-game-invite")==null,"stale invite cannot bypass lost mutual follow");
            app.Show(UiRoute.LiveRoom);app.OpenFullProfile("P1");yield return Submit(app,"fp-back");
            Check(report,app.CurrentRoute==UiRoute.LiveRoom,"self profile Back restores room route");
            app.Show(UiRoute.Friends);app.OpenFullProfile("unknown");yield return Submit(app,"fp-back");
            Check(report,app.CurrentRoute==UiRoute.Friends,"unknown profile resolves unavailable and returns safely");
            foreach(var key in new[]{"honor-shelf-gold","honor-shelf-lilac","honor-plaque-gold","honor-plaque-lilac","honor-slot"})
                Check(report,UiArtwork.Load<VectorImage>("JalsaProfileArt/"+key)!=null,"SVG imported: "+key);
        }
        private IEnumerator ProfileFrame(JalsaApp app,PanelSettings panel,Report report,string output,UiLanguage lang,int width,int height,string state)
        {
            panel.scaleMode=PanelScaleMode.ConstantPixelSize;panel.scale=2;
            var rt=new RenderTexture(width*2,height*2,0,RenderTextureFormat.ARGB32);rt.Create();panel.targetTexture=rt;
            yield return null;yield return null;yield return new WaitForSecondsRealtime(.1f);yield return new WaitForEndOfFrame();
            string file="Profile-"+lang+"-"+width+"x"+height+"-"+state+".png";
            var old=RenderTexture.active;RenderTexture.active=rt;
            var pixels=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);pixels.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);pixels.Apply();
            if(state.StartsWith("tier-"))
            {
                var portrait=app.View.Q(className:"fp-identity-line").Q(className:"fp-portrait");
                var point=portrait.worldBound.center-app.View.worldBound.position;
                var color=pixels.GetPixel(Mathf.Clamp((int)(point.x*2),0,pixels.width-1),Mathf.Clamp(pixels.height-1-(int)(point.y*2),0,pixels.height-1));
                Check(report,color.r<.94f||color.g<.94f||color.b<.94f,"portrait aperture is rendered, not blank white: "+state);
            }
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(output,file),pixels.EncodeToPNG());
            RenderTexture.active=old;Destroy(pixels);
            var root=app.View;var full=root.Q("full-person-profile");var footer=root.Q(className:"fp-footer");
            bool bounded=full==null||Mathf.Abs(full.worldBound.width-width)<3&&full.worldBound.height>100;
            bool contained=footer==null||footer.worldBound.yMax<=root.worldBound.yMax+1;
            Check(report,bounded&&contained,"profile bounds/footer "+file);
            if(state!="missing"&&state!="blocked")Check(report,full.Query(className:"fp-chip").ToList().Count==5,"five metrics "+file);
            report.frames.Add(new FrameEvidence{route=app.CurrentRoute.ToString(),language=lang.ToString(),file=file,variant=state,width=width,height=height,contentWidth=full?.worldBound.width??0,contentHeight=full?.worldBound.height??0,footerVisible=contained});
            System.IO.File.WriteAllText(System.IO.Path.Combine(output,"unity-ui-review.json"),JsonUtility.ToJson(report,true));
            panel.targetTexture=null;rt.Release();Destroy(rt);
        }
#endif
    }
}
