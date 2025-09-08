using Newtonsoft.Json;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class AlmAssetModelResponse
    {
        
        [JsonProperty("assigned")]
        public string Assigned { get; set; }

        [JsonProperty("assigned_to")]
        public SnowReference AssignedTo { get; set; }
        
        [JsonProperty("asset_tag")]
        public string AssetTag { get; set; }

        
        [JsonProperty("beneficiary")]
        public SnowReference Beneficiary { get; set; }

        [JsonProperty("checked_in")]
        public string CheckedIn { get; set; }

        [JsonProperty("checked_out")]
        public string CheckedOut { get; set; }

        [JsonProperty("ci")]
        public SnowReference Ci { get; set; }

        [JsonProperty("comments")]
        public string Comments { get; set; }

        [JsonProperty("company")]
        public SnowReference Company { get; set; }

        [JsonProperty("cost")]
        public string Cost { get; set; }

        [JsonProperty("cost_center")]
        public SnowReference CostCenter { get; set; }

        [JsonProperty("department")]
        public SnowReference Department { get; set; }

        [JsonProperty("depreciation")]
        public SnowReference Depreciation { get; set; }
        
        [JsonProperty("depreciation_date")]
        public string DepreciationDate { get; set; }
        
        [JsonProperty("delivery_date")]
        public string DeliveryDate { get; set; }

        [JsonProperty("depreciated_amount")]
        public string DepreciatedAmount { get; set; }

        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [JsonProperty("disposal_reason")]
        public string DisposalReason { get; set; }

        [JsonProperty("due")]
        public string Due { get; set; }

        [JsonProperty("due_in")]
        public string DueIn { get; set; }

        [JsonProperty("expenditure_type")]
        public string ExpenditureType { get; set; }

        [JsonProperty("gl_account")]
        public string GlAccount { get; set; }

        [JsonProperty("install_date")]
        public string InstallDate { get; set; }
        
        [JsonProperty("invoice_number")]
        public string InvoiceNumber { get; set; }

        [JsonProperty("install_status")]
        public int? InstallStatus { get; set; }

        [JsonProperty("justification")]
        public string Justification { get; set; }

        [JsonProperty("location")]
        public SnowReference Location { get; set; }

        [JsonProperty("lease_id")]
        public string LeaseId { get; set; }

        [JsonProperty("managed_by")]
        public SnowReference ManagedBy { get; set; }

        [JsonProperty("model")]
        public SnowReference Model { get; set; }

        [JsonProperty("model_category")]
        public SnowReference ModelCategory { get; set; }

        [JsonProperty("old_status")]
        public string OldStatus { get; set; }

        [JsonProperty("old_substatus")]
        public string OldSubstatus { get; set; }

        [JsonProperty("order_date")]
        public string OrderDate { get; set; }

        [JsonProperty("owned_by")]
        public SnowReference OwnedBy { get; set; }

        [JsonProperty("parent")]
        public SnowReference Parent { get; set; }

        [JsonProperty("po_number")]
        public string PoNumber { get; set; }

        [JsonProperty("pre_allocated")]
        public string PreAllocated { get; set; }

        [JsonProperty("purchase_date")]
        public string PurchaseDate { get; set; }
        
        [JsonProperty("purchase_line")]
        public SnowReference PurchaseLine { get; set; }
        
        [JsonProperty("quantity")]
        public int? Quantity { get; set; }

        [JsonProperty("receiving_line")]
        public SnowReference ReceivingLine { get; set; }
        
        [JsonProperty("reserved_for")]
        public SnowReference ReservedFor { get; set; }

        [JsonProperty("residual_date")]
        public string ResidualDate { get; set; }

        [JsonProperty("resale_price")]
        public string ResalePrice { get; set; }

        [JsonProperty("retired")]
        public string Retired { get; set; }

        [JsonProperty("retirement_date")]
        public string RetirementDate { get; set; }
        
        [JsonProperty("residual")]
        public string Residual { get; set; }

        [JsonProperty("request_line")]
        public SnowReference RequestLine { get; set; }

        [JsonProperty("salvage_value")]
        public string SalvageValue { get; set; }

        [JsonProperty("serial_number")]
        public string SerialNumber { get; set; }

        [JsonProperty("sys_tags")]
        public string SysTags { get; set; }

        [JsonProperty("support_group")]
        public SnowReference SupportGroup { get; set; }

        [JsonProperty("skip_sync")]
        public string SkipSync { get; set; }

        [JsonProperty("stockroom")]
        public SnowReference Stockroom { get; set; }

        [JsonProperty("substatus")]
        public string Substatus { get; set; }

        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }
        
        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }
        
        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }

        [JsonProperty("sys_domain_path")]
        public string SysDomainPath { get; set; }

        [JsonProperty("sys_domain")]
        public SnowReference SysDomain { get; set; }

        [JsonProperty("sys_mod_count")]
        public int? SysModCount { get; set; }

        [JsonProperty("sys_class_name")]
        public string SysClassName { get; set; }

        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }
        
        [JsonProperty("sys_id")]
        public string SysId { get; set; }
        
        [JsonProperty("supported_by")]
        public SnowReference SupportedBy { get; set; }

        [JsonProperty("vendor")]
        public SnowReference Vendor { get; set; }

        [JsonProperty("warranty_expiration")]
        public string WarrantyExpiration { get; set; }

        [JsonProperty("work_notes")]
        public string WorkNotes { get; set; }
        
    }
}
