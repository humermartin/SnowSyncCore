using log4net;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SnowSyncCoreRepository.Process
{
    public class SyncProcessor : Processor
    {
        /// <summary>
        /// override process method
        /// </summary>
        public override void Process()
        {
            RunProcess(new TriggerEventProcessor());
            RunProcess(new IncomingMsgProcessor());
            RunProcess(new TriggerEventCleanup());
        }

        /// <summary>
        /// run process
        /// </summary>
        /// <param name="processor"></param>
        protected void RunProcess(Processor processor)
        {
            Log.Info($"starting process: {processor.GetType()}");
            try
            {
                var task = Task.Factory.StartNew(() => { processor.Process(); });
                task.Wait();
                Log.Info($"finished process: {processor.GetType()}");
            }
            catch (Exception e)
            {
                Log.Warn($"cannot process: {processor.GetType()} : {e}", e);
            }
        }
    }
}
