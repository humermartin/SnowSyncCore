using Newtonsoft.Json;

namespace SnowSyncCoreRepository.SnowExternalKeyStore
{
    public class ExternalKeyStoreModel
    {
        [JsonProperty("SysId")]
        public string SysId { get; set; }

        [JsonProperty("ExternalDv")]
        public string ExternalDv { get; set; }

        [JsonProperty("ExternalKey")]
        public string ExternalKey { get; set; }

        [JsonProperty("ExternalCompanyKey")]
        public string ExternalCompanyKey { get; set; }

        [JsonProperty("ExternalSource")]
        public string ExternalSource { get; set; }

        [JsonProperty("InternalDv")]
        public string InternalDv { get; set; }

        [JsonProperty("Number")]
        public string Number { get; set; }

        [JsonProperty("CreatedBy")]
        public string CreatedBy { get; set; }

        [JsonProperty("NewEksRecordCreated")]
        public bool NewEksRecordCreated { get; set; }

        [JsonProperty("CreatedAt")]
        public string CreatedAt { get; set; }

        [JsonProperty("TargetRecord")]
        public string TargetRecord { get; set; }

        [JsonProperty("TargetRecordSysId")]
        public string TargetRecordSysId { get; set; }

        [JsonProperty("TargetTable")]
        public string TargetTable { get; set; }

        [JsonProperty("ServiceNowObjectFound")]
        public bool ServiceNowObjectFound { get; set; }

        [JsonProperty("KeyStoreObjectFound")]
        public bool KeyStoreObjectFound { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

    }
}
