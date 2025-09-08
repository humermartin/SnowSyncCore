using Newtonsoft.Json;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class SoftwareModelResponse : BaseProductModel
    {
        [JsonProperty("review_version")]
        public string ReviewVersion { get; set; }
        
        [JsonProperty("minor_version")]
        public string MinorVersion { get; set; }

        [JsonProperty("next_version")]
        public SnowReference NextVersion { get; set; }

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

        [JsonProperty("is_option")]
        public bool? IsOption { get; set; }
        
        [JsonProperty("track")]
        public bool? Track { get; set; }
        
        [JsonProperty("build_version")]
        public string BuildVersion { get; set; }

        [JsonProperty("license_type")]
        public SnowReference LicenseType { get; set; }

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
        public SnowReference ApplicationModel { get; set; }

        [JsonProperty("software_category")]
        public string SoftwareCategory { get; set; }

    }
}
