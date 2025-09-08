using System;
using Newtonsoft.Json;
using System.ComponentModel;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("proc_po")]
    public class PurchaseOrderModel
    {
        [JsonProperty("assigned_to")]
        public SnowReference AssignedTo { get; set; }

        [JsonProperty("bill_to")]
        public SnowReference BillTo { get; set; }

        [JsonProperty("purchase_order_number")]
        public string PurchaseOrderNumber { get; set; }

        [JsonProperty("due_by")]
        public DateTime? DueBy { get; set; }

        [JsonProperty("vendor")]
        public SnowReference Vendor { get; set; }

        [JsonProperty("ship_to")]
        public SnowReference ShipTo{ get; set; }

        [JsonProperty("short_description")]
        public string ShortDescription { get; set; }

        [JsonProperty("shipping")]
        public string Shipping { get; set; }

        [JsonProperty("terms")]
        public string Terms { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("budget_number")]
        public string BudgetNumber { get; set; }

        [JsonProperty("vendor_acount")]
        public string VendorAccount { get; set; }
    }
}
