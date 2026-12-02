using System;
using System.Linq;
using Jalsa.Rules.Sessions;
using Jalsa.Rules.Practice;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private bool SeatedForVoice => social.Room.MicSeats?.SeatOf("P1")>=0||social.Room.GameSeats?.SeatOf("P1")>=0;
        private string ModeKey(TableMode mode)=>mode==TableMode.Teams?"tableTeams":mode==TableMode.Individuals?"tableIndividuals":"tableDuel";
        private TableLobby EnsureLobby()
        {
            var room=social.Room;
            if(room.Lobby==null)room.Lobby=new TableLobby(room.Owner);
            if(!room.Lobby.Playing)room.GameSeats=room.Lobby.Seats;
            ProvisionRoster(room.Lobby.Seats,true);return room.Lobby;
        }
        private void SelectTableGame(UiRoute game)
        {
            var lobby=EnsureLobby();if(!social.Room.Staff("P1")||!lobby.Select("P1",GameKey(game)))return;
            SelectedGame=game;social.Room.Game=game;Show(UiRoute.LiveRoom);
        }
        private void BuildTableLobby(VisualElement table)
        {
            app.AddToClassList("table-lobby");var lobby=EnsureLobby();table.Add(new RondaFelt());
            var stage=Box("table-lobby-stage");stage.name="room-game-stage";table.Add(stage);
            stage.Add(Label(L("tableChooseGame"),"table-lobby-title"));
            var games=Box("table-game-grid");stage.Add(games);
            foreach(var game in Games)
            {
                var chosen=game;var tile=Button("",()=>SelectTableGame(chosen),"table-game-tile","table-game-"+GameKey(game));
                tile.SetEnabled(lobby.Seats.CanManage("P1")&&!lobby.Playing);
                tile.EnableInClassList("table-game-selected",lobby.Game==GameKey(game));
                tile.tooltip=L(GameKey(game));
                tile.Add(new SymbolElement(GameIcon(game),25){Ink=new Color32(244,211,139,255)});tile.Add(Label(L(game==UiRoute.Draughts?"tableDraughtsShort":GameKey(game)),"table-game-name"));games.Add(tile);
            }
            stage.Add(Label(L(lobby.Game==null?"tableSelectFirst":"tableSeatingHint"),"table-lobby-note"));
            var actions=Box("table-lobby-actions");stage.Add(actions);
            var count=Label(lobby.Seats.OccupiedCount+" / "+(lobby.Game==null?4:GameModeCatalog.Capacity(lobby.Game)),"table-seat-count");count.languageDirection=LanguageDirection.LTR;actions.Add(count);
            bool canStart=lobby.Game!=null&&lobby.Seats.CanManage("P1")&&!lobby.Playing&&GameModeCatalog.Modes(lobby.Game,lobby.Seats.OccupiedCount).Count>0;
            var start=Button(L("start"),ChooseTableMode,"primary","room-start");
            start.SetEnabled(canStart);start.style.display=canStart?DisplayStyle.Flex:DisplayStyle.None;actions.Add(start);
            actions.EnableInClassList("table-lobby-no-start",!canStart);
            for(int i=0;i<4;i++)
            {
                int corner=i;var slot=lobby.Seats.View(i);
                if(lobby.OpenCorner(i)||slot.Person!=null||slot.InvitedPerson!=null)table.Add(TableCorner(corner,i));
            }
        }
        private VisualElement TableCorner(int corner,int seat)
        {
            var slot=social.Room.GameSeats.View(seat);var group=Box("table-corner table-corner-"+corner);group.name="table-corner-"+corner;
            var button=Button("",()=>GameSeatSheet(seat),"table-seat-avatar","table-player-"+seat);button.tooltip=slot.Person??L("seatEmpty");
            button.Add(slot.Person==null?new RoomGlyph(RoomIcon.Plus,16):RoomProfilePortrait(slot.Person,43));
            if(slot.Person!=null)button.Add(TableMicBadge(slot.Person));group.Add(button);
            if(slot.Person==null)group.Add(Label(L(slot.InvitedPerson!=null?"seatPending":"seatEmpty"),"table-seat-note"));
            return group;
        }
        private VisualElement TableMicBadge(string person)
        {
            var badge=Box("table-mic-badge");badge.pickingMode=PickingMode.Ignore;badge.userData=person;
            PaintRoomMicBadge(badge,social.Room,person);return badge;
        }
        private void PaintRoomMicBadge(VisualElement badge,PreviewRoom room,string person)
        {
            bool forced=room.ForcedMuted.Contains(person), silenced=person!="P1"&&room.LocallySilenced.Contains(person);
            badge.EnableInClassList("room-forced-mute",forced);badge.Clear();
            badge.Add(new RoomGlyph(forced?RoomIcon.MicMuted:silenced?RoomIcon.SpeakerMuted:person=="P1"&&!room.LocalMicMuted?RoomIcon.Mic:RoomIcon.MicMuted,10));
        }
        private void RefreshRoomMicBadges(PreviewRoom room,string target)
        {
            foreach(var badge in app.Query<VisualElement>(className:"table-mic-badge").ToList())
                if(badge.userData is string person&&person==target)PaintRoomMicBadge(badge,room,person);
        }
        private void ChooseTableMode()
        {
            var lobby=EnsureLobby();if(!lobby.Seats.CanManage("P1")||lobby.Playing)return;
            var modes=GameModeCatalog.Modes(lobby.Game,lobby.Seats.OccupiedCount);
            if(modes.Count==0){Toast(L("tableNeedPlayers"));return;}
            if(modes.Count==1){ConfirmTableRoster(modes[0]);return;}
            var sheet=Sheet("tableChooseMode");sheet.Add(Label(L("tableFourChoice"),"sub"));
            foreach(var mode in modes){var selected=mode;sheet.Add(Button(L(ModeKey(mode)),()=>ConfirmTableRoster(selected),"secondary","table-mode-"+mode));}
        }
        private void ConfirmTableRoster(TableMode mode)
        {
            var room=social.Room;var lobby=EnsureLobby();var choice=lobby.Choose("P1",mode,SeatNow);
            if(choice==null){Toast(L("tableRosterChanged"));return;}
            ShowTableReadiness(room,lobby,choice);
        }
        private void ShowTableReadiness(PreviewRoom room,TableLobby lobby,LobbyProposal choice)
        {
            var sheet=Sheet("tableReadyTitle");sheet.Add(Label(L(choice.Game)+" • "+L(ModeKey(choice.Mode)),"sub"));
            sheet.Add(Label(L("tableConsentPreview"),"legal"));
            foreach(var person in choice.Players)
            {
                string target=person;var ready=Button(target+" • "+L(choice.Ready(target)?"tableReady":target=="P1"?"tableAgree":"tablePreviewAgree"),()=>
                {
                    if(social.Room!=room||!lobby.Accept(target,choice,SeatNow)){Toast(L("tableRosterChanged"));return;}
                    ShowTableReadiness(room,lobby,choice);
                },"secondary","table-ready-"+target);ready.SetEnabled(!choice.Ready(target));sheet.Add(ready);
            }
            bool engine=GameModeCatalog.HasEngine(choice.Game,choice.Players.Count,choice.Mode);
            if(!engine)sheet.Add(Label(L("tableModePreview"),"sub"));
            var start=Button(L(engine?"tableStartPractice":"tableStartPreview"),()=>
            {
                ProvisionRoster(lobby.Seats,true);
                if(social.Room!=room||!room.Staff("P1")||!lobby.Start("P1",choice,SeatNow)){Toast(L("tableRosterChanged"));return;}
                room.MatchCorners=choice.Corners.ToArray();
                room.GameSeats=new SeatRoster(room.Owner,choice.Players.Count,choice.Players);
                ProvisionRoster(room.GameSeats,true);room.GameSeats.BeginRound("P1",SeatNow);
                room.SeatGame=room.Game;
                if(engine)
                {
                    rondaPlayerCount=choice.Players.Count;rondaSelected=-1;rondaBoundaryRound=0;
                    rondaPractice=new RondaPracticeSession(Environment.TickCount,playerCount:rondaPlayerCount,localSeat:room.GameSeats.SeatOf("P1"));room.Practice=rondaPractice;
                }
                Show(room.Game);
            },"primary","table-start-confirm");start.SetEnabled(choice.Players.All(choice.Ready));sheet.Add(start);
        }
        private void ReturnToTableLobby()
        {
            if(!social.Room.Staff("P1"))return;
            var room=social.Room;var occupants=new string[4];
            if(room.GameSeats!=null)for(int i=0;i<room.GameSeats.Capacity;i++)occupants[MatchCorner(i,room.GameSeats.Capacity)]=room.GameSeats.View(i).Person;
            room.Lobby=new TableLobby(room.Owner,occupants);room.GameSeats=room.Lobby.Seats;room.Practice=null;room.MatchCorners=null;rondaPractice=null;Show(UiRoute.LiveRoom);
        }
        private int MatchCorner(int seat,int count)=>social.Room.MatchCorners!=null&&seat<social.Room.MatchCorners.Length?social.Room.MatchCorners[seat]:count==2?seat==0?0:2:seat;
        private void BuildPreviewCorners(VisualElement table)
        {
            int count=social.Room.Lobby?.Playing==true?social.Room.GameSeats.Capacity:Math.Min(social.Room.GameSeats.Capacity,GameModeCatalog.Capacity(GameKey(SelectedGame)));
            for(int i=0;i<count;i++)table.Add(TableCorner(MatchCorner(i,count),i));
            if(social.Room.Lobby?.Playing==true)
            {
                var choice=social.Room.Lobby.Proposal;
                table.Add(Label(L(ModeKey(choice.Mode))+" • "+L("tableModePreview"),"table-match-note"));
            }
        }
    }
}
