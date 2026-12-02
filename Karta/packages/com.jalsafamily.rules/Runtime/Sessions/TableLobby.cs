using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Jalsa.Rules.Sessions
{
    public enum TableMode { Duel, Individuals, Teams }
    public static class GameModeCatalog
    {
        public static int Capacity(string game) => game=="chess"||game=="draughts"||game=="quinza"?2:4;
        public static IReadOnlyList<TableMode> Modes(string game,int count)
        {
            if(count==2&&new[]{"ronda","hez2","quinza","parchisi","chess","draughts"}.Contains(game))return new[]{TableMode.Duel};
            if(count==3&&new[]{"ronda","hez2","parchisi"}.Contains(game))return new[]{TableMode.Individuals};
            if(count==4&&game=="parchisi")return new[]{TableMode.Teams,TableMode.Individuals};
            if(count==4&&game=="hez2")return new[]{TableMode.Individuals};
            if(count==4&&(game=="ronda"||game=="touti"))return new[]{TableMode.Teams};
            return new TableMode[0];
        }
        public static bool HasEngine(string game,int count,TableMode mode)=>game=="ronda"&&(count==2&&mode==TableMode.Duel||count==4&&mode==TableMode.Teams);
    }
    public sealed class LobbyProposal
    {
        public string Game {get;}
        public TableMode Mode {get;}
        public long Version {get;}
        public ReadOnlyCollection<string> Players {get;}
        public ReadOnlyCollection<int> Corners {get;}
        private readonly HashSet<string> ready=new HashSet<string>();
        public bool Ready(string person)=>ready.Contains(person);
        internal void Accept(string person)=>ready.Add(person);
        internal LobbyProposal(string game,TableMode mode,long version,string[] players,int[] corners)
        {Game=game;Mode=mode;Version=version;Players=Array.AsReadOnly(players);Corners=Array.AsReadOnly(corners);}
    }
    // Trusted local preview input, not server authorization. Seat identity is independent of voice mute.
    public sealed class TableLobby
    {
        public SeatRoster Seats {get;}
        public string Game {get;private set;}
        public bool Playing {get;private set;}
        public LobbyProposal Proposal {get;private set;}
        public TableLobby(string owner,IReadOnlyList<string> occupants=null){Seats=new SeatRoster(owner,4,occupants);}
        public bool Select(string actor,string game)
        {
            if(!Seats.CanManage(actor)||!Seats.IsPresent(actor)||Playing||!new[]{"ronda","hez2","quinza","touti","parchisi","draughts","chess"}.Contains(game))return false;
            Game=game;Proposal=null;return true;
        }
        public bool OpenCorner(int corner)=>corner>=0&&corner<4&&(!Playing)&&(Game==null||GameModeCatalog.Capacity(Game)==4||corner==0||corner==2);
        public bool ChoiceValid(LobbyProposal choice,long now)
        {
            Seats.Tick(now);
            return choice!=null&&ReferenceEquals(Proposal,choice)&&!Playing&&choice.Version==Seats.Version&&choice.Game==Game&&choice.Players.All(Seats.IsPresent);
        }
        public LobbyProposal Choose(string actor,TableMode mode,long now)
        {
            Seats.Tick(now);
            if(!Seats.CanManage(actor)||!Seats.IsPresent(actor)||Playing||Seats.Invitations.Any(i=>i.Status==SeatInviteStatus.Pending))return null;
            var corners=Enumerable.Range(0,4).Where(i=>Seats.View(i).Person!=null).ToArray();
            if(corners.Any(i=>Seats.View(i).Disconnected||!Seats.IsPresent(Seats.View(i).Person))||!GameModeCatalog.Modes(Game,corners.Length).Contains(mode))return null;
            // Compact diagonally for a duel, retaining the original identities and explicit engine mapping.
            var players=corners.Select(i=>Seats.View(i).Person).ToArray();
            var display=corners.Length==2?new[]{0,2}:corners;
            Proposal=new LobbyProposal(Game,mode,Seats.Version,players,display);return Proposal;
        }
        public bool Accept(string actor,LobbyProposal choice,long now)
        {if(!ChoiceValid(choice,now)||!choice.Players.Contains(actor))return false;choice.Accept(actor);return true;}
        public bool Start(string actor,LobbyProposal choice,long now)
        {
            if(!Seats.CanManage(actor)||!Seats.IsPresent(actor)||!ChoiceValid(choice,now)||choice.Players.Any(p=>!choice.Ready(p)))return false;
            Playing=true;return true;
        }
    }
}
