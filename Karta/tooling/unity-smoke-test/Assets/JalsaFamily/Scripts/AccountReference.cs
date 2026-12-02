using UnityEngine;
using UnityEngine.UIElements;

namespace Jalsa.Family.UI
{
    public sealed partial class JalsaApp
    {
        private void AccountReference(VisualElement page)
        {
            app.AddToClassList("account-reference");
            var identity=Button("",()=>OpenFullProfile("P1"),"account-identity","profile-edit");
            var avatar=Box("account-avatar");avatar.Add(RoomProfilePortrait("P1",48));AddTierFrame(avatar,social.SelfProfile.Level,72,false);identity.Add(avatar);
            var copy=Box("account-identity-copy");copy.Add(Label("P1 • "+L("you"),"account-name"));copy.Add(Label(L("viewEditProfile"),"account-muted"));
            var badges=Box("account-badges");badges.Add(Label(L("level")+" 4","account-badge"));badges.Add(Label("VIP • "+L("previewBadge"),"account-badge account-vip-badge"));copy.Add(badges);identity.Add(copy);identity.Add(Label(Language==UiLanguage.Darija?"‹":"›","account-chevron"));page.Add(identity);
            var stats=Box("account-stats");
            int following=0,friends=0,followers=0;foreach(var p in social.People.Values){if(p.Following)following++;if(p.Friend)friends++;if(p.FollowsYou)followers++;}
            AccountStat(stats,following.ToString(),"followingCount");AccountStat(stats,friends.ToString(),"friends");AccountStat(stats,followers.ToString(),"followers");page.Add(stats);
            var own=social.Rooms[0];var room=Button("",OpenOwnRoom,"account-room-card","profile-my-room");
            room.Add(RoomCover(own,"account-room-cover"));var roomCopy=Box("account-room-copy");roomCopy.Add(Label(L("myRoom"),"account-room-eyebrow"));roomCopy.Add(Label(PreviewRoomTitle(own),"account-room-name"));roomCopy.Add(Label(L(social.HasOwnRoom?"enterRoom":"create"),"account-muted"));room.Add(roomCopy);room.Add(Label(Language==UiLanguage.Darija?"‹":"›","account-chevron"));page.Add(room);
            var wallet=AccountCard(page,"wallet");var balance=Button("",()=>Show(UiRoute.Shop),"account-wallet-row","profile-wallet");balance.Add(new SymbolElement(UiSymbol.Coin,22){Ink=new Color32(210,157,42,255)});balance.Add(Label(L("coins"),"account-row-title"));balance.Add(Label("—","account-balance"));wallet.Add(balance);
            var benefits=Box("account-benefits");
            benefits.Add(AccountFeature("VIP",UiSymbol.Crown,()=>AccountVip(),"profile-vip","account-vip"));
            benefits.Add(AccountFeature("level",UiSymbol.Level,AccountDetails,"profile-level","account-level"));wallet.Add(benefits);
            var tools=AccountCard(page,"generalTools");var grid=Box("account-tools");
            grid.Add(AccountTool("dailyTasks",UiSymbol.Tasks,DailyTasksSheet,"profile-daily"));
            grid.Add(AccountTool("shop",UiSymbol.Shop,()=>Show(UiRoute.Shop),"profile-shop"));
            grid.Add(AccountTool("friends",UiSymbol.Friends,()=>Show(UiRoute.Friends),"profile-friends"));
            grid.Add(AccountTool("ranking",UiSymbol.Cup,()=>Show(UiRoute.Ranking),"profile-ranking"));tools.Add(grid);
            var more=AccountCard(page,"accountTools");more.Add(AccountRow("myResults",UiSymbol.Cup,AccountResults,"profile-results"));more.Add(AccountRow("events",UiSymbol.Bell,EventsSheet,"profile-events"));
            more.Add(AccountRow("link",UiSymbol.Lock,()=>{var sheet=Sheet("link");foreach(var provider in new[]{"Google","Apple","Facebook"})sheet.Add(Button(provider,Demo,"secondary wide-button"));PanelNote(sheet,"demoOnly");},"profile-link"));
            more.Add(AccountRow("settings",UiSymbol.Settings,()=>Show(UiRoute.Settings),"profile-settings"));page.Add(Label(L("sampleIdentity"),"account-footnote"));
        }
        private VisualElement AccountCard(VisualElement page,string key){var panel=Box("account-card");panel.Add(Label(L(key),"account-card-title"));page.Add(panel);return panel;}
        private void AccountStat(VisualElement row,string value,string key){var cell=Box("account-stat");cell.Add(Label(value,"account-stat-number"));cell.Add(Label(L(key),"account-stat-label"));row.Add(cell);}
        private Button AccountFeature(string key,UiSymbol icon,System.Action action,string id,string cls)
        {var b=Button("",action,"account-feature "+cls,id);b.Add(Label(key=="VIP"?"VIP":L(key),"account-feature-title"));b.Add(new SymbolElement(icon,32){Ink=new Color32(178,128,38,255)});b.Add(Label(L("previewBadge"),"account-muted"));return b;}
        private Button AccountTool(string key,UiSymbol symbol,System.Action action,string id)
        {var b=Button("",action,"account-tool",id);var icon=Box("account-tool-icon");icon.Add(new SymbolElement(symbol,25){Ink=new Color32(127,104,183,255)});b.Add(icon);b.Add(Label(L(key),"account-tool-label"));return b;}
        private Button AccountRow(string key,UiSymbol symbol,System.Action action,string id)
        {var b=Button("",action,"account-row",id);b.Add(new SymbolElement(symbol,22){Ink=new Color32(83,77,96,255)});b.Add(Label(L(key),"account-row-title"));b.Add(Label(Language==UiLanguage.Darija?"‹":"›","account-chevron"));return b;}
        private void AccountDetails()
        {var sheet=Sheet("profile");sheet.AddToClassList("reference-sheet");sheet.Add(Label("P1 • "+L("sample"),"social-title"));sheet.Add(Label(L("level")+" 4 • 120 / 200 XP • "+L("sample"),"social-note"));var track=Box("level-track");track.Add(Box("level-fill"));sheet.Add(track);sheet.Add(Label(L("profileEditPreview"),"social-note"));}
        private void AccountVip()
        {var sheet=Sheet("vipTitle");sheet.AddToClassList("reference-sheet");sheet.Add(new SymbolElement(UiSymbol.Trophy,40){Ink=new Color32(206,156,45,255)});sheet.Add(Label(L("vipPreview"),"social-note"));}
        private void AccountResults()
        {var sheet=Sheet("myResults");sheet.AddToClassList("reference-sheet");sheet.Add(Label(L("resultsPending"),"social-note"));foreach(var game in Games){var row=Box("social-result-row");row.Add(Label(L(GameKey(game)),"social-note"));row.Add(Label("—","social-note"));sheet.Add(row);}}
    }
}
