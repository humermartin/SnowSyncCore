using Newtonsoft.Json;
using System.ComponentModel;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("alm_stockroom")]
    public class StockRoom 
    {
        [JsonProperty("assignment_group")]
        public string AssignmentGroup { get; set; }

        [JsonProperty("manager")]
        public string ManagerSysId { get; set; }

        [JsonProperty("external")]
        public bool  External{ get; set; }

        [JsonProperty("location")]
        public string LocationSysId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

    }
}
