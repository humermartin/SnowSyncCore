using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Modes;
using SnowSyncCore.Authentication;
using SnowSyncCore.Models;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Models;

namespace SnowSyncCore.Controllers
{
    public class HomeController : Controller
    {
        private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(HomeController));

        public IActionResult Index()
        {
            Log.Info("Starting Action Index from Home Controller");
            return View();
        }

        
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        
    }
}
