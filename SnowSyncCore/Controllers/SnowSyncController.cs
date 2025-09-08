using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Net;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SnowSyncCore.Authentication;
using SnowSyncCoreRepository;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCore.Controllers
{
    [WebApiAuthorization]
    [Route("api/[controller]")]
    [ApiController]
    public class SnowSyncController : ControllerBase
    {
        /// <summary>
        /// Post customer jObject
        /// </summary>
        /// <param name="jObject"></param>
        /// <returns></returns>
        [AcceptVerbs("POST")]
        [Route("PostObject")]
        public IActionResult PostObject(JObject jObject)
        {
            return Ok(jObject);
        }

        
    }
}


