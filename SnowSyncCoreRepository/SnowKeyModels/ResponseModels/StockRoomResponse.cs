using Newtonsoft.Json;
using System.ComponentModel;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    [DisplayName("alm_stockroom")]
    public class StockRoomResponse
    {
        [JsonProperty("assignment_group")]
        public string AssignmentGroup { get; set; }

        [JsonProperty("manager")]
        public SnowReference Manager { get; set; }

        [JsonProperty("external")]
        public bool External { get; set; }

        [JsonProperty("location")]
        public SnowReference Location { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("sys_domain")]
        public SnowReference SysDomain { get; set; }

        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }

        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }

        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }
        
        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }

    }
}
