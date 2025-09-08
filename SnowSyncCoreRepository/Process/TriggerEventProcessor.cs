using TamAccess;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.Tam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using static SnowSyncCoreRepository.Data.SnowAssetSyncContext;

namespace SnowSyncCoreRepository.Process
{
    public class TriggerEventProcessor : Processor
    {
        public override void Process()
        {
            ImportTamEvents();
        }

        public void ImportTamEvents()
        {
            using (var tam = new TamCtx())
            {
                Context.Properties[tam.GetType().Name] = tam;
                tam.GetNewestTriggeredInventarIds().ForEach(invId => ImportEvent(invId.Value));
            }
        }

        public IncomingMsg ImportEvent(int inventarId)
        {
            try
            {
                using (var tam = new TamCtx()) // create a new persistence context for each inventar!
                {
                    return ImportEvent(inventarId, tam);
                }
            }
            catch (Exception e)
            {
                Log.Info($"cannot import events {inventarId}: {e}");
            }
            return null;
        }

        public IncomingMsg ImportEvent(int inventarId, TamCtx tam)
        {
            try
            {
                var events = tam.GetNewestInventarTriggerevents(inventarId);
                var inventar = tam.GetInventar(inventarId);
                var geraet = tam.GetGeraetAndVersteckenTrue(inventar.geraet_id);
                //inventar.InBetrieb && inventar.benutzer_id != null &&
                if (inventar.inv_status_id != 250 &&
                    geraet != null && AppSettingModel.TamCustomers.Select(s => s.Id).Contains((int)inventar.bereich_id) &&
                    !AppSettingModel.TamExcludedModelCategories.Contains((int)geraet.typ_id) &&
                    !AppSettingModel.TamExcludedSoftwareModels.Contains((int)geraet.id) &&
                    !AppSettingModel.TamExcludedHardwareModels.Contains((int)geraet.id))
                {
                    var inMsg = ImportEvent(inventar);
                    if (inMsg != null)
                    {
                        // set state to handled for all currently seen events of this inventar
                        events.ForEach(evt => evt.status = 1);
                        tam.SaveChanges();
                    }

                    return inMsg;
                }
                
                events.ForEach(evt => evt.status = 2);
                tam.SaveChanges();
                
                return null;
            }
            catch (Exception e)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: {e.Message}");
                return null;
            }
        }

        public IncomingMsg ImportEvent(tamInventar inventar)
        {
            var inMsgObj = IncomingMsg.Convert(inventar);
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                var customer = ctx.CustomerBy(CustomerName.Tam);
                var inMsg = new IncomingMsg() { Customer = customer }.SetObject(inMsgObj);
                ctx.IncomingMsgs.Add(inMsg);
                ctx.SaveChanges();
                Log.Info($"imported: {inventar} to {inMsg}");
                return inMsg;
            }
        }
    }

    public class TriggerEventCleanup : Processor
    {
        public override void Process()
        {
            using (var tam = new TamCtx())
            {
                var iter = 0;
                var oldEvts = GetEvents(tam);
                while (oldEvts.Count > 0 && iter < 100)
                {
                    iter++;
                    tam.Ctx.tamInventarTriggerevents.RemoveRange(oldEvts);
                    tam.SaveChanges();
                    Log.Info($"removed {oldEvts.Count} events.");
                    oldEvts = GetEvents(tam);
                }
            }
        }

        public List<tamInventarTriggerevent> GetEvents(TamCtx tam, int max = 1000)
        {
            DateTime tooOld = DateTime.Now.AddDays(-30);
            return tam.Ctx.tamInventarTriggerevents
                .Where(evt => evt.status != null && evt.status > 0 && evt.timestamp < tooOld)
                .Take(max)
                .ToList();
        }
    }
}
