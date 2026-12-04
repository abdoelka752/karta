using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Jalsa.Infrastructure.Sqlite;
namespace Jalsa.LocalApi
{
    internal static class Program
    {
        private static async Task<int> Main(string[] args)
        {
            if(!args.Contains("--local-test-only")){Console.Error.WriteLine("Explicit --local-test-only and --database <absolute-private-file> required. No production mode.");return 2;}
            string database=null;int port=5088;bool seed=false;
            for(int i=0;i<args.Length;i++)switch(args[i]){
                case "--local-test-only":break;case "--seed-demo":seed=true;break;
                case "--database" when i+1<args.Length:database=args[++i];break;
                case "--port" when i+1<args.Length&&int.TryParse(args[i+1],out port):i++;break;
                default:Console.Error.WriteLine("Invalid local-test arguments.");return 2;
            }
            try{
                var store=new SqliteRondaMatchStore(database);if(seed)store.TryCreate(LocalDemoFixture.Create());
                await using var app=LocalApiHost.Build(new LocalApiOptions{EnableLocalTestMode=true,Port=port},store,new LocalDemoFixture.Access(),LocalDemoFixture.Sessions());
                await app.StartAsync();Console.WriteLine("LOCAL TEST ONLY: "+string.Join(",",app.Urls));await app.WaitForShutdownAsync();return 0;
            }catch(Exception){Console.Error.WriteLine("Local-test host failed. Check private database/configuration; no production mode.");return 1;}
        }
    }
}
