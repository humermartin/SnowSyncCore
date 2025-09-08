using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.Reflection;
using System.Xml;

namespace SnowSyncCore
{
    public class Program
    {
        /// <summary>
        /// member which holds the log4net logger
        /// </summary>
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(Program));

        /// <summary>
        /// main entry
        /// </summary>
        /// <param name="args"></param>
        public static void Main(string[] args)
        {

            //setup log4net
            CreateLog4NetConfig();

            //setup webhost
            CreateWebHostBuilder(args).Build().Run();

        }

        /// <summary>
        /// load and setup log4net configuration
        /// </summary>
        public static void CreateLog4NetConfig()
        {
            XmlDocument log4NetConfig = new XmlDocument();
            log4NetConfig.Load(File.OpenRead("log4net.config"));
            var repo = log4net.LogManager.CreateRepository(Assembly.GetEntryAssembly(), typeof(log4net.Repository.Hierarchy.Hierarchy));
            log4net.Config.XmlConfigurator.Configure(repo, log4NetConfig["log4net"]);
            Log.Info("Application - Main is invoked");
        }

        /// <summary>
        /// create webhost builder
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public static IWebHostBuilder CreateWebHostBuilder(string[] args) =>
            WebHost.CreateDefaultBuilder(args)
                .UseStartup<Startup>();
    }
}
