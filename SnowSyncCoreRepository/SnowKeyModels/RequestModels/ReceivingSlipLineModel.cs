using System;
using Newtonsoft.Json;
using System.ComponentModel;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("proc_rec_slip_item")]
    public class ReceivingSlipLineModel
    {
        [JsonProperty("number")]
        public string Number { get; set; }

        [JsonProperty("purchase_line")]
        public string PurchaseLineSysId { get; set; }

        [JsonProperty("receiving_slip")]
        public string ReceivingSlipSysId { get; set; }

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
    }
}
