using SnowSyncCoreRepository.SnowConnector;
using System.ComponentModel;
using Newtonsoft.Json;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("cmdb_model_category")]
    public class ModelCategory
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("asset_class")]
        public string AssetClass { get; set; }

        [JsonProperty("sys_mod_count")]
        public string SysModCount { get; set; }

        [JsonProperty("allow_pre_allocation")]
        public string AllowPreAllocation { get; set; }

        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }

        [JsonProperty("sys_tags")]
        public string SysTags { get; set; }

        [JsonProperty("parent_cateogry")]
        public string ParentCateogry { get; set; }

        [JsonProperty("picture")]
        public string Picture { get; set; }
        
        [JsonProperty("enforce_verification")]
        public string EnforceVerification { get; set; }

        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }

        [JsonProperty("allow_in_bundle")]
        public string AllowInBundle { get; set; }

        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }

        [JsonProperty("sys_domain")]
        public SnowReference SysDomain { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("product_model_class")]
        public string ProductModelClass { get; set; }

        [JsonProperty("allow_as_master")]
        public string AllowAsMaster { get; set; }

        [JsonProperty("bundle")]
        public string Bundle { get; set; }

        [JsonProperty("cmdb_ci_class")]
        public string CmdbCiClass { get; set; }

        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }
        
    }
}
