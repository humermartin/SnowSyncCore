using System;
using Newtonsoft.Json;
using System.ComponentModel;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("proc_rec_slip")]
    public class ReceivingSlipModel
    {
        [JsonProperty("purchase_order")]
        public string PurchaseOrderSysId { get; set; }

        [JsonProperty("received")]
        public DateTime? Received { get; set; }

        [JsonProperty("u_delivery_receipt_number")]
        public string DeliveryReceiptNumber { get; set; }

        [JsonProperty("u_delivery_receipt_serial_number")]
        public string DeliveryReceiptSerialNumber { get; set; }

    }
}
