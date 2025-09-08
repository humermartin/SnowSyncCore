using Newtonsoft.Json;

namespace SnowSyncCoreRepository.SnowConnector
{
    public class TableList
    {
        [JsonProperty("result")]
        public SnowTable[] SnowTables { get; set; }
    }
}
