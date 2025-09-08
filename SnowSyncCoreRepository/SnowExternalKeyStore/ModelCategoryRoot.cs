using Newtonsoft.Json;
using System.Collections.Generic;
using SnowSyncCoreRepository.SnowKeyModels.ResponseModels;

namespace SnowSyncCoreRepository.SnowExternalKeyStore
{
    public class ModelCategoryRoot
    {
        [JsonProperty("result")]
        public List<ModelCategoryResponse> ModelCategoryResponse { get; set; }
    }
}
