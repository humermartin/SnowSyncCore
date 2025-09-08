using Newtonsoft.Json;
using System.ComponentModel;

namespace SnowSyncCoreRepository.SnowKeyModels.UpdateModels
{
    [DisplayName("cmn_cost_center")]
    public class CostCenterUpdateModel 
    {
        [JsonProperty("manager")]
        public string ManagerSysId { get; set; }

    }
}
