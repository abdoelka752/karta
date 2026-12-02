using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private static readonly string[] HomeEventKeys={"eventCards","eventParchisi","eventFriends"};
        private static readonly string[] HomeEventArt={"event-cards","event-parchisi","event-friends"};
        private int homeEventIndex;
        private Button homeEventBanner;
        private Label homeEventTitle;
        private VisualElement homeEventDots;
        private float eventOpenAfter;

        private Button HomeDailyButton()
        {
            var button=Button("",DailyTasksSheet,"home-header-tool home-daily-shortcut","home-daily");
            button.tooltip=L("dailyTasks");button.Add(new SymbolElement(UiSymbol.Tasks,42));return button;
        }
        private Button HomeAdButton()
        {
            var button=Button("",HomeAdSheet,"home-header-tool","home-ad");button.tooltip=L("optionalAd");
            button.Add(new Image{image=HomeTexture("ad-icon"),scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore});return button;
        }
        private void HomeAdSheet()
        {
            var sheet=Sheet("optionalAd");sheet.AddToClassList("home-detail-sheet");
            var content=Box("home-ad-preview");content.name="home-ad-preview";
            content.Add(new Image{image=HomeTexture("ad-icon"),scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore});
            content.Add(Label(L("adPreviewInfo"),"social-note"));sheet.Add(content);
        }
        private void BuildHomeEvents(VisualElement page)
        {
            eventOpenAfter=0;
            var carousel=Box("home-carousel");carousel.name="home-event-carousel";
            homeEventBanner=Button("",()=>{if(Time.realtimeSinceStartup>=eventOpenAfter)EventsSheet();},"home-event-banner","home-events");
            var copy=Box("home-event-copy");copy.pickingMode=PickingMode.Ignore;
            copy.Add(Label(L("eventConcept"),"home-event-kicker"));
            homeEventTitle=Label("","home-event-title");homeEventTitle.name="home-event-title";
            if(Language==UiLanguage.English)homeEventTitle.style.fontSize=20;
            var displayFont=Resources.Load<FontAsset>("JalsaDisplay");
            if(displayFont!=null)homeEventTitle.style.unityFontDefinition=FontDefinition.FromSDFFont(displayFont);
            copy.Add(homeEventTitle);homeEventBanner.Add(copy);
            carousel.Add(homeEventBanner);
            homeEventDots=Box("home-event-controls");
            var previous=Button("‹",()=>SelectHomeEvent(homeEventIndex-1),"home-event-arrow","home-event-prev");previous.tooltip=L("previousEvent");homeEventDots.Add(previous);
            for(int i=0;i<HomeEventKeys.Length;i++)
            {
                int index=i;var dot=Button("",()=>SelectHomeEvent(index),"home-event-dot","home-event-dot-"+i);
                dot.tooltip=L(HomeEventKeys[i]);dot.Add(Box("home-dot-ink"));homeEventDots.Add(dot);
            }
            var next=Button("›",()=>SelectHomeEvent(homeEventIndex+1),"home-event-arrow","home-event-next");next.tooltip=L("nextEvent");homeEventDots.Add(next);
            carousel.Add(homeEventDots);page.Add(carousel);SelectHomeEvent(homeEventIndex);
            BindHomeEventSwipe(homeEventBanner);
        }
        private void SelectHomeEvent(int index)
        {
            homeEventIndex=(index%HomeEventKeys.Length+HomeEventKeys.Length)%HomeEventKeys.Length;
            homeEventBanner.style.backgroundImage=HomeTexture(HomeEventArt[homeEventIndex]);
            homeEventBanner.tooltip=L(HomeEventKeys[homeEventIndex]);homeEventTitle.text=L(HomeEventKeys[homeEventIndex]);
            for(int i=0;i<HomeEventKeys.Length;i++)homeEventDots.Q<Button>("home-event-dot-"+i).EnableInClassList("selected",i==homeEventIndex);
        }
        private void BindHomeEventSwipe(Button banner)
        {
            int pointer=-1;Vector2 start=Vector2.zero;bool horizontal=false,vertical=false;
            banner.RegisterCallback<PointerDownEvent>(e=>
            {if(e.button!=0)return;pointer=e.pointerId;start=e.position;horizontal=false;vertical=false;},TrickleDown.TrickleDown);
            banner.RegisterCallback<PointerMoveEvent>(e=>
            {
                if(e.pointerId!=pointer||vertical)return;Vector2 delta=(Vector2)e.position-start;
                if(!horizontal&&Mathf.Abs(delta.y)>10&&Mathf.Abs(delta.y)>Mathf.Abs(delta.x)){vertical=true;eventOpenAfter=Time.realtimeSinceStartup+.3f;return;}
                if(Mathf.Abs(delta.x)>14&&Mathf.Abs(delta.x)>Mathf.Abs(delta.y)*1.3f)horizontal=true;
                if(horizontal){eventOpenAfter=Time.realtimeSinceStartup+.3f;e.StopPropagation();}
            },TrickleDown.TrickleDown);
            banner.RegisterCallback<PointerUpEvent>(e=>
            {
                if(e.pointerId!=pointer)return;Vector2 delta=(Vector2)e.position-start;
                if(horizontal||vertical)eventOpenAfter=Time.realtimeSinceStartup+.3f;
                if(horizontal&&!vertical&&Mathf.Abs(delta.x)>=40)
                {eventOpenAfter=Time.realtimeSinceStartup+.3f;SelectHomeEvent(homeEventIndex+(delta.x<0?1:-1));}
                pointer=-1;horizontal=false;vertical=false;
            },TrickleDown.TrickleDown);
            banner.RegisterCallback<PointerCancelEvent>(e=>{pointer=-1;horizontal=false;vertical=false;eventOpenAfter=Time.realtimeSinceStartup+.3f;});
            banner.RegisterCallback<PointerCaptureOutEvent>(e=>{pointer=-1;horizontal=false;vertical=false;});
        }
    }

    // Responsive native dock: raised central arch, no stretched bitmap or button tiles.
    internal sealed class HomeDockSurface:VisualElement
    {
        public HomeDockSurface()
        {
            name="navigation-dock";AddToClassList("navigation-dock");pickingMode=PickingMode.Ignore;
            generateVisualContent+=context=>
            {
                float w=contentRect.width,h=contentRect.height;if(w<=0||h<=0)return;
                var p=context.painter2D;p.fillColor=new Color32(39,24,65,255);p.strokeColor=new Color32(163,119,180,255);p.lineWidth=1.5f;
                p.BeginPath();p.MoveTo(new Vector2(0,h));p.LineTo(new Vector2(0,38));
                p.BezierCurveTo(new Vector2(0,22),new Vector2(12,20),new Vector2(28,20));
                p.LineTo(new Vector2(w*.5f-63,20));
                p.BezierCurveTo(new Vector2(w*.5f-43,20),new Vector2(w*.5f-37,2),new Vector2(w*.5f,2));
                p.BezierCurveTo(new Vector2(w*.5f+37,2),new Vector2(w*.5f+43,20),new Vector2(w*.5f+63,20));
                p.LineTo(new Vector2(w-28,20));p.BezierCurveTo(new Vector2(w-12,20),new Vector2(w,22),new Vector2(w,38));
                p.LineTo(new Vector2(w,h));p.ClosePath();p.Fill();p.Stroke();
            };
        }
    }
}
