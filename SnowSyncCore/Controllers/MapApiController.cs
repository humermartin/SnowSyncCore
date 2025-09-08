using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using log4net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SnowSyncCoreRepository.Data.Models;
using SnowSyncCoreRepository.Models;

namespace SnowSyncCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MapApiController : ControllerBase
    {
        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);
        
        /// <summary>
        /// Save mapped configuration
        /// </summary>
        /// <param name="mappedObject"></param>
        /// <returns></returns>
        [AcceptVerbs("POST")]
        [Route("PostMappingConfiguration")]
        public JsonResult PostMappingConfiguration(MappedObject mappedObject)
        {

            MapConfigurationModel model = new MapConfigurationModel();
            var messages = model.ValidateMappedObject(mappedObject);

            if (!messages.Any())
            {
                model.AddMappingConfiguration(mappedObject);
                return new JsonResult(messages);
            }
            
            return new JsonResult(null);
            
        }

        /// <summary>
        /// Save mapped configuration
        /// </summary>
        /// <param name="mappedObject"></param>
        /// <returns></returns>
        [AcceptVerbs("POST")]
        [Route("ConfigConstellationExists")]
        public JsonResult ConfigConstellationExists(MappedObject mappedObject)
        {
            MapConfigurationModel model = new MapConfigurationModel();

            MappingConfigurations mappingConfig = model.LoadMappingConfiguration(mappedObject.Customer, mappedObject.SnowTable, mappedObject.CustomerTable);

            MappedObject mapObject = JsonConvert.DeserializeObject<MappedObject>(mappingConfig.Configuration);

            List<MessageModel> mModel = new List<MessageModel>();
            MessageModel m = new MessageModel();
            m.Message = "Test";
            mModel.Add(m);

            return new JsonResult(mModel);
        }
    }
}
