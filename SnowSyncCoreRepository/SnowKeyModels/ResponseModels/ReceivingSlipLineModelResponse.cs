using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class ReceivingSlipLineModelResponse
    {

        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("purchase_line")]
        public SnowReference PurchaseLine { get; set; }

        [JsonProperty("receiving_slip")]
        public SnowReference ReceivingSlip { get; set; }

        [JsonProperty("requested_for")]
        public SnowReference RequestedFor { get; set; }

        [JsonProperty("quantity")]
        public int? Quantity { get; set; }

        [JsonProperty("received")]
        public DateTime? Received { get; set; }

        [JsonProperty("cost")]
        public string Cost { get; set; }

        [JsonProperty("received_by")]
        public SnowReference ReceivedBy { get; set; }

        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }
        
        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }
        
        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }

        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }
        
        [JsonProperty("sys_mod_count")]
        public int? SysModCount { get; set; }
        
        [JsonProperty("sys_id")]
        public string SysId { get; set; }
       
    }
}
