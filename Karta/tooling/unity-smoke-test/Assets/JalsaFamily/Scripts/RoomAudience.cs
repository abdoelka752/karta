using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        // Neutral original placeholders; real account photos can replace them when accounts are connected.
        private VisualElement RoomAvatar(float size)
        {
            var avatar=new RoomGlyph(RoomIcon.Avatar,size);avatar.AddToClassList("room-avatar-image");return avatar;
        }
        private void BuildGuestMicrophones()
        {
            // The room mic strip is the single visible entry point for guest seats.
            // These controls never create or occupy game seats.
            var roomView=app;float lastGridWidth=-1;bool? lastCompact=null;
            var strip=new ScrollView(ScrollViewMode.Horizontal){name="room-mics",horizontalScrollerVisibility=ScrollerVisibility.Hidden,verticalScrollerVisibility=ScrollerVisibility.Hidden};
            strip.AddToClassList("wire-mics");strip.languageDirection=LanguageDirection.LTR;
            strip.tooltip=L("tableGuestVoice")+" • "+L("tableGuestsNotPlayers");
            var grid=Box("room-guest-grid");strip.Add(grid);
            for(int row=0;row<2;row++)
            {
                var line=Box("wire-mic-row");grid.Add(line);
                for(int column=0;column<5;column++)
                {
                    int index=row*5+column;
                    var button=GuestMicButton(index);line.Add(button);
                }
            }
            // Constrain the grid to the actual viewport in normal portraits.
            // The compact class puts both groups side by side in one scrollable row.
            strip.contentViewport.RegisterCallback<GeometryChangedEvent>(e=>
            {
                bool compact=roomView.ClassListContains("room-compact");
                float width=strip.contentViewport.contentRect.width;
                if(width<=0)return;
                float desired=compact?Mathf.Max(500,width):width;
                if(Mathf.Abs(lastGridWidth-desired)>.5f){lastGridWidth=desired;grid.style.width=desired;}
                if(lastCompact!=compact){lastCompact=compact;if(!compact)strip.scrollOffset=Vector2.zero;}
            });
            app.Add(strip);
        }
        private Button GuestMicButton(int index)
        {
            var room=social.Room;var roster=room.MicSeats;var slot=roster.View(index);
            bool held=false,moved=false;int pointer=-1;double started=0;Vector2 origin=Vector2.zero;
            var button=Button("",()=>
            {
                bool manage=held,skip=moved;held=false;moved=false;
                if(!skip&&social.Room==room&&room.MicSeats==roster)TapRoomMic(index,manage);
            },"wire-mic","room-guest-mic-"+index);
            var dot=Box("wire-mic-dot");dot.pickingMode=PickingMode.Ignore;button.Add(dot);
            if(slot.Person!=null)
            {
                dot.Add(RoomProfilePortrait(slot.Person,26));dot.Add(TableMicBadge(slot.Person));
                if(slot.Person=="P1")dot.AddToClassList("room-self-seat");button.tooltip=(index+1)+" • "+slot.Person;
            }
            else PaintEmptyGuestMic(button,room,index);
            if(CanManageMicSettings(room,index))
            {
                // Let native Clickable/ScrollView arbitrate the gesture. Only classify
                // a completed stationary primary press; never capture or open mid-drag.
                button.RegisterCallback<PointerDownEvent>(e=>
                {
                    if(e.button!=0||pointer>=0)return;
                    held=false;moved=false;pointer=e.pointerId;started=Time.realtimeSinceStartupAsDouble;origin=new Vector2(e.position.x,e.position.y);
                },TrickleDown.TrickleDown);
                button.RegisterCallback<PointerMoveEvent>(e=>
                {if(e.pointerId==pointer&&Vector2.Distance(origin,new Vector2(e.position.x,e.position.y))>12f){moved=true;held=false;}},TrickleDown.TrickleDown);
                button.RegisterCallback<PointerUpEvent>(e=>
                {
                    if(e.pointerId!=pointer)return;
                    pointer=-1;var position=new Vector2(e.position.x,e.position.y);
                    moved|=Vector2.Distance(origin,position)>12f||!button.worldBound.Contains(position);
                    held=!moved&&Time.realtimeSinceStartupAsDouble-started>=.45;
                    // If ScrollView cancels Clickable, do not carry a stale hold into keyboard submit.
                    button.schedule.Execute(()=>{held=false;moved=false;});
                },TrickleDown.TrickleDown);
                button.RegisterCallback<PointerCancelEvent>(e=>{if(e.pointerId==pointer){pointer=-1;held=false;moved=false;}});
                button.RegisterCallback<PointerCaptureOutEvent>(e=>{if(e.pointerId==pointer){pointer=-1;held=false;moved=false;}});
            }
            return button;
        }
        private void PaintEmptyGuestMic(Button button,PreviewRoom room,int index)
        {
            if(room.MicSeats.View(index).Person!=null)return;
            bool locked=room.MicSeats.IsLocked(index);
            var dot=button.Q(className:"wire-mic-dot");if(dot==null)return;
            dot.Clear();dot.Add(new RoomGlyph(locked?RoomIcon.Lock:RoomIcon.Plus,12));
            button.tooltip=(index+1)+" • "+L(locked?"roomMicLocked":"seatEmpty")+(room.Staff("P1")?" • "+L("roomMicHoldSettings"):"");
            button.SetEnabled(room.MicSeats.IsPresent("P1")&&(room.Staff("P1")||(social.MayTakeMic&&!locked&&!SeatedForVoice)));
        }
        private void RefreshGuestMicLock(int index)
        {
            var button=app.Q<Button>("room-guest-mic-"+index);
            if(button!=null)PaintEmptyGuestMic(button,social.Room,index);
        }
        private string[] RoomViewerIds()
        {
            var room=social.Room;
            return new[]{"P1"}.Concat(room.AudienceIds).Distinct().Where(p=>!room.AbsentParticipants.Contains(p)&&!room.IsRestricted(p,ModerationNow)&&room.MicSeats.SeatOf(p)<0&&room.GameSeats.SeatOf(p)<0).ToArray();
        }
        private void BuildRoomAudience()
        {
            var viewers=RoomViewerIds();var audience=Box("wire-audience");audience.name="room-audience";audience.languageDirection=LanguageDirection.LTR;
            var faces=Box("room-audience-faces");audience.Add(faces);
            int shown=Mathf.Min(10,viewers.Length);
            for(int i=0;i<shown;i++)
            {
                string id=viewers[i];
                var person=Button("",()=>RoomParticipantSheet(id),"wire-audience-person","room-viewer-"+i);
                person.tooltip=L("audience")+" • "+id;var avatar=RoomProfilePortrait(id,24);if(id=="P1")avatar.AddToClassList("room-self-seat");person.Add(avatar);faces.Add(person);
            }
            if(viewers.Length>10)
            {
                var more=Label("+"+(viewers.Length-10),"room-audience-more");more.name="room-audience-more";more.pickingMode=PickingMode.Ignore;
                more.languageDirection=LanguageDirection.LTR;more.tooltip=L("roomAllViewers");audience.Add(more);
            }
            var total=RoomIconButton(RoomIcon.People,RoomAudienceSheet,"chatbar-members",L("roomAllViewers"),18);
            total.AddToClassList("room-audience-count");var number=Label(viewers.Length.ToString(),"room-audience-number");number.languageDirection=LanguageDirection.LTR;total.Add(number);audience.Add(total);
            app.Add(audience);
        }
        private void RoomAudienceSheet()
        {
            var viewers=RoomViewerIds();var sheet=RoomManagementSheet("roomAllViewers");sheet.AddToClassList("room-audience-sheet");
            var count=Label(viewers.Length.ToString(),"sub");count.name="room-audience-total";count.languageDirection=LanguageDirection.LTR;sheet.Add(count);
            var list=RoomManagementScroll(sheet,Mathf.Clamp(150f+48f*Mathf.Min(viewers.Length,12),220f,660f));list.name="room-audience-list";list.AddToClassList("room-audience-list");
            for(int i=0;i<viewers.Length;i++)
            {
                string id=viewers[i];var row=Button("",()=>RoomParticipantSheet(id),"room-audience-row","room-audience-row-"+i);
                row.Add(RoomProfilePortrait(id,34));row.Add(Label(id=="P1"?L("you"):RoomProfileDetails(id)?.DisplayName??(social.People.ContainsKey(id)?id:L("previewViewer")+" "+(i+1)),"sub"));list.Add(row);
            }
        }
    }
}
