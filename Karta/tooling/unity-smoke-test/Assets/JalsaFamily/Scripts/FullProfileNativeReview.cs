using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class UiReviewCapture
    {
#if UNITY_EDITOR
        private IEnumerator FullProfilePerformanceReview(JalsaApp app,PanelSettings panel,Report report,string output)
        {
            report.scope="Full Profile tab reuse and synchronous dispatch microbenchmark only; no device FPS or other screen suite";
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})
            foreach(var size in new[]{new Vector2Int(360,740),new Vector2Int(360,800),new Vector2Int(390,844),new Vector2Int(430,932)})
            {
                app.ResetSocialPreview();app.SetLanguage(lang);app.OpenFullProfile("P1");
                yield return Submit(app,"fp-tab-honor");var honor=app.View.Q(className:"fp-honor-grid");
                yield return Submit(app,"fp-tab-relationships");var relations=app.View.Q(className:"fp-relation-panel");
                yield return Submit(app,"fp-tab-profile");var about=app.View.Q(className:"fp-paper");
                var buttons=new[]{app.View.Q<Button>("fp-tab-honor"),app.View.Q<Button>("fp-tab-relationships"),app.View.Q<Button>("fp-tab-profile")};
                // Warm event dispatch; timings exclude capture, waits, layout and rendering.
                foreach(var b in buttons)using(var e=NavigationSubmitEvent.GetPooled()){e.target=b;b.SendEvent(e);}
                var clock=new System.Diagnostics.Stopwatch();long allocated=System.GC.GetAllocatedBytesForCurrentThread();clock.Start();
                for(int cycle=0;cycle<30;cycle++)foreach(var b in buttons)using(var e=NavigationSubmitEvent.GetPooled()){e.target=b;b.SendEvent(e);}
                clock.Stop();allocated=System.GC.GetAllocatedBytesForCurrentThread()-allocated;
                System.IO.File.AppendAllText(System.IO.Path.Combine(output,"profile-tab-cost.csv"),lang+","+size.x+"x"+size.y+",90,"+clock.Elapsed.TotalMilliseconds.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)+","+allocated+System.Environment.NewLine);
                Check(report,object.ReferenceEquals(about,app.View.Q(className:"fp-paper")),"Profile section reuses its mounted snapshot "+lang+size);
                yield return Submit(app,"fp-tab-honor");
                Check(report,object.ReferenceEquals(honor,app.View.Q(className:"fp-honor-grid")),"Honor section reuses its mounted snapshot "+lang+size);
                yield return ProfileFrame(app,panel,report,output,lang,size.x,size.y,"honor-reused");
                var current=app.View.Q(className:"fp-honor-grid");yield return Submit(app,"fp-tab-honor");
                Check(report,object.ReferenceEquals(current,app.View.Q(className:"fp-honor-grid")),"selected tab is a no-op "+lang+size);
                var scroll=app.View.Q<ScrollView>("fp-scroll");scroll.scrollOffset=new Vector2(0,Mathf.Min(app.View.Q("fp-tabs-inline").layout.y+20,scroll.verticalScroller.highValue));
                yield return new WaitForSecondsRealtime(.15f);float offset=scroll.scrollOffset.y;
                yield return Submit(app,"fp-tab-profile");yield return new WaitForSecondsRealtime(.15f);yield return Submit(app,"fp-tab-honor");yield return new WaitForSecondsRealtime(.2f);
                Check(report,offset>0&&Mathf.Abs(scroll.scrollOffset.y-offset)<3,"Honor scroll restores after cached tab return "+lang+size);
                yield return Submit(app,"fp-tab-relationships");
                Check(report,object.ReferenceEquals(relations,app.View.Q(className:"fp-relation-panel")),"Relations section reuses its mounted snapshot "+lang+size);
                yield return Submit(app,"fp-tab-profile");yield return ProfileFrame(app,panel,report,output,lang,size.x,size.y,"profile-reused");
                var old=app.View.Q(className:"fp-paper");yield return Submit(app,"fp-edit");
                app.View.Q<TextField>("fp-edit-name").value="Local profile";app.View.Q<TextField>("fp-edit-bio").value="Fresh local bio";yield return Submit(app,"fp-edit-save");
                Check(report,!object.ReferenceEquals(old,app.View.Q(className:"fp-paper"))&&app.View.Query<Label>().ToList().Any(x=>x.text=="Fresh local bio"),"save rebuilds fresh snapshot instead of stale cached content "+lang+size);
            }
        }
        private IEnumerator FullProfileEditFeedbackReview(JalsaApp app,PanelSettings panel,Report report,string output)
        {
            report.scope="Full Profile edit feedback only; local fixtures, no Android or other screen suites";
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})
            foreach(var size in new[]{new Vector2Int(360,740),new Vector2Int(360,800),new Vector2Int(390,844),new Vector2Int(430,932)})
            foreach(var state in new[]{"edit-empty","edit-limits","edit-valid"})
            {
                app.ResetSocialPreview();app.SetLanguage(lang);app.OpenFullProfile("P1");yield return Submit(app,"fp-edit");
                string before=app.Preview.SelfProfile.DisplayName;
                var name=app.View.Q<TextField>("fp-edit-name");var bio=app.View.Q<TextField>("fp-edit-bio");
                name.value=state=="edit-empty"?"   ":state=="edit-limits"?new string('N',40):"  Local \u0627\u0633\u0645 123  ";
                bio.value=state=="edit-limits"?new string('b',300):"  Local bio 456  ";
                yield return ProfileFrame(app,panel,report,output,lang,size.x,size.y,state);
                var save=app.View.Q<Button>("fp-edit-save");var hint=app.View.Q<Label>("fp-edit-name-hint");var bioHint=app.View.Q<Label>("fp-edit-bio-hint");
                Check(report,save.enabledSelf==(state!="edit-empty"),"blank name disables Save; valid input enables it "+lang+size+state);
                Check(report,hint.ClassListContains("fp-edit-invalid")== (state=="edit-empty")&&!hint.isElided&&!bioHint.isElided,"edit feedback is visible and matches validity "+lang+size+state);
                foreach(var element in new VisualElement[]{hint,bioHint,save})Check(report,element.worldBound.yMax<=app.View.worldBound.yMax&&element.worldBound.xMin>=0&&element.worldBound.xMax<=app.View.worldBound.xMax,"edit feedback/action within viewport "+lang+size+state);
                if(state=="edit-empty")
                {
                    yield return Submit(app,"fp-edit-save");
                    Check(report,app.View.Q("active-sheet")!=null&&app.Preview.SelfProfile.DisplayName==before,"disabled Save preserves local identity "+lang+size);
                    name.value="Recovered";Check(report,save.enabledSelf&&!hint.ClassListContains("fp-edit-invalid"),"editing recovers valid Save state "+lang+size);
                }
                if(state=="edit-valid")
                {
                    yield return Submit(app,"fp-edit-save");
                    Check(report,app.View.Q("active-sheet")==null&&app.Preview.SelfProfile.DisplayName=="Local \u0627\u0633\u0645 123"&&app.Preview.SelfProfile.Bio=="Local bio 456","save trims and renders local profile "+lang+size);
                }
                else
                {
                    if(state=="edit-limits")Check(report,hint.text=="40 / 40"&&bioHint.text=="300 / 300","exact field limits shown "+lang+size);
                    yield return Submit(app,"sheet-close");double deadline=Time.realtimeSinceStartupAsDouble+1;
                    while(app.View.Q("active-sheet")!=null&&Time.realtimeSinceStartupAsDouble<deadline)yield return null;
                    Check(report,app.View.Q("active-sheet")==null&&app.Preview.SelfProfile.DisplayName==before,"cancel discards draft "+lang+size+state);
                }
            }
        }
        private IEnumerator FullProfileMoreReview(JalsaApp app,PanelSettings panel,Report report,string output)
        {
            report.scope="Full Profile More drawer only; local fixtures, no Android or other screen suites";
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})
            foreach(var size in new[]{new Vector2Int(360,740),new Vector2Int(360,800),new Vector2Int(390,844),new Vector2Int(430,932)})
            foreach(var state in new[]{"friend-more","blocked-more","long-name-more"})
            {
                app.ResetSocialPreview();app.SetLanguage(lang);
                var person=app.Preview.People["P2"];person.Blocked=state=="blocked-more";
                if(state=="long-name-more")person.Profile.DisplayName="Long profile name / \u0627\u0633\u0645 \u0637\u0648\u064a\u0644 1234567890";
                app.OpenFullProfile("P2");yield return Submit(app,"fp-more");
                yield return ProfileFrame(app,panel,report,output,lang,size.x,size.y,state);
                var sheet=app.View.Q("active-sheet");var name=app.View.Q<Label>("fp-more-name");
                Check(report,sheet!=null&&sheet.ClassListContains("fp-profile-sheet"),"More uses original profile presentation "+lang+size+state);
                Check(report,person.Blocked?name==null:name!=null&&name.text==(string.IsNullOrWhiteSpace(person.Profile.DisplayName)?"P2":person.Profile.DisplayName),"More shows correct unblocked identity only "+lang+size+state);
                if(name!=null)Check(report,!name.isElided&&name.worldBound.xMin>=sheet.worldBound.xMin&&name.worldBound.xMax<=sheet.worldBound.xMax,"full More name is readable without tooltip "+lang+size+state);
                var close=app.View.Q<Button>("sheet-close");var action=app.View.Q<Button>("fp-block");
                foreach(var control in new[]{close,action})Check(report,control!=null&&control.worldBound.width>=43&&control.worldBound.height>=43&&control.worldBound.xMin>=sheet.worldBound.xMin&&control.worldBound.xMax<=sheet.worldBound.xMax,"More controls have contained44unit targets "+lang+size+state);
                Check(report,sheet.worldBound.yMin>=app.View.worldBound.yMin-1&&sheet.worldBound.yMax<=app.View.worldBound.yMax+1,"More sheet in viewport "+lang+size+state);
                bool wasBlocked=person.Blocked;
                yield return Submit(app,"sheet-close");
                // Wait for the scheduled dismissal to finish, bounded for editor frame delays.
                double closeDeadline=Time.realtimeSinceStartupAsDouble+1;
                while(app.View.Q("active-sheet")!=null&&Time.realtimeSinceStartupAsDouble<closeDeadline)yield return null;
                Check(report,app.CurrentRoute==UiRoute.PersonProfile&&app.View.Q("active-sheet")==null&&person.Blocked==wasBlocked,"More cancel leaves profile unchanged "+lang+size+state);
                yield return Submit(app,"fp-more");yield return Submit(app,"fp-block");
                Check(report,person.Blocked!=wasBlocked&&(app.View.Q("fp-gallery")!=null)==wasBlocked,"local block/unblock refreshes correct profile state "+lang+size+state);
                if(size.x==360&&size.y==740&&state!="long-name-more")yield return ProfileFrame(app,panel,report,output,lang,size.x,size.y,person.Blocked?"blocked-after-action":"friend-after-action");
            }
            app.ResetSocialPreview();app.OpenFullProfile("P2");yield return Submit(app,"fp-more");
            app.Preview.Person="P3";yield return Submit(app,"fp-block");
            Check(report,!app.Preview.People["P2"].Blocked&&!app.Preview.People["P3"].Blocked,"stale More action cannot modify previous or new target");
        }
        private IEnumerator FullProfileReview(JalsaApp app,PanelSettings panel,Report report,string output,bool edgesOnly=false)
        {
            report.scope="Full Profile native UI integration; local fixtures only, not Android/backend validation";
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})
            foreach(var size in new[]{new Vector2Int(360,740),new Vector2Int(360,800),new Vector2Int(390,844),new Vector2Int(430,932)})
            foreach(int level in edgesOnly?new int[0]:new[]{3,6,10,15})
            foreach(var state in new[]{"self","friend","nonfriend","blocked","honor","missing"})
            {
                app.ResetSocialPreview();app.Show(UiRoute.Home);app.SetLanguage(lang);
                app.Preview.SelfProfile.Level=level;app.Preview.SelfProfile.PreviewAvatarAsset="demo-avatar-"+(level==3?1:level==6?2:level==10?3:4);
                foreach(var person in app.Preview.People.Values){person.Profile.Level=level;person.Profile.PreviewAvatarAsset=app.Preview.SelfProfile.PreviewAvatarAsset;}
                if(state=="self") {app.Show(UiRoute.Profile);app.OpenFullProfile("P1");}
                else {app.Show(UiRoute.Friends);app.OpenFullProfile(state=="nonfriend"?"P3":state=="missing"?"unknown":"P2");}
                if(state=="blocked"){app.Preview.People["P2"].Blocked=true;app.Show(UiRoute.PersonProfile);}
                if(state=="honor")yield return Submit(app,"fp-tab-honor");
                yield return ProfileFrame(app,panel,report,output,lang,size.x,size.y,state+"-tier-"+level);
            }
            foreach(var lang in new[]{UiLanguage.Darija,UiLanguage.French,UiLanguage.English})
            foreach(var size in new[]{new Vector2Int(360,740),new Vector2Int(360,800),new Vector2Int(390,844),new Vector2Int(430,932)})
            foreach(var state in new[]{"edit","relationships","long-copy","long-id","metric-details","metric-unknown","honor-long","honor-zero"})
            {
                app.ResetSocialPreview();app.Show(UiRoute.Home);app.SetLanguage(lang);
                if(state=="long-copy"||state=="metric-details"||state=="honor-long")
                {
                    app.Preview.SelfProfile.DisplayName="Long profile name / \u0627\u0633\u0645 \u0637\u0648\u064a\u0644 \u0644\u0644\u0627\u062e\u062a\u0628\u0627\u0631 1234567890";
                    app.Preview.SelfProfile.Bio="Mixed Arabic \u0627\u0644\u0639\u0631\u0628\u064a\u0629 / Fran\u00e7ais / English 1234567890. "+new string('x',220);
                    app.Preview.SelfProfile.RelationshipCount=int.MaxValue;
                    app.Preview.SelfProfile.GiftCount=int.MaxValue;
                    app.Preview.SelfProfile.AchievementCount=int.MaxValue;
                }
                if(state=="honor-zero"){app.Preview.SelfProfile.AchievementCount=0;app.Preview.SelfProfile.GiftCount=0;}
                app.Show(UiRoute.Profile);app.OpenFullProfile("P1");
                yield return Submit(app,"fp-tab-profile");
                if(state.StartsWith("honor-"))yield return Submit(app,"fp-tab-honor");
                if(state=="long-id")
                {
                    var old=app.View.Q("full-person-profile");var parent=old.parent;old.RemoveFromHierarchy();
                    parent.Add(app.BuildFullPersonProfileFrontend("231550358123456789012345678901234567890",app.Preview.SelfProfile,new FullProfileFrontendActions{IsSelf=true},new FullProfileViewState()));
                }
                if(state=="edit")
                {
                    yield return Submit(app,"fp-edit");
                    app.View.Q<TextField>("fp-edit-name").value=lang==UiLanguage.Darija?"\u0627\u0633\u0645 \u0645\u062d\u0644\u064a 123":lang==UiLanguage.French?"Nom local 123":"Local name 123";
                    app.View.Q<TextField>("fp-edit-bio").value=lang==UiLanguage.Darija?"\u0646\u0628\u0630\u0629 \u0645\u062d\u0644\u064a\u0629 456":"Local bio 456";
                    Check(report,app.View.Q<Button>("fp-edit-save").text!="save","edit Save is localized "+lang);
                }
                if(state=="relationships")yield return Submit(app,"fp-tab-relationships");
                if(state=="metric-details")yield return Submit(app,"fp-metric-relationships");
                if(state=="metric-unknown")
                {
                    app.Preview.SelfProfile.GiftCount=null;app.Show(UiRoute.FullProfile);
                    yield return Submit(app,"fp-metric-gifts");
                }
                yield return ProfileFrame(app,panel,report,output,lang,size.x,size.y,state);
                if(state.StartsWith("metric-"))
                {
                    var exact=app.View.Q<Label>("fp-metric-exact");
                    Check(report,exact!=null&&exact.text==(state=="metric-details"?"2147483647":"—"),"metric details retain exact or unknown value "+lang+"/"+size);
                    Check(report,(app.View.Q(className:"fp-metric-unavailable")!=null)==(state=="metric-unknown"),"unknown metric has explicit localized unavailable state "+lang+"/"+size);
                    yield return Submit(app,"sheet-close");
                    Check(report,app.CurrentRoute==UiRoute.FullProfile&&app.View.Q("active-sheet")==null,"metric close preserves profile route "+lang+"/"+size);
                }
                if(state=="edit")
                {
                    Check(report,app.View.Q<TextField>("fp-edit-name")!=null&&app.View.Q<TextField>("fp-edit-bio")!=null,"localized local edit fields present "+lang+"/"+size);
                    app.Show(UiRoute.Home);
                }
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
            var scroll=app.View.Q<ScrollView>("fp-scroll");float pinThreshold=app.View.Q("fp-tabs-inline").layout.y;
            scroll.scrollOffset=new Vector2(0,pinThreshold+24);yield return null;yield return null;
            yield return new WaitForSecondsRealtime(.12f);
            float offset=scroll.scrollOffset.y;
            Check(report,pinThreshold>0&&offset>=pinThreshold&&app.View.Q("fp-tabs-sticky").resolvedStyle.display==DisplayStyle.Flex,"sticky tabs are actually reachable/visible before round trip (threshold="+pinThreshold+", offset="+offset+")");
            yield return Submit(app,"fp-message");Check(report,app.View.Q("dm-send")!=null,"mutual contact has original local composer");
            yield return Submit(app,"conversation-back");yield return new WaitForSecondsRealtime(.18f);yield return null;
            Check(report,app.View.Q<Button>("fp-tab-honor").ClassListContains("fp-active")&&Mathf.Abs(app.View.Q<ScrollView>("fp-scroll").scrollOffset.y-offset)<3,"tab and scroll survive conversation round trip (before="+offset+", after="+app.View.Q<ScrollView>("fp-scroll").scrollOffset.y+")");
            yield return ProfileFrame(app,panel,report,output,app.Language,390,844,"compact-honor");
            Check(report,app.View.Q("fp-tabs-sticky").resolvedStyle.display==DisplayStyle.Flex,"pinned Relations is visible before submission");
            yield return Submit(app,"fp-pinned-relationships");
            yield return ProfileFrame(app,panel,report,output,app.Language,390,844,"pinned-relationships");
            app.Preview.People["P2"].Following=false;yield return Submit(app,"fp-invite");
            Check(report,app.View.Q("confirm-game-invite")==null,"stale invite cannot bypass lost mutual follow");
            app.Show(UiRoute.LiveRoom);app.OpenFullProfile("P1");yield return Submit(app,"fp-back");
            Check(report,app.CurrentRoute==UiRoute.LiveRoom,"self profile Back restores room route");
            app.Show(UiRoute.Friends);app.OpenFullProfile("P2");
            app.Preview.People["P2"].Blocked=true;yield return Submit(app,"fp-metric-gifts");
            Check(report,app.View.Q("fp-metric-exact")==null,"stale metric callback rechecks blocked target");
            app.Preview.People["P2"].Blocked=false;app.Preview.People["P2"].Profile.Level=9;app.Show(UiRoute.PersonProfile);
            yield return Submit(app,"fp-metric-level");
            Check(report,app.View.Q<Label>("fp-metric-exact")?.text==app.Preview.People["P2"].Profile.Level.ToString(),"other profile metric uses its own identity");
            yield return Submit(app,"sheet-close");
            app.Show(UiRoute.Friends);app.OpenFullProfile("unknown");yield return Submit(app,"fp-back");
            Check(report,app.CurrentRoute==UiRoute.Friends,"unknown profile resolves unavailable and returns safely");
            foreach(var key in new[]{"portrait-tier1","portrait-tier2","portrait-tier3","portrait-tier4","identity-backplate","metric-relationships","metric-gifts","metric-achievements","metric-level","metric-vip","honor-surround-warm","honor-surround-lilac","title-plaque","pedestal","room-entry"})
                Check(report,UiArtwork.Load<Texture2D>("JalsaFullProfileArtV1/"+key)!=null,"original profile texture imported: "+key);
        }
        private IEnumerator ProfileFrame(JalsaApp app,PanelSettings panel,Report report,string output,UiLanguage lang,int width,int height,string state)
        {
            panel.scaleMode=PanelScaleMode.ConstantPixelSize;panel.scale=2;
            var rt=new RenderTexture(width*2,height*2,0,RenderTextureFormat.ARGB32);rt.Create();panel.targetTexture=rt;
            yield return null;yield return null;yield return new WaitForSecondsRealtime(.1f);yield return new WaitForEndOfFrame();
            string file="Profile-"+lang+"-"+width+"x"+height+"-"+state+".png";
            var old=RenderTexture.active;RenderTexture.active=rt;
            var pixels=new Texture2D(rt.width,rt.height,TextureFormat.RGBA32,false);pixels.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);pixels.Apply();
            if(state.StartsWith("self-tier-")||state.StartsWith("friend-tier-"))
            {
                var portrait=app.View.Q(className:"fp-identity-line").Q(className:"fp-portrait");
                var point=portrait.worldBound.center-app.View.worldBound.position;
                var color=pixels.GetPixel(Mathf.Clamp((int)(point.x*2),0,pixels.width-1),Mathf.Clamp(pixels.height-1-(int)(point.y*2),0,pixels.height-1));
                Check(report,color.r<.94f||color.g<.94f||color.b<.94f,"portrait aperture is rendered, not blank white: "+state);
            }
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(output,file),pixels.EncodeToPNG());
            RenderTexture.active=old;
            var root=app.View;var full=root.Q("full-person-profile");var footer=root.Q(className:"fp-footer");
            bool bounded=full!=null&&Mathf.Abs(full.worldBound.width-width)<3&&full.worldBound.height>100;
            bool contained=footer==null||footer.worldBound.yMax<=root.worldBound.yMax+1;
            Check(report,bounded&&contained,"profile bounds/footer "+file);
            if(!state.StartsWith("missing")&&!state.StartsWith("blocked")&&full!=null)
            {
                Check(report,full.Query(className:"fp-chip").ToList().Count==5,"five metrics "+file);
                var portrait=full.Q(className:"fp-identity-line")?.Q<Image>("fp-original-frame");
                Check(report,portrait!=null&&portrait.image!=null,"original portrait art bound "+file);
                if(state.Contains("-tier-"))
                {
                    int level=int.Parse(state.Substring(state.LastIndexOf('-')+1));
                    int tier=level==3?1:level==6?2:level==10?3:4;
                    Check(report,portrait!=null&&portrait.image==UiArtwork.Load<Texture2D>("JalsaFullProfileArtV1/portrait-tier"+tier),"exact appearance tier binding "+file);
                }
                foreach(var cls in new[]{"fp-nameplate","fp-room","fp-plaque","fp-honor-display","fp-pedestal"})
                foreach(var element in full.Query(className:cls).ToList())
                {
                    float ratio=cls=="fp-honor-display"?2:3;
                    Check(report,element.layout.height>0&&Mathf.Abs(element.layout.width/element.layout.height-ratio)<.12f,"material aspect "+cls+" "+file+" actual="+element.layout.size);
                }
                foreach(var chip in full.Query(className:"fp-chip").ToList())
                {
                    Check(report,chip.Q<Image>()?.image!=null,"metric art bound "+chip.name+" "+file);
                    var face=chip.Q(className:"fp-chip-face");var number=chip.Q<Label>(className:"fp-chip-value");
                    Check(report,chip is Button&&chip.worldBound.height>=43&&chip.worldBound.width>=43,"metric has 44-unit touch target "+chip.name+" "+file);
                    Check(report,face!=null&&Mathf.Abs(face.worldBound.width/face.worldBound.height-3)<.12f,"metric original material aspect "+chip.name+" "+file);
                    Check(report,number!=null&&!number.isElided&&number.worldBound.xMin>=face.worldBound.xMin&&number.worldBound.xMax<=face.worldBound.xMax,"metric exact digits are not clipped "+chip.name+" "+file);
                    Check(report,chip.worldBound.xMin>=full.worldBound.xMin&&chip.worldBound.xMax<=full.worldBound.xMax,"metric contained in viewport "+chip.name+" "+file);
                }
                var id=full.Q("fp-copy-id");
                Check(report,id!=null&&id.worldBound.height>=43&&id.worldBound.xMin>=full.worldBound.xMin-1&&id.worldBound.xMax<=full.worldBound.xMax+1,"Copy ID target contained "+file);
                if(id!=null)foreach(var child in id.Children())Check(report,child.worldBound.xMin>=id.worldBound.xMin-1&&child.worldBound.xMax<=id.worldBound.xMax+1,"Copy ID contents contained "+file+" child="+child.worldBound+" parent="+id.worldBound+" shrink="+child.resolvedStyle.flexShrink);
            }
            if(state.StartsWith("honor"))
            {
                var shelves=full.Query(className:"fp-shelf").ToList();
                Check(report,shelves.Count==2,"both Honor categories present "+file);
                if(shelves.Count==2)
                {
                    var first=shelves[0].worldBound;var second=shelves[1].worldBound;
                    Check(report,lang==UiLanguage.Darija?second.xMax<=first.xMin+1:first.xMax<=second.xMin+1,"Honor columns respect locale ordering "+file);
                    foreach(var shelf in shelves)
                    {
                        Check(report,shelf.worldBound.yMax<=root.Q<ScrollView>("fp-scroll").contentViewport.worldBound.yMax+1,"both Honor categories initially visible "+file);
                        var title=shelf.Q<Label>(className:"fp-plaque-title");var plaque=shelf.Q(className:"fp-plaque");var count=shelf.Q<Label>(className:"fp-shelf-count");
                        Check(report,!title.isElided&&title.worldBound.height<=plaque.worldBound.height&&title.worldBound.xMin>=plaque.worldBound.xMin&&title.worldBound.xMax<=plaque.worldBound.xMax,"Honor heading fits original plaque "+file);
                        Check(report,!count.isElided&&count.worldBound.xMin>=shelf.worldBound.xMin&&count.worldBound.xMax<=shelf.worldBound.xMax,"Honor exact count contained "+file);
                        if(state=="honor-long"||state=="honor-zero")Check(report,count.text==(state=="honor-long"?"2147483647":"0"),"Honor exact stress count "+file);
                    }
                }
            }
            var room=full?.Q("fp-open-room");
            if(room!=null)Check(report,room.worldBound.width<=361,"room original art has bounded content width "+file);
            if(state.StartsWith("metric-"))
            {
                var exact=root.Q<Label>("fp-metric-exact");var sheet=root.Q("active-sheet");
                Check(report,exact!=null&&!exact.isElided&&exact.worldBound.xMin>=sheet.worldBound.xMin&&exact.worldBound.xMax<=sheet.worldBound.xMax,"metric detail full value visible "+file);
                Check(report,sheet!=null&&sheet.worldBound.yMin>=root.worldBound.yMin-1&&sheet.worldBound.yMax<=root.worldBound.yMax+1,"metric detail sheet contained "+file);
            }
            if(state=="edit")foreach(var field in root.Query<TextField>().ToList())
            {
                var sheet=root.Q("active-sheet");
                var input=field.Q(className:"unity-text-field__input");
                Check(report,input!=null&&input.worldBound.yMin>=field.labelElement.worldBound.yMax-1,"edit input follows its label "+field.name+" "+file);
                Check(report,field.labelElement.resolvedStyle.backgroundColor.a<.01f,"edit label has no inherited cream paint "+field.name+" "+file);
                Check(report,field.labelElement.resolvedStyle.unityTextAlign==(lang==UiLanguage.Darija?TextAnchor.MiddleRight:TextAnchor.MiddleLeft),"localized edit label alignment "+field.name+" "+file);
                Check(report,sheet!=null&&sheet.worldBound.yMin>=root.worldBound.yMin-1&&sheet.worldBound.yMax<=root.worldBound.yMax+1,"edit sheet stays in viewport "+file);
                var text=field.Query<TextElement>().ToList().FirstOrDefault(e=>e.text==field.value&&!string.IsNullOrEmpty(field.value));
                Check(report,text!=null,"edit value has native text element "+field.name+" "+file);
                if(text!=null)
                {
                    var b=text.worldBound;var offset=root.worldBound.position;
                    System.IO.File.AppendAllText(System.IO.Path.Combine(output,"edit-text-diagnostics.txt"),file+"/"+field.name+" type="+text.GetType().Name+" classes="+string.Join(" ",text.GetClasses())+" color="+text.resolvedStyle.color+" background="+text.resolvedStyle.backgroundColor+" radius="+text.resolvedStyle.borderTopLeftRadius+" text="+text.text+System.Environment.NewLine);
                    int ink=0;
                    for(int x=Mathf.Max(0,(int)((b.xMin-offset.x)*2)+3);x<Mathf.Min(pixels.width,(int)((b.xMax-offset.x)*2)-3);x++)
                    for(int y=Mathf.Max(0,(int)((b.yMin-offset.y)*2)+3);y<Mathf.Min(pixels.height,(int)((b.yMax-offset.y)*2)-3);y++)
                    {var c=pixels.GetPixel(x,pixels.height-1-y);if(c.r<.6f&&c.g<.5f&&c.b<.65f)ink++;}
                    Check(report,b.width>=80&&ink>15,"typed edit value is visibly rendered "+field.name+" "+file+" ink="+ink+" bounds="+b);
                }
            }
            Destroy(pixels);
            report.frames.Add(new FrameEvidence{route=app.CurrentRoute.ToString(),language=lang.ToString(),file=file,variant=state,width=width,height=height,contentWidth=full?.worldBound.width??0,contentHeight=full?.worldBound.height??0,footerVisible=contained});
            System.IO.File.WriteAllText(System.IO.Path.Combine(output,"unity-ui-review.json"),JsonUtility.ToJson(report,true));
            panel.targetTexture=null;rt.Release();Destroy(rt);
        }
#endif
    }
}
