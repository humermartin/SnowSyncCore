using System.Collections;
using SnowSyncCoreRepository.Interfaces;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SnowSyncCoreRepository.Models
{
    /// <summary>
    /// class REST query response
    /// </summary>
    public class RestQueryResponse : RestResponse, IRestQueryResponse
    {
        /// <summary>
        /// Gets or sets the collection result value
        /// </summary>
        [JsonProperty("result")]
        public List<object> Result { get; set; }

        /// <summary>
        /// constructor
        /// </summary>
        public RestQueryResponse()
        {
            this.Result = new List<object>();
        }
    }
}
