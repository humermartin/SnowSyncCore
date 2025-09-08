using System;
using Newtonsoft.Json;
using System.ComponentModel;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("cmn_cost_center")]
    public class CostCenter 
    {
        [JsonProperty("u_company")]
        public string CompanySysId { get; set; }

        [JsonProperty("manager")]
        public string ManagerSysId { get; set; }

        [JsonProperty("account_number")]
        public string AccountNumber { get; set; }

        [JsonProperty("u_accountingarea")]
        public string AccountingArea { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("u_active")]
        public bool Active { get; set; }

        [JsonProperty("valid_from")]
        public DateTime? ValidFrom { get; set; }

        [JsonProperty("valid_to")]
        public DateTime? ValidTo{ get; set; }
    }
}
