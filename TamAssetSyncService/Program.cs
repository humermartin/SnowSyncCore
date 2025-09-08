using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;
using System.Reflection;
using System.Xml;


namespace TamAssetSyncService
{
    public class Program
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(Program)); 

        public static void Main(string[] args)
        {
            //setup log4net
            CreateLog4NetConfig();

            //build host
            CreateHostBuilder(args).Build().Run();

        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddHostedService<TamAssetSyncService>();
                }).UseWindowsService();


        /// <summary>
        /// load and setup log4net configuration
        /// </summary>
        public static void CreateLog4NetConfig()
        {
            XmlDocument log4NetConfig = new XmlDocument();
            var rootDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            log4NetConfig.Load(File.OpenRead($"{rootDir}\\log4net.config"));
            var repo = log4net.LogManager.CreateRepository(Assembly.GetEntryAssembly(), typeof(log4net.Repository.Hierarchy.Hierarchy));
            log4net.Config.XmlConfigurator.Configure(repo, log4NetConfig["log4net"]);
            Log.Info("Application - Main is invoked");
        }
    }
}
