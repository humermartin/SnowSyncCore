using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class PurchaseOrderModelResponse
    {

        [JsonProperty("number")]
        public string Number { get; set; }
        
        [JsonProperty("purchase_order_number")]
        public string PurchaseOrderNumber { get; set; }

        [JsonProperty("received")]
        public string Received { get; set; }

        [JsonProperty("ship_to ")]
        public SnowReference ShipTo { get; set; }
        
        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }
        
        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }
        
        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }

        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }

        [JsonProperty("sys_domain")]
        public SnowReference SysDomain { get; set; }

        [JsonProperty("sys_mod_count")]
        public int? SysModCount { get; set; }
        
        [JsonProperty("sys_id")]
        public string SysId { get; set; }
        
        [JsonProperty("vendor")]
        public SnowReference Vendor { get; set; }
        
    }
}
