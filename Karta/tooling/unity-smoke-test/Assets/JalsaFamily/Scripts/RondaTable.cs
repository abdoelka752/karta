using System;
using System.Linq;
using Jalsa.Rules.Cards;
using Jalsa.Rules.Practice;
using Jalsa.Rules.Ronda;
using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private RondaPracticeSession rondaPractice;
        private int rondaSelected=-1,rondaPlayerCount=2;
        private int rondaBoundaryRound {get=>social.Room.PracticeBoundary;set=>social.Room.PracticeBoundary=value;}
        private IVisualElementScheduledItem rondaComputerTimer;
        internal RondaPracticeSession RondaPractice => rondaPractice;
        private int LocalRondaSeat => rondaPractice?.LocalSeat??0;
        private bool HasLocalRondaSeat => LocalRondaSeat>=0&&social.Room.GameSeats!=null&&social.Room.GameSeats.View(LocalRondaSeat).Person=="P1"&&!social.Room.GameSeats.View(LocalRondaSeat).Disconnected;
#if UNITY_EDITOR
        internal bool PauseRondaComputerForReview;
        internal void ResetRondaPracticeForReview(int seed=17,SpanishCard[] permutation=null,int players=2)
        {rondaComputerTimer?.Pause();rondaPlayerCount=players;rondaPractice=new RondaPracticeSession(seed,permutation,players-1,players);rondaSelected=-1;rondaBoundaryRound=0;social.Room.GameSeats=NewGameRoster(players,true,true);social.Room.SeatGame=UiRoute.Ronda;social.Room.Practice=rondaPractice;social.Room.Lobby=null;social.Room.MatchCorners=null;}
        internal void ResetRondaLobbyForReview(){ResetRondaPracticeForReview(players:4);social.Room.GameSeats=NewGameRoster(4,false,false);}
