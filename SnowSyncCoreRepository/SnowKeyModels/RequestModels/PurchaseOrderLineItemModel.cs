using System;
using Newtonsoft.Json;
using System.ComponentModel;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("proc_po_item")]
    public class PurchaseOrderLineItemModel
    {
        [JsonProperty("purchase_order")]
        public string PurchaseOrder { get; set; }

        [JsonProperty("model")]
        public SnowReference Model { get; set; }

        
    }
}
