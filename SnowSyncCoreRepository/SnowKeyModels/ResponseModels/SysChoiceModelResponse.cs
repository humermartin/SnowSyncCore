using System.Collections.Generic;
using Newtonsoft.Json;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class SysChoiceModelResponse
    {
        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("dependent_value")]
        public string DependentValue { get; set; }

        [JsonProperty("sys_mod_count")]
        public string SysModCount { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("label")]
        public string Label { get; set; }

        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }

        [JsonProperty("sys_domain_path")]
        public string SysDomainPath { get; set; }

        [JsonProperty("sys_tags")]
        public string SysTags { get; set; }

        [JsonProperty("u_company")]
        public string Company { get; set; }

        [JsonProperty("sequence")]
        public string Sequence { get; set; }

        [JsonProperty("inactive")]
        public string Inactive { get; set; }

        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }

        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }

        [JsonProperty("hint")]
        public string Hint { get; set; }

        [JsonProperty("sys_domain")]
        public SnowReference SysDomain { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }

        [JsonProperty("element")]
        public string Element { get; set; }

    }

    public class SysChoiceResponse
    {
        [JsonProperty("result")]
        public List<SysChoiceModelResponse> InstallStatusModel { get; set; }
    }
}