#endif
        private void NewRondaPractice(int players)
        {if(!social.Room.Staff("P1")||social.Room.Lobby?.Playing==true){Toast(L("tableMatchRunning"));return;}social.Room.Game=UiRoute.Ronda;rondaPlayerCount=players;rondaPractice=new RondaPracticeSession(Environment.TickCount,playerCount:players);rondaSelected=-1;rondaBoundaryRound=0;social.Room.GameSeats=NewGameRoster(players,players==2,players==2);social.Room.SeatGame=UiRoute.Ronda;social.Room.Practice=rondaPractice;social.Room.Lobby=null;social.Room.MatchCorners=null;Show(UiRoute.Ronda);}
        private void RondaModeSheet()
        {
            if(!social.Room.Staff("P1")||social.Room.Lobby?.Playing==true){Toast(L("tableMatchRunning"));return;}
            var sheet=Sheet("rondaPlayerCount");sheet.Add(Label(L("rondaModeRestarts"),"sub"));
            foreach(int count in new[]{2,4})
            {int chosen=count;sheet.Add(Button(L(count==2?"rondaTwoPlayers":"rondaFourPlayers"),()=>NewRondaPractice(chosen),"secondary","ronda-mode-"+count));}
        }
        private void BuildRondaTable(VisualElement table)
        {
            if(rondaPractice!=social.Room.Practice)rondaSelected=-1;
            rondaPractice=social.Room.Practice;
            if(rondaPractice==null){rondaPractice=new RondaPracticeSession(Environment.TickCount,playerCount:rondaPlayerCount);social.Room.Practice=rondaPractice;}
            rondaPlayerCount=rondaPractice.PlayerCount;
            app.AddToClassList("ronda-room");
            if(social.Room.SeatGame!=UiRoute.Ronda||social.Room.GameSeats.Capacity!=rondaPlayerCount){social.Room.GameSeats=NewGameRoster(rondaPlayerCount,rondaPlayerCount==2,rondaPlayerCount==2);social.Room.SeatGame=UiRoute.Ronda;social.Room.Practice=rondaPractice;social.Room.Lobby=null;social.Room.MatchCorners=null;}
            var roster=social.Room.GameSeats;
            if(rondaPractice.Closed&&rondaBoundaryRound!=rondaPractice.RoundNumber){roster.CompleteRound(SeatNow);rondaBoundaryRound=rondaPractice.RoundNumber;}
            bool waiting=!roster.Playing&&!rondaPractice.Closed;
            var v=!waiting&&HasLocalRondaSeat?rondaPractice.PlayerView:rondaPractice.PublicView;
            var top=Box("ronda-heading");top.Add(Label(L("ronda"),"ronda-title"));
            var tools=Box("ronda-heading-tools");
            var mode=Button("",RondaModeSheet,"ronda-mode","ronda-layout");mode.tooltip=L("rondaPlayerCount");mode.Add(new RoomGlyph(RoomIcon.People,17));
            var modeCount=Label(v.HandCounts.Count.ToString(),"ronda-mode-count");modeCount.languageDirection=LanguageDirection.LTR;mode.Add(modeCount);mode.SetEnabled(social.Room.Staff("P1")&&social.Room.Lobby?.Playing!=true);tools.Add(mode);
            var reset=Button(L("rondaNewPractice"),()=>
            {
                var sheet=Sheet("rondaNewPractice");sheet.Add(Label(L("rondaRestartInfo"),"sub"));
                sheet.Add(Button(L("confirm"),()=>NewRondaPractice(rondaPlayerCount),"primary","ronda-restart-confirm"));
            },"ronda-reset","ronda-restart");reset.tooltip=L("rondaNewPractice");reset.SetEnabled(social.Room.Staff("P1")&&social.Room.Lobby?.Playing!=true);tools.Add(reset);top.Add(tools);table.Add(top);

            table.Insert(0,new RondaFelt());
            var arena=Box("ronda-arena");arena.name="room-game-stage";table.Add(arena);
            var surface=Box("ronda-board");surface.name="ronda-felt-surface";arena.Add(surface);
            var stats=Box("ronda-stats");stats.Add(RondaCounter("rondaStock",v.DeckCount.ToString()));
            stats.Add(RondaCounter("rondaDeal",v.DealNumber+" / "+(rondaPlayerCount==2?6:3)));if(!waiting)surface.Add(stats);
            var center=Box("ronda-center");center.name="ronda-center";surface.Add(center);
            var predicted=rondaSelected>=0?RondaRules.Capture(v.Table,new SpanishCard(rondaSelected)).Select(c=>c.Id).ToArray():new int[0];
            var centerCards=Box("ronda-center-wrap");centerCards.languageDirection=LanguageDirection.LTR;
            if(!waiting&&v.Table.Count>0)center.Add(centerCards);
            foreach(var card in waiting?new SpanishCard[0]:v.Table.ToArray())
            {
                var item=RondaCard(card,false);item.name="ronda-table-"+card.Id;item.AddToClassList("ronda-table-card");
                if(predicted.Contains(card.Id))item.AddToClassList("ronda-capture-target");centerCards.Add(item);
            }
            center.RegisterCallback<GeometryChangedEvent>(e=>
            {
                int count=waiting?0:v.Table.Count;
                if(count==0||center.contentRect.width<=0||center.contentRect.height<=0)return;
                // Choose the row/column arrangement that yields the largest faces,
                // instead of forcing two tiny rows whenever there are six cards.
                float w=1;
                for(int columns=1;columns<=count;columns++)
                {
                    int rows=(count+columns-1)/columns;
                    float fit=Mathf.Min(54,Mathf.Min((center.contentRect.width-2)/columns-4,((center.contentRect.height-2)/rows-4)/1.54f));
                    w=Mathf.Max(w,Mathf.Floor(fit));
                }
                foreach(var item in centerCards.Query<Button>(className:"ronda-table-card").ToList())
                {item.style.width=w;item.style.height=Mathf.Floor(w*1.54f);}
            });
            if(v.Table.Count==0)center.Add(Label(L("rondaClearTable"),"ronda-empty"));
            if(waiting)
            {
                var summary=Box("ronda-lobby-summary");summary.Add(Label(L("seatWaiting"),"ronda-empty"));
                var count=Label(roster.OccupiedCount+" / "+roster.Capacity,"ronda-empty");count.languageDirection=LanguageDirection.LTR;summary.Add(count);center.Add(summary);
            }

            int handCorner=MatchCorner(Math.Max(0,LocalRondaSeat),rondaPlayerCount);
            app.EnableInClassList("ronda-local-top",handCorner==1||handCorner==2);
            var hand=Box("ronda-hand");hand.name="ronda-hand";hand.AddToClassList("ronda-hand-corner-"+handCorner);arena.Add(hand);
            for(int i=0;i<v.OwnHand.Count;i++)
            {
                var chosen=v.OwnHand[i];var item=RondaCard(chosen,true);item.name="ronda-hand-"+chosen.Id;
                float spread=i-(v.OwnHand.Count-1)*.5f;
                item.style.position=Position.Absolute;item.style.left=(190-(65+(v.OwnHand.Count-1)*34))*.5f+i*34;
                item.style.top=20+Mathf.Abs(spread)*3;item.style.rotate=new Rotate(new Angle(spread*8,AngleUnit.Degree));
                bool selected=rondaSelected==chosen.Id;if(selected)item.AddToClassList("ronda-selected");
                item.SetEnabled(!rondaPractice.Closed&&v.TurnSeat==LocalRondaSeat&&roster.Playing);
                item.clicked+=()=>SelectRondaCard(chosen.Id);hand.Add(item);BindRondaCardDrag(item,chosen.Id,center);
            }
            if(rondaSelected>=0)hand.Q<Button>("ronda-hand-"+rondaSelected)?.BringToFront();
            for(int seat=0;seat<rondaPlayerCount;seat++)
            {
                string placement="corner-"+MatchCorner(seat,rondaPlayerCount);
                arena.Add(RondaSeat(v,seat,placement));
            }
            var actions=Box("ronda-actions");
            string status=waiting?L("seatWaiting"):rondaPractice.Closed?v.WinnerTeam>=0?L(v.WinnerTeam==LocalRondaSeat%2?"rondaWon":"rondaLost"):L("rondaRoundDone"):L(v.TurnSeat==LocalRondaSeat?"rondaDragInstruction":"rondaThinking");
            if(!HasLocalRondaSeat)status=L(rondaPractice.Closed?"rondaRoundDone":"seatBotFinishes");
            var hint=Label(status,"ronda-status");hint.name="ronda-status";actions.Add(hint);
            if(rondaPractice.Closed)
            {
                string key=v.WinnerTeam>=0?social.Room.Lobby?.Playing==true?"tableBackLobby":"rondaNewPractice":"rondaNextRound";
                actions.Add(Button(L(key),()=>
                {
                    if(v.WinnerTeam>=0){if(social.Room.Lobby?.Playing==true)ReturnToTableLobby();else NewRondaPractice(rondaPlayerCount);return;}
                    ProvisionRoster(roster,true);if(!social.Room.Staff("P1")||!roster.BeginRound("P1",SeatNow))return;
                    rondaPractice.NextRound();rondaSelected=-1;Show(UiRoute.Ronda);
                },"primary ronda-play","ronda-next"));
                actions.Q<Button>("ronda-next").SetEnabled(roster.CanManage("P1")&&(v.WinnerTeam>=0||roster.Ready));
            }
            else if(waiting)
            {
                var start=Button(L("start"),()=>{ProvisionRoster(roster,true);if(social.Room.Staff("P1")&&roster.BeginRound("P1",SeatNow))Show(UiRoute.Ronda);},"primary ronda-play","ronda-start-seats");
                start.SetEnabled(roster.Ready&&roster.CanManage("P1"));actions.Add(start);
            }
            var lobbyBack=Button(L("tableBackLobby"),()=>{var sheet=Sheet("tableBackLobby");sheet.Add(Label(L("tableReturnWarning"),"sub"));sheet.Add(Button(L("confirm"),ReturnToTableLobby,"primary","table-return-confirm"));},"ronda-reset","table-back-lobby");lobbyBack.SetEnabled(social.Room.Staff("P1"));actions.Add(lobbyBack);table.Add(actions);QueueRondaComputer();
        }
        private VisualElement RondaSeat(RondaView view,int seat,string placement)
        {
            var group=Box("ronda-seat ronda-seat-"+placement);group.name="ronda-seat-"+seat;
            var slot=social.Room.GameSeats.View(seat);
            var avatar=Button("",()=>GameSeatSheet(seat),"ronda-seat-avatar","ronda-player-"+seat);avatar.tooltip=slot.Person??slot.NextPerson??L(slot.BotUntilBoundary?"seatBotFinishes":"seatEmpty");
            avatar.Add(slot.Person!=null?RoomAvatar(43):new RoomGlyph(RoomIcon.Plus,16));if(!rondaPractice.Closed&&view.TurnSeat==seat)avatar.AddToClassList("ronda-seat-turn");if(slot.Person!=null)avatar.Add(TableMicBadge(slot.Person));group.Add(avatar);
            if(slot.Person==null){group.Add(Label(L(slot.NextPerson!=null?"seatNextRound":slot.InvitedPerson!=null?"seatPending":slot.BotUntilBoundary?"seatBotFinishes":"seatEmpty"),"ronda-seat-note"));return group;}
            if(!social.Room.GameSeats.Playing&&!rondaPractice.Closed)return group;
            var score=Label(view.Scores[seat%2]+" / 41","ronda-seat-score");score.languageDirection=LanguageDirection.LTR;group.Add(score);
            var captured=Box("ronda-seat-captured");var pile=Box("ronda-captured-pile");pile.Add(Box("ronda-captured-back"));pile.Add(Box("ronda-captured-front"));captured.Add(pile);
            var count=Label(view.CapturedCounts[seat%2].ToString(),"ronda-captured-count");count.languageDirection=LanguageDirection.LTR;captured.Add(count);captured.tooltip=L("rondaTaken");group.Add(captured);
            if(seat!=LocalRondaSeat)
            {
                bool side=false;
                var backs=Box("ronda-backs");backs.name=seat==1?"ronda-opponent-backs":"ronda-backs-"+seat;
                for(int i=0;i<view.HandCounts[seat];i++)
                {
                    var back=Box("ronda-back");back.style.position=Position.Absolute;
                    back.style.left=side?7:i*12;back.style.top=side?i*11:Mathf.Abs(i-1)*2;
                    back.style.rotate=new Rotate(new Angle((side?placement=="left"?90:-90:0)+(i-1)*7,AngleUnit.Degree));
                    back.Add(Label("JF","ronda-back-mark"));backs.Add(back);
                }
                group.Add(backs);
            }
            return group;
        }
        private Button RondaCard(SpanishCard card,bool own)
        {
            var button=new Button();button.AddToClassList("ronda-card");if(own)button.AddToClassList("ronda-own-card");
            button.tooltip=card.Rank+" • "+L(new[]{"suitCoins","suitCups","suitSwords","suitClubs"}[(int)card.Suit]);
            button.Add(new Image {image=CardArtwork.Face(card.Rank,(int)card.Suit),scaleMode=ScaleMode.ScaleToFit,tintColor=Color.white,pickingMode=PickingMode.Ignore});
            if(!own)button.focusable=false;return button;
        }
        private VisualElement RondaCounter(string key,string value)
        {
            var counter=Box("ronda-counter");counter.Add(Label(L(key),"ronda-stat"));
            var number=Label(value,"ronda-stat ronda-number");number.languageDirection=LanguageDirection.LTR;counter.Add(number);return counter;
        }
        private void PlayRondaSelection()
        {
            if(roomApplicationPaused||rondaSelected<0||rondaPractice==null||rondaPractice.Closed||!social.Room.GameSeats.Playing||!HasLocalRondaSeat)return;
            var result=rondaPractice.Play(new SpanishCard(rondaSelected));if(!result.Accepted){Toast(L("rondaMoveRejected"));return;}
            rondaSelected=-1;Show(UiRoute.Ronda);
        }
        private void QueueRondaComputer()
        {
            rondaComputerTimer?.Pause();if(roomApplicationPaused||social.RoomMinimized||CurrentRoute!=UiRoute.Ronda||rondaPractice==null||rondaPractice!=social.Room.Practice||rondaPractice.Closed||social.Room.GameSeats?.Playing!=true||rondaPractice.PublicView.TurnSeat==LocalRondaSeat&&HasLocalRondaSeat||overlay!=null||rondaDragCancel!=null)return;
#if UNITY_EDITOR
            if(PauseRondaComputerForReview)return;
#endif
            var session=rondaPractice;var room=social.Room;var root=app;long revision=session.PublicView.Revision;
            rondaComputerTimer=app.schedule.Execute(()=>
            {
                if(roomApplicationPaused||social.RoomMinimized||CurrentRoute!=UiRoute.Ronda||app!=root||social.Room!=room||room.Practice!=session||rondaPractice!=session||session.PublicView.Revision!=revision||overlay!=null||room.GameSeats?.Playing!=true)return;
                session.PlayComputer(!HasLocalRondaSeat);rondaSelected=-1;Show(UiRoute.Ronda);
            }).StartingIn(650);
        }
    }
}
