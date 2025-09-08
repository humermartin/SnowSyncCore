using Newtonsoft.Json;
using SnowSyncCoreRepository.SnowExternalKeyStore;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class SnowRootObject<T>
    {
        [JsonProperty("result")]
        public T SnowTable { get; set; }

        public ExternalKeyStoreModel ExternalKeyStoreModel { get; set; }
    }
}
