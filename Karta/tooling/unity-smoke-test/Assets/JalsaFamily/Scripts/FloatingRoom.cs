using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private const string LocalRoomPerson="P1";
        private bool roomApplicationPaused, roomRefreshAfterPause;
        private static bool IsRoomScreen(UiRoute route)=>route==UiRoute.LiveRoom||IsGame(route);
        private PreviewRoom ListeningRoom()=>social.Rooms.Find(r=>r.Id==social.ListeningRoom);
        private bool CanStayRoomSession(PreviewRoom room)=>room!=null&&social.Rooms.Contains(room)&&social.ListeningRoom==room.Id&&room.CanRemain(LocalRoomPerson,ModerationNow);
        private bool CanEnterRoomSession(PreviewRoom room)=>room!=null&&social.Rooms.Contains(room)&&
            (social.ListeningRoom==room.Id?CanStayRoomSession(room):room.CanJoin(LocalRoomPerson,ModerationNow));
        private string RoomEntryFailure(PreviewRoom room)=>room!=null&&room.Private&&room.Owner!=LocalRoomPerson&&!room.IsRestricted(LocalRoomPerson,ModerationNow)?"roomEntryClosed":"seatUnavailable";
        private bool EnsureRoomSession()
        {
            var room=social.Room;
            if(!CanEnterRoomSession(room))return false;
            if(!string.IsNullOrEmpty(social.ListeningRoom))return social.ListeningRoom==room.Id&&!room.AbsentParticipants.Contains(LocalRoomPerson);
            // Legacy direct preview entry has no session yet; bind it once, never replace another room.
            room.AbsentParticipants.Remove(LocalRoomPerson);
            social.ListeningRoom=room.Id;social.RoomMinimized=false;return true;
        }
        private void RememberRoomOnNavigation(UiRoute destination)
        {
            if(IsRoomScreen(CurrentRoute)&&!IsRoomScreen(destination)&&social.ListeningRoom==social.ActiveRoom&&!string.IsNullOrEmpty(social.ListeningRoom))
            {social.RoomResumeRoute=CurrentRoute;social.RoomMinimized=true;}
            else if(IsRoomScreen(destination)&&social.ListeningRoom==social.ActiveRoom&&!string.IsNullOrEmpty(social.ListeningRoom))social.RoomMinimized=false;
        }
        private static bool HasRunningRoomMatch(PreviewRoom room)=>room.Lobby?.Playing==true||room.GameSeats?.Playing==true;
        private static UiRoute RoomEntryRoute(PreviewRoom room)
        {
            if(room.Lobby?.Playing==true&&IsGame(room.Game))return room.Game;
            if(room.Practice!=null)return UiRoute.Ronda;
            return UiRoute.LiveRoom;
        }
        private bool TickRoomSession(PreviewRoom room)
        {
            if(room==null)return false;
            bool changed=room.MicSeats?.Tick(SeatNow)==true;
            changed=(room.GameSeats?.Tick(SeatNow)==true)||changed;
            if(room.Lobby!=null&&room.Lobby.Seats!=room.GameSeats)changed=room.Lobby.Seats.Tick(SeatNow)||changed;
            room.Authority.Tick(ModerationNow);
            return changed;
        }
        private void OnApplicationPause(bool paused)
        {
            if(!Application.isPlaying)return;
            bool wasPaused=roomApplicationPaused;roomApplicationPaused=paused;
            if(paused){rondaDragCancel?.Invoke();rondaComputerTimer?.Pause();return;}
            if(!wasPaused)return;
            var room=ListeningRoom();
            bool changed=TickRoomSession(room);
            // Opening a native photo picker also pauses the player. Do not dismiss it or lose its UI.
            if(room!=null&&room==social.Room&&IsRoomScreen(CurrentRoute)&&!social.RoomMinimized)
            {
                roomRefreshAfterPause|=changed;
                var root=app;
                root?.schedule.Execute(()=>{if(app==root&&!roomApplicationPaused)ResumeRoomUiAfterPause();});
            }
        }
