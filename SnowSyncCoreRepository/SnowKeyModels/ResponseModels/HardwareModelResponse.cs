using Newtonsoft.Json;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class HardwareModelResponse : BaseProductModel
    {

        [JsonProperty("cmdb_ci_class")]
        public string CmdbCiClass { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("useful_life")]
        public int? UsefulLife { get; set; }

    }
}
