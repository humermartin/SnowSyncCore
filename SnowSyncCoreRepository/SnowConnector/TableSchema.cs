using Newtonsoft.Json;

namespace SnowSyncCoreRepository.SnowConnector
{
    public class TableSchema
    {
        [JsonProperty("result")]
        public SnowColumn[] TableColumns { get; set; }
    }
}
