using System;
using System.Collections.Generic;
using System.Linq;
using Jalsa.Application.Matches;
using Jalsa.Rules.Cards;
using Jalsa.Rules.Ronda;
namespace Jalsa.LocalApi
{
    // Explicit synthetic setup, separate from HTTP handlers. No online entropy or user accounts.
    public static class LocalDemoFixture
    {
        public static StoredRondaMatch Create(string matchId="demo-match")
        {
            var prefix=Enumerable.Range(0,2).SelectMany(s=>new[]{1,3,5}.Select(r=>SpanishCard.From((SpanishSuit)s,r))).ToList();
            prefix.AddRange(new[]{2,4,7,12}.Select(r=>SpanishCard.From(SpanishSuit.Coins,r)));
            var deck=prefix.Concat(SpanishCard.Deck().Where(c=>!prefix.Contains(c))).ToArray();
            return new StoredRondaMatch(matchId,RondaRules.Version,0,deck,new[]{"A","B"},Array.Empty<RecordedPlay>());
        }
        public static LocalTestSessions Sessions()=>new(new Dictionary<string,string>{{"demo-a","A"},{"demo-b","B"},{"demo-observer","observer"}});
        public sealed class Access:IMatchAccessPolicy
        {public bool CanAccess(string match,string actor)=>match=="demo-match"&&(actor=="A"||actor=="B"||actor=="observer");}
    }
}
