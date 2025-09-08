using Newtonsoft.Json;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class BaseProductModel
    {
        [JsonProperty("acquisition_method")]
        public string AcquisitionMethod { get; set; }

        [JsonProperty("asset_tracking_strategy")]
        public string AssetTrackingStrategy { get; set; }

        [JsonProperty("asset_tracking_unit")]
        public Reference AssetTrackingUnit { get; set; }

        [JsonProperty("barcode")]
        public string Barcode { get; set; }

        [JsonProperty("bundle")]
        public bool? Bundle { get; set; }
        
        [JsonProperty("certified")]
        public bool? Certified { get; set; }

        [JsonProperty("comments")]
        public string Comments { get; set; }

        [JsonProperty("cost")]
        public string Cost { get; set; }

        [JsonProperty("cmdb_model_category")]
        public string CmdbModelCategory { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("depreciation")]
        public SnowReference Depreciation { get; set; }

        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [JsonProperty("expenditure_type")]
        public string ExpenditureType { get; set; }

        [JsonProperty("flow_rate")]
        public int? FlowRate { get; set; }

        [JsonProperty("full_name")]
        public string FullName { get; set; }

        [JsonProperty("main_component")]
        public SnowReference MainComponent { get; set; }

        [JsonProperty("manufacturer")]
        public SnowReference Manufacturer { get; set; }

        [JsonProperty("model_number")]
        public string ModelNumber { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("owner")]
        public SnowReference Owner { get; set; }

        [JsonProperty("picture")]
        public string Picture { get; set; }

        [JsonProperty("power_consumption")]
        public int? PowerConsumption { get; set; }

        [JsonProperty("product_catalog_item")]
        public SnowReference ProductCatalogItem { get; set; }

        [JsonProperty("rack_units")]
        public string RackUnits { get; set; }

        [JsonProperty("salvage_value")]
        public string SalvageValue { get; set; }

        [JsonProperty("sys_mod_count")]
        public int? SysModCount { get; set; }
        
        [JsonProperty("sys_tags")]
        public string SysTags { get; set; }
        
        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }
        
        [JsonProperty("short_description")]
        public string ShortDescription { get; set; }

        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }

        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }

        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }

        [JsonProperty("sys_domain")]
        public Reference SysDomain { get; set; }

        [JsonProperty("sla")]
        public string Sla { get; set; }

        [JsonProperty("sound_power")]
        public int? SoundPower { get; set; }

        [JsonProperty("sys_id")]
        public string SysId { get; set; }
        
        [JsonProperty("sys_class_name")]
        public string SysClassName { get; set; }

        [JsonProperty("sys_domain_path")]
        public string SysDomainPath { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
        
        [JsonProperty("weight")]
        public int? Weight { get; set; }

    }
}
