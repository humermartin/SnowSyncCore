using System.ComponentModel;
using Newtonsoft.Json;

namespace SnowSyncCoreRepository.SnowKeyModels.UpdateModels
{
    [DisplayName("sys_user")]
    public class SysUserUpdateModel
    {
        [JsonProperty("cost_center")]
        public string CostCenterSysId { get; set; }

        [JsonProperty("location")]
        public string LocationSysId { get; set; }

    }
}
