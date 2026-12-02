using System;
using System.Linq;
using Jalsa.Rules.Cards;
using Jalsa.Rules.Ronda;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private Action rondaDragCancel;
        private void SelectRondaCard(int id)
        {
            if(rondaPractice==null||rondaPractice.Closed||rondaPractice.PublicView.TurnSeat!=LocalRondaSeat||!rondaPractice.PlayerView.OwnHand.Any(c=>c.Id==id))return;
            rondaSelected=id;
            var capture=RondaRules.Capture(rondaPractice.PlayerView.Table,new SpanishCard(id)).Select(c=>c.Id).ToArray();
            foreach(var card in app.Query<Button>(className:"ronda-own-card").ToList())card.EnableInClassList("ronda-selected",card.name=="ronda-hand-"+id);
            foreach(var card in rondaPractice.PublicView.Table)app.Q<Button>("ronda-table-"+card.Id)?.EnableInClassList("ronda-capture-target",capture.Contains(card.Id));
            app.Q("ronda-hand-"+id)?.BringToFront();
        }
        private void BindRondaCardDrag(Button card,int id,VisualElement dropZone)
        {
            int pointer=-1;Vector2 start=Vector2.zero;bool moved=false;Image ghost=null;
            var session=rondaPractice;long revision=0,rosterVersion=0;
            void Cancel()
            {
                int old=pointer;pointer=-1;ghost?.RemoveFromHierarchy();ghost=null;card.style.opacity=1;dropZone.RemoveFromClassList("ronda-drop-ready");
                rondaSelected=-1;foreach(var item in app.Query<Button>(className:"ronda-selected").ToList())item.RemoveFromClassList("ronda-selected");foreach(var item in app.Query<Button>(className:"ronda-capture-target").ToList())item.RemoveFromClassList("ronda-capture-target");
                if(old>=0&&card.HasPointerCapture(old))card.ReleasePointer(old);rondaDragCancel=null;
            }
            card.RegisterCallback<PointerDownEvent>(e=>
            {
                if(pointer>=0){e.StopImmediatePropagation();return;}
                if(e.button!=0||pointer>=0||overlay!=null||!card.enabledInHierarchy||session!=rondaPractice||session.PublicView.TurnSeat!=LocalRondaSeat)return;
                rondaDragCancel?.Invoke();pointer=e.pointerId;start=e.position;moved=false;revision=session.PublicView.Revision;rosterVersion=social.Room.GameSeats.Version;
                SelectRondaCard(id);rondaComputerTimer?.Pause();rondaDragCancel=Cancel;card.CapturePointer(pointer);e.StopImmediatePropagation();
            },TrickleDown.TrickleDown);
            card.RegisterCallback<PointerMoveEvent>(e=>
            {
                if(e.pointerId!=pointer)return;
                Vector2 point=e.position;if((point-start).sqrMagnitude>=64)moved=true;
                if(moved)
                {
                    if(ghost==null){ghost=new Image {name="ronda-drag-ghost",image=CardArtwork.Face(new SpanishCard(id).Rank,(int)new SpanishCard(id).Suit),scaleMode=ScaleMode.ScaleToFit,pickingMode=PickingMode.Ignore};ghost.AddToClassList("ronda-drag-ghost");app.Add(ghost);card.style.opacity=.25f;}
                    var local=app.WorldToLocal(point);ghost.style.left=local.x-32.5f;ghost.style.top=local.y-48;
                    dropZone.EnableInClassList("ronda-drop-ready",dropZone.worldBound.Contains(point));
                }
                e.StopImmediatePropagation();
            },TrickleDown.TrickleDown);
            card.RegisterCallback<PointerUpEvent>(e=>
            {
                if(e.pointerId!=pointer)return;
                bool valid=moved&&dropZone.worldBound.Contains(e.position)&&CurrentRoute==UiRoute.Ronda&&overlay==null&&session==rondaPractice&&session.PublicView.Revision==revision&&social.Room.GameSeats.Version==rosterVersion;
                Cancel();e.StopImmediatePropagation();
                if(valid){rondaSelected=id;PlayRondaSelection();}
            },TrickleDown.TrickleDown);
            card.RegisterCallback<PointerCancelEvent>(e=>{if(e.pointerId==pointer){Cancel();e.StopImmediatePropagation();}});
            card.RegisterCallback<PointerCaptureOutEvent>(e=>{if(e.pointerId==pointer)Cancel();});
            card.RegisterCallback<DetachFromPanelEvent>(e=>{if(pointer>=0)Cancel();});
            card.RegisterCallback<KeyDownEvent>(e=>{if(e.keyCode==KeyCode.Return&&overlay==null){SelectRondaCard(id);PlayRondaSelection();e.StopImmediatePropagation();}},TrickleDown.TrickleDown);
        }
    }
}