#if UNITY_EDITOR
        internal void PauseRoomForReview(bool paused)=>OnApplicationPause(paused);
#endif
        private void ResumeRoomUiAfterPause()
        {
            if(roomApplicationPaused||overlay!=null||!IsRoomScreen(CurrentRoute)||social.RoomMinimized)return;
            if(roomRefreshAfterPause){roomRefreshAfterPause=false;Show(CurrentRoute);return;}
            if(CurrentRoute==UiRoute.Ronda)QueueRondaComputer();
        }
        private void RoomExitSheet()
        {
            if(app.Q("room-keep")!=null||!EnsureRoomSession())return;
            var sheet=Sheet("roomExitOptions");sheet.AddToClassList("room-exit-sheet");
            var trigger=app.Q<Button>("room-exit");
            if(trigger!=null){trigger.style.visibility=Visibility.Hidden;sheet.RegisterCallback<DetachFromPanelEvent>(e=>trigger.style.visibility=Visibility.Visible);}
            sheet.Add(Label(L("keepRoomDescription"),"room-exit-copy"));
            var keep=Button("",MinimizeCurrentRoom,"room-exit-choice room-keep-choice","room-keep");keep.tooltip=L("keepRoom");keep.Add(new RoomGlyph(RoomIcon.Minimize,40));sheet.Add(keep);sheet.Add(Label(L("keepRoom"),"room-exit-label"));
            var leave=Button("",()=>EndRoomSession(true),"room-exit-choice room-leave-choice","room-leave");leave.tooltip=L("leaveRoom");leave.Add(new RoomGlyph(RoomIcon.Power,40));sheet.Add(leave);sheet.Add(Label(L("leaveRoom"),"room-exit-label"));
            sheet.Add(Label(L("roomSessionPreview"),"room-exit-copy"));
        }
        private void BuildRoomSwipeEdge()
        {
            // Physical left edge in every language; never competes with the board or chat scroll.
            var edge=Box("room-swipe-edge");edge.name="room-swipe-edge";
            var grip=Box("room-swipe-grip");grip.pickingMode=PickingMode.Ignore;edge.Add(grip);app.Add(edge);
            int pointer=-1;Vector2 start=Vector2.zero,delta=Vector2.zero;
            edge.RegisterCallback<PointerDownEvent>(e=>
            {
                if(e.button!=0||pointer!=-1||overlay!=null)return;
                pointer=e.pointerId;start=app.WorldToLocal((Vector2)e.position);delta=Vector2.zero;
                edge.CapturePointer(pointer);e.StopPropagation();
            });
            edge.RegisterCallback<PointerMoveEvent>(e=>
            {
                if(e.pointerId!=pointer)return;delta=app.WorldToLocal((Vector2)e.position)-start;e.StopPropagation();
            });
            edge.RegisterCallback<PointerUpEvent>(e=>
            {
                if(e.pointerId!=pointer)return;
                bool minimize=delta.x>=80&&Mathf.Abs(delta.y)<=45&&delta.x>Mathf.Abs(delta.y)*2;
                pointer=-1;edge.ReleasePointer(e.pointerId);e.StopPropagation();if(minimize)MinimizeCurrentRoom();
            });
            edge.RegisterCallback<PointerCancelEvent>(e=>{if(e.pointerId!=pointer)return;pointer=-1;edge.ReleasePointer(e.pointerId);});
            edge.RegisterCallback<PointerCaptureOutEvent>(e=>{if(e.pointerId==pointer)pointer=-1;});
        }
        private void MinimizeCurrentRoom()
        {
            if(!IsRoomScreen(CurrentRoute)||!EnsureRoomSession())return;
            social.RoomResumeRoute=CurrentRoute;social.RoomMinimized=true;Show(UiRoute.Rooms);
        }
        private void RestoreRoomSession()
        {
            var room=ListeningRoom();
            if(!CanStayRoomSession(room))
            {EndRoomSession(true);Toast(L("seatUnavailable"));return;}
            TickRoomSession(room);
            social.ActiveRoom=room.Id;SelectedGame=room.Game;host=room.Owner==LocalRoomPerson;social.RoomMinimized=false;
            hasSeat=room.GameSeats?.SeatOf(LocalRoomPerson)>=0;
            Show(IsGame(social.RoomResumeRoute)?social.RoomResumeRoute:RoomEntryRoute(room));
        }
        private void EndRoomSession(bool navigate)
        {
            var leaving=ListeningRoom();
            rondaDragCancel?.Invoke();rondaComputerTimer?.Pause();rondaSelected=-1;
            if(leaving!=null)
            {
                // Presence is not membership. Leave both the match roster and the old consent roster.
                leaving.AbsentParticipants.Add(LocalRoomPerson);leaving.LocalMicMuted=true;
                ReleaseLocalRoomSeat(leaving,leaving.GameSeats);
                ReleaseLocalRoomSeat(leaving,leaving.MicSeats);
                if(leaving.Lobby!=null&&leaving.Lobby.Seats!=leaving.GameSeats)ReleaseLocalRoomSeat(leaving,leaving.Lobby.Seats);
                // Role offers remain in Notifications (they are not seat offers).
                TickRoomSession(leaving);
            }
            social.ListeningRoom="";social.RoomMinimized=false;social.RoomResumeRoute=UiRoute.LiveRoom;
            social.SelfOnMic=false;social.MicGranted=false;hasSeat=false;micRequested=false;roomRefreshAfterPause=false;
            app?.Q("mini-room-card")?.RemoveFromHierarchy();
            if(navigate)Show(UiRoute.Rooms);
        }
        private void ReleaseLocalRoomSeat(PreviewRoom room,Jalsa.Rules.Sessions.SeatRoster roster)
        {
            if(roster==null)return;
            roster.Leave(LocalRoomPerson,SeatNow);roster.CancelFor(LocalRoomPerson);
            ProvisionRoomRoster(room,roster);
        }
        private void MiniBounds(out Vector2 min,out Vector2 max)
        {
            float width=app.resolvedStyle.width,height=app.resolvedStyle.height;
            if(float.IsNaN(width)||width<1)width=390;if(float.IsNaN(height)||height<1)height=844;
            var nav=app.Q(className:"bottom-nav");float navHeight=nav?.resolvedStyle.height??70;
            if(float.IsNaN(navHeight))navHeight=70;
            float bottom=app.resolvedStyle.paddingBottom,top=app.resolvedStyle.paddingTop;
            if(float.IsNaN(bottom))bottom=0;if(float.IsNaN(top))top=0;
            min=new Vector2(8,top+30);max=new Vector2(Mathf.Max(8,width-88-8),Mathf.Max(min.y,height-bottom-navHeight-100-10));
        }
        private void PlaceMiniRoom(VisualElement card,Vector2? requested=null)
        {
            MiniBounds(out var min,out var max);
            var position=requested??new Vector2(Mathf.Lerp(min.x,max.x,Mathf.Clamp01(social.MiniX)),Mathf.Lerp(min.y,max.y,Mathf.Clamp01(social.MiniY)));
            position.x=Mathf.Clamp(position.x,min.x,max.x);position.y=Mathf.Clamp(position.y,min.y,max.y);
            if(requested.HasValue)
            {
                if(max.x>min.x)social.MiniX=(position.x-min.x)/(max.x-min.x);
                if(max.y>min.y)social.MiniY=(position.y-min.y)/(max.y-min.y);
            }
            // Do not write identical layout values or measure the card to position itself.
            if(requested.HasValue||Mathf.Abs(card.resolvedStyle.left-position.x)>.1f||float.IsNaN(card.resolvedStyle.left))card.style.left=position.x;
            if(requested.HasValue||Mathf.Abs(card.resolvedStyle.top-position.y)>.1f||float.IsNaN(card.resolvedStyle.top))card.style.top=position.y;
        }
        private void BuildFloatingRoomCard()
        {
            if(!social.RoomMinimized||string.IsNullOrEmpty(social.ListeningRoom)||IsGame(CurrentRoute)||CurrentRoute==UiRoute.LiveRoom)return;
            var room=ListeningRoom();if(!CanStayRoomSession(room)){EndRoomSession(false);return;}
            var card=Box("mini-room-card");card.name="mini-room-card";
            var restore=Button("",()=>{if(social.ListeningRoom==room.Id&&social.RoomMinimized&&card.parent==app)RestoreRoomSession();},"mini-room-restore","mini-room-restore");restore.tooltip=L("restoreRoom");
            var cover=RoomCover(room,"mini-room-cover");cover.pickingMode=PickingMode.Ignore;restore.Add(cover);
            var name=Label(PreviewRoomTitle(room),"mini-room-name");name.pickingMode=PickingMode.Ignore;restore.Add(name);
            var status=Label(L(social.MutedRooms.Contains(room.Id)?"miniRoomMuted":"miniRoomPreview"),"mini-room-status");status.pickingMode=PickingMode.Ignore;restore.Add(status);card.Add(restore);
            var close=Button("×",()=>{if(social.ListeningRoom==room.Id&&social.RoomMinimized&&card.parent==app)EndRoomSession(false);},"mini-room-close","mini-room-close");close.tooltip=L("leaveRoom");card.Add(close);app.Add(card);
            int pointer=-1;bool moved=false;Vector2 start=Vector2.zero,origin=Vector2.zero;
            restore.RegisterCallback<PointerDownEvent>(e=>
            {
                if(e.button!=0||pointer!=-1)return;pointer=e.pointerId;moved=false;start=app.WorldToLocal((Vector2)e.position);origin=new Vector2(card.resolvedStyle.left,card.resolvedStyle.top);
                restore.CapturePointer(pointer);e.StopImmediatePropagation();
            },TrickleDown.TrickleDown);
            restore.RegisterCallback<PointerMoveEvent>(e=>
            {
                if(e.pointerId!=pointer)return;var delta=app.WorldToLocal((Vector2)e.position)-start;
                if(delta.sqrMagnitude>36)moved=true;if(moved)PlaceMiniRoom(card,origin+delta);e.StopImmediatePropagation();
            });
            restore.RegisterCallback<PointerUpEvent>(e=>
            {
                if(e.pointerId!=pointer)return;bool open=!moved;pointer=-1;if(restore.HasPointerCapture(e.pointerId))restore.ReleasePointer(e.pointerId);e.StopImmediatePropagation();if(open&&social.ListeningRoom==room.Id&&social.RoomMinimized&&card.parent==app)RestoreRoomSession();
            });
            restore.RegisterCallback<PointerCancelEvent>(e=>{if(e.pointerId!=pointer)return;pointer=-1;if(restore.HasPointerCapture(e.pointerId))restore.ReleasePointer(e.pointerId);});
            restore.RegisterCallback<PointerCaptureOutEvent>(e=>{if(e.pointerId==pointer)pointer=-1;});
            var root=app;bool placementQueued=false;
            void QueuePlacement()
            {
                if(placementQueued||app!=root||card.parent!=root)return;
                placementQueued=true;card.schedule.Execute(()=>
                {placementQueued=false;if(app==root&&card.parent==root)PlaceMiniRoom(card);});
            }
            EventCallback<GeometryChangedEvent> resize=e=>
            {if(Mathf.Abs(e.oldRect.width-e.newRect.width)>.1f||Mathf.Abs(e.oldRect.height-e.newRect.height)>.1f)QueuePlacement();};
            root.RegisterCallback<GeometryChangedEvent>(resize);
            card.RegisterCallback<DetachFromPanelEvent>(e=>root.UnregisterCallback<GeometryChangedEvent>(resize));
            QueuePlacement();
            card.schedule.Execute(()=>
            {
                if(app!=root||card.parent!=root||social.ListeningRoom!=room.Id)return;
                if(!CanStayRoomSession(room)){EndRoomSession(false);return;}
                TickRoomSession(room);
            }).Every(1000);
        }
    }
}
