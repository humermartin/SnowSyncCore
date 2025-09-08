using System.Collections.Generic;
using Newtonsoft.Json;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class CoreCompanyModelResponse
    {
      
        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("notes")]
        public string Notes { get; set; }

        [JsonProperty("stock_symbol")]
        public string StockSymbol { get; set; }

        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }

        [JsonProperty("u_kums")]
        public string Kums { get; set; }

        [JsonProperty("u_phone_2")]
        public string Phone2 { get; set; }

        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }

        [JsonProperty("fiscal_year")]
        public string FiscalYear { get; set; }

        [JsonProperty("sso_source")]
        public string SsoSource { get; set; }

        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }

        [JsonProperty("contact")]
        public string Contact { get; set; }

        [JsonProperty("u_active")]
        public bool Active { get; set; }
        
        [JsonProperty("u_billing_address")]
        public SnowReference BillingAddress { get; set; }

        [JsonProperty("u_contract_capable")]
        public string ContractCapable { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("u_account_manager")]
        public SnowReference AccountManager { get; set; }

        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("fax_phone")]
        public string FaxPhone { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("name")]
        public string Name{ get; set; }
        
        [JsonProperty("primary")]
        public bool Primary { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("u_email")]
        public string Email { get; set; }

        [JsonProperty("u_service_manager")]
        public SnowReference ServiceManager { get; set; }
        
        [JsonProperty("sys_id")]
        public string SysId { get; set; }
        
        [JsonProperty("street")]
        public string Street { get; set; }
        
        [JsonProperty("u_status")]
        public string Status { get; set; }
        
        [JsonProperty("u_mobile_phone")]
        public string MobilePhone { get; set; }

        [JsonProperty("sys_mod_count")]
        public string SysModCount { get; set; }
        
        [JsonProperty("customer")]
        public bool Customer { get; set; }
    }

    public class CoreCompanyResponse
    {
        [JsonProperty("result")]
        public List<CoreCompanyModelResponse> CoreCompanyModel { get; set; }
    }
}
