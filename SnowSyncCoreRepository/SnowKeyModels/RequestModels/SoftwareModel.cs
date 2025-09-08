using Newtonsoft.Json;
using System.ComponentModel;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("cmdb_software_product_model")]
    public class SoftwareModel
    {
        [JsonProperty("acquisition_method")]
        public string AcquisitionMethod { get; set; }

        [JsonProperty("asset_tracking_strategy")]
        public string AssetTrackingStrategy { get; set; }

        [JsonProperty("asset_tracking_unit")]
        public string AssetTrackingUnitSysId { get; set; }

        [JsonProperty("barcode")]
        public string Barcode { get; set; }

        [JsonProperty("bundle")]
        public bool Bundle { get; set; }

        [JsonProperty("certified")]
        public bool Certified { get; set; }

        [JsonProperty("comments")]
        public string Comments { get; set; }

        [JsonProperty("cost")]
        public string Cost { get; set; }

        [JsonProperty("cmdb_model_category")]
        public string CmdbModelCategoryList { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("depreciation")]
        public string Depreciation { get; set; }

        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [JsonProperty("expenditure_type")]
        public string ExpenditureType { get; set; }

        [JsonProperty("flow_rate")]
        public string FlowRate { get; set; }

        [JsonProperty("full_name")]
        public string FullName { get; set; }

        [JsonProperty("main_component")]
        public string MainComponent { get; set; }

        [JsonProperty("manufacturer")]
        public string ManufacturerSysId { get; set; }

        [JsonProperty("model_number")]
        public string ModelNumber { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("owner")]
        public string Owner { get; set; }

        [JsonProperty("picture")]
        public string Picture { get; set; }

        [JsonProperty("power_consumption")]
        public string PowerConsumption { get; set; }

        [JsonProperty("product_catalog_item")]
        public string ProductCatalogItem { get; set; }

        [JsonProperty("rack_units")]
        public string RackUnits { get; set; }

        [JsonProperty("salvage_value")]
        public string SalvageValue { get; set; }
        
        [JsonProperty("short_description")]
        public string ShortDescription { get; set; }

        [JsonProperty("sla")]
        public string Sla { get; set; }

        [JsonProperty("sound_power")]
        public string SoundPower { get; set; }

        [JsonProperty("sys_class_name")]
        public string SysClassName { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("weight")]
        public string Weight { get; set; }

        [JsonProperty("review_version")]
        public string ReviewVersion { get; set; }

        [JsonProperty("minor_version")]
        public string MinorVersion { get; set; }

        [JsonProperty("next_version")]
        public string NextVersion { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("version")]
        public string Version { get; set; }

        [JsonProperty("end_of_life_date")]
        public string EndOfLifeDate { get; set; }

        [JsonProperty("cmdb_ci_class")]
        public string CmdbCiClass { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("inference")]
        public string Inference { get; set; }

        [JsonProperty("edition")]
        public string Edition { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("max_users")]
        public string MaxUsers { get; set; }

        [JsonProperty("max_sockets")]
        public string MaxSockets { get; set; }

        [JsonProperty("rights")]
        public string Rights { get; set; }
        
        [JsonProperty("track")]
        public string Track { get; set; }

        [JsonProperty("build_version")]
        public string BuildVersion { get; set; }

        [JsonProperty("license_type")]
        public string LicenseTypeSysId { get; set; }

        [JsonProperty("ga_release_date")]
        public string GaReleaseDate { get; set; }

        [JsonProperty("serial_number")]
        public string SerialNumber { get; set; }

        [JsonProperty("single")]
        public string Single { get; set; }

        [JsonProperty("activation_status")]
        public string ActivationStatus { get; set; }

        [JsonProperty("major_version")]
        public string MajorVersion { get; set; }

        [JsonProperty("min_users")]
        public string MinUsers { get; set; }

        [JsonProperty("application_model")]
        public string ApplicationModel { get; set; }

        [JsonProperty("software_category")]
        public string SoftwareCategory { get; set; }
        
    }
}
