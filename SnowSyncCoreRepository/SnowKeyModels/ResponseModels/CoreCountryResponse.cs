using System.Collections.Generic;
using Newtonsoft.Json;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class CoreCountryModelResponse
    {
        [JsonProperty("iso3166_3")]
        public string Iso31663 { get; set; }

        [JsonProperty("sys_mod_count")]
        public string SysModCount { get; set; }

        [JsonProperty("active")]
        public bool Active { get; set; }

        [JsonProperty("iso3166_2")]
        public string Iso31662 { get; set; }

        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }

        [JsonProperty("un_numeric")]
        public string UnNumeric { get; set; }

        [JsonProperty("sys_tags")]
        public string SysTags { get; set; }

        [JsonProperty("population")]
        public string Population { get; set; }

        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }

        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("iana")]
        public string Iana { get; set; }
        
        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }

        [JsonProperty("order")]
        public string Order { get; set; }
    }

    public class CoreCountryResponse
    {
        [JsonProperty("result")]
        public List<CoreCountryModelResponse> CoreCountryModel { get; set; }
    }
}
