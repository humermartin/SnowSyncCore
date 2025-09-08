using log4net;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.Tam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SnowSyncCoreRepository.Process
{
    public class IncomingMsgProcessor : Processor
    {
        public override void Process()
        {
            runProcessor();
        }

        public void runProcessor()
        {
            AssetSyncProcessor assetSyncProcessor = new AssetSyncProcessor();
            Context.Properties[assetSyncProcessor.GetType().Name] = assetSyncProcessor;
            runProcessor(assetSyncProcessor);
        }

        public void runProcessor(AssetSyncProcessor assetSyncProcessor)
        {
            using (var sasCtx = new SnowAssetSyncContext())
            {
                List<IncomingMsg> inMsgs = sasCtx.IncomingMsgs
                    .Where(im => im.Status == (int)InMsgStatus.NEW)
                    .OrderBy(im => im.CreateTime).ThenBy(im => im.Stamp)
                    .ToList();
                handleMessages(inMsgs, assetSyncProcessor);
            }
        }

        public List<IncomingMsg> handleMessages(List<IncomingMsg> inMsgs, AssetSyncProcessor assetSyncProcessor)
        {
            var handledInMsgs = new List<IncomingMsg>();

            //Parallel.ForEach(inMsgs, im =>
            //{
            //    using (var sasCtx = new SnowAssetSyncContext())
            //    using (var tamCtx = new TamCtx())
            //    {
            //        Context.Properties[sasCtx.GetType().Name] = sasCtx;
            //        Context.Properties[tamCtx.GetType().Name] = tamCtx;

            //        var ctxLocInMessage = sasCtx.IncomingMsgs.Single(m => m.Id == im.Id);
            //        ctxLocInMessage = handleMessage(ctxLocInMessage, assetSyncProcessor, sasCtx, tamCtx);
            //        sasCtx.SaveChanges();

            //        handledInMsgs.Add(ctxLocInMessage);
            //    }
            //});

            inMsgs.ForEach(im =>
            {
                using (var sasCtx = new SnowAssetSyncContext()) using (var tamCtx = new TamCtx())
                {
                    Context.Properties[sasCtx.GetType().Name] = sasCtx;
                    Context.Properties[tamCtx.GetType().Name] = tamCtx;

                    var ctxLocInMessage = sasCtx.IncomingMsgs.Single(m => m.Id == im.Id);

                    ctxLocInMessage = handleMessage(ctxLocInMessage, assetSyncProcessor, sasCtx, tamCtx);
                    sasCtx.SaveChanges();

                    handledInMsgs.Add(ctxLocInMessage);
                }
            });

            return handledInMsgs;
        }

        public IncomingMsg handleMessage(IncomingMsg inMsg, AssetSyncProcessor assetSyncProcessor, SnowAssetSyncContext sasCtx, TamCtx tamCtx)
        {
            try
            {
                assetSyncProcessor.ExecuteTamAssetImport((int) inMsg.GetObject().InventoryId, inMsg, tamCtx);

                inMsg.Status = (int) InMsgStatus.HANDLED;
                inMsg.ProcessingMessage = InMsgStatus.HANDLED.ToString();

                Log.Info($"handled message {inMsg}");

            }
            catch (Exception e)
            {
                inMsg.ProcessingMessage = $"FAILURE: {e.ToString()}\n\t{inMsg.ProcessingMessage}";
            }
            

            return inMsg;
        }
    }
}
