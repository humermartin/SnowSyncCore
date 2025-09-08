using log4net;
using Microsoft.Extensions.Hosting;
using SnowSyncCoreRepository.Process;
using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace TamAssetSyncService
{
    public class TamAssetSyncService : BackgroundService
    {
        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);

        /// <summary>
        /// Execute Service
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                Log.Info($"TamAssetSyncService running at: {DateTimeOffset.Now}");
                await Task.Delay(1000, stoppingToken);

                //call process
                RunPeriodically();

                Thread.Sleep(30 * 1000);
            }
        }

        /// <summary>
        /// Start process
        /// </summary>
        protected void RunPeriodically()
        {
            Log.Info("RunPeriodically:");
            var runner = new SyncProcessor();
            
                try
                {
                    runner.Process();
                }
                catch (Exception e)
                {
                    Log.Info("cannot run: " + e, e);
                }
        }
    }
}
