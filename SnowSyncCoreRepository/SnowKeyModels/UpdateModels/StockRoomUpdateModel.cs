using Newtonsoft.Json;
using System.ComponentModel;

namespace SnowSyncCoreRepository.SnowKeyModels.UpdateModels
{
    [DisplayName("alm_stockroom")]
    public class StockRoomUpdateModel
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("location")]
        public string LocationSysId { get; set; }
    }
}
