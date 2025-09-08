using Newtonsoft.Json;
using System.ComponentModel;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("cmdb_hardware_product_model")]
    public class HardwareModel
    {
        [JsonProperty("short_description")]
        public string ShortDescription { get; set; }

        [JsonProperty("flow_rate")]
        public string FlowRate { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("sys_class_name")]
        public string SysClassName { get; set; }

        [JsonProperty("manufacturer")]
        public string ManufacturerSysId { get; set; }

        [JsonProperty("company")]
        public string CompanySysId { get; set; }

        [JsonProperty("sound_power")]
        public string SoundPower { get; set; }
        
        [JsonProperty("certified")]
        public string Certified { get; set; }

        [JsonProperty("model_number")]
        public string ModelNumber { get; set; }

        [JsonProperty("barcode")]
        public string Barcode { get; set; }

        [JsonProperty("bundle")]
        public string Bundle { get; set; }

        [JsonProperty("expenditure_type")]
        public string ExpenditureType { get; set; }

        [JsonProperty("depreciation")]
        public string Depreciation { get; set; }

        [JsonProperty("owner")]
        public string Owner { get; set; }

        [JsonProperty("comments")]
        public string Comments { get; set; }

        [JsonProperty("cost")]
        public string Cost { get; set; }

        [JsonProperty("acquisition_method")]
        public string AcquisitionMethod { get; set; }

        [JsonProperty("power_consumption")]
        public string PowerConsumption { get; set; }

        [JsonProperty("useful_life")]
        public string UsefulLife { get; set; }

        [JsonProperty("sla")]
        public string Sla { get; set; }

        [JsonProperty("weight")]
        public string Weight { get; set; }

        [JsonProperty("cmdb_model_category")]
        public string CmdbModelCategoryList { get; set; }

        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [JsonProperty("asset_tracking_strategy")]
        public string AssetTrackingStrategy { get; set; }

        [JsonProperty("picture")]
        public string Picture { get; set; }

        [JsonProperty("asset_tracking_unit")]
        public string AssetTrackingUnitSysId { get; set; }

        [JsonProperty("main_component")]
        public string MainComponent { get; set; }

        [JsonProperty("full_name")]
        public string FullName { get; set; }

        [JsonProperty("rack_units")]
        public string RackUnits { get; set; }

        [JsonProperty("product_catalog_item")]
        public string ProductCatalogItem { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("cmdb_ci_class")]
        public string CmdbCiClass { get; set; }

        [JsonProperty("salvage_value")]
        public string SalvageValue { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
        
    }
}
