using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.AspNetCore.Authorization;
using SnowSyncCore.ViewModels.AssetSync;
using SnowSyncCoreRepository;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.Tam;

namespace SnowSyncCore.Controllers
{
    public class AssetSyncController : Controller
    {
        public IActionResult Overview()
        {
            return View();
        }

        public IActionResult Tam(AssetSyncViewModel model)
        {
            model ??= new AssetSyncViewModel();

            return View(model);
        }

        /// <summary>
        /// Get message queue
        /// </summary>
        /// <returns></returns>
        public JsonResult GetIncomingProcesses()
        {
            //List<IncomingProcessModel> IncomingMessageList = new List<IncomingProcessModel>();
            //int IncomingMessageCount = 0;

            //using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            //{
            //    var incomingMsg = ctx.IncomingMsgs.Include(c => c.Customer).OrderByDescending(d => d.CreateTime).ToList();
            //    IncomingMessageCount = incomingMsg.Count;

            //    foreach (var incMsg in incomingMsg)
            //    {
            //        IncomingProcessModel model = new IncomingProcessModel
            //        {
            //            JsonMessage = incMsg.JsonMessage,
            //            ClassName = incMsg.ClassName,
            //            ProcessingMessage = incMsg.ProcessingMessage,
            //            Status = incMsg.Status,
            //            Customer = incMsg.Customer.Name,
            //            Created = incMsg.CreateTime
            //        };


            //        IncomingMessageList.Add(model);
            //    }

            //}

            //return Json(new { IncomingMessageList, IncomingMessageCount });
            return null;
        }

        /// <summary>
        /// Update import tab settings
        /// </summary>
        /// <param name="model"></param>
        [Authorize(Roles = "Administrator")]
        public IActionResult UpdateTamImport(AssetSyncViewModel model)
        {
            if (model == null)
            {
                return NotFound();
            }

            int tamId = int.Parse(model.TamInventarId);
            AssetSyncProcessor assetSyncProcessor = new AssetSyncProcessor();

            assetSyncProcessor.ExecuteTamAssetImport(tamId, new IncomingMsg() { Id = tamId}, new TamCtx("TAMAccessEntitiesPROD"));

            model.Message = $"Successfully imported TAM Inventar {model.TamInventarId} to Service NOW instance PROD. Check log for more details.";

            return RedirectToAction("Tam", "AssetSync", model);
            
        }

    }
}
