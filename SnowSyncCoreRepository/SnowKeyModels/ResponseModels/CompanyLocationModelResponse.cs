using Newtonsoft.Json;
using System.Collections.Generic;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class CompanyLocationModelResponse
    {
        [JsonProperty("u_company")]
        public SnowReference Company { get; set; }

        [JsonProperty("u_location")]
        public SnowReference Location { get; set; }
        
        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }
        
        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }

        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }
    }

    public class CompanyLocationResponse
    {
        [JsonProperty("result")]
        public List<CompanyLocationModelResponse> CompanyLocationModel { get; set; }
    }
}
