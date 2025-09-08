using Newtonsoft.Json;

namespace SnowSyncCoreRepository.SnowConnector
{
    public partial class SnowTable
    {
        [JsonProperty("name")]
        public string Name { get; set; }

    }
}
