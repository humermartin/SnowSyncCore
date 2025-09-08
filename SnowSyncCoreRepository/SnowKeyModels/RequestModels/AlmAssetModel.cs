using System;
using Newtonsoft.Json;
using System.ComponentModel;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("alm_asset")]
    public class AlmAssetModel
    {
        [JsonProperty("acquisition_method")]
        public string AcquisitionMethod { get; set; }

        [JsonProperty("active_to")]
        public bool ActiveTransferOrder { get; set; }

        [JsonProperty("assigned")]
        public DateTime? AssignedDate { get; set; }

        [JsonProperty("assigned_to")]
        public string AssignedToSysId { get; set; }

        [JsonProperty("asset_tag")]
        public string AssetTag { get; set; }

        [JsonProperty("asset_function")]
        public string AssetFunction { get; set; }

        [JsonProperty("u_asset_source")]
        public string AssetSource { get; set; }

        [JsonProperty("u_classification_reason")]
        public string ClassificationReason { get; set; }
        
        [JsonProperty("beneficiary")]
        public string BeneficiarySysId { get; set; }

        [JsonProperty("checked_in")]
        public DateTime? CheckedIn { get; set; }

        [JsonProperty("checked_out")]
        public string CheckedOut { get; set; }

        [JsonProperty("comments")]
        public string Comments { get; set; }

        [JsonProperty("company")]
        public string CompanySysId { get; set; }

        [JsonProperty("cost")]
        public string Cost { get; set; }

        [JsonProperty("cost_center")]
        public string CostCenterSysId { get; set; }

        [JsonProperty("department")]
        public string DepartmentSysId { get; set; }

        [JsonProperty("depreciated_amount")]
        public string DepreciatedAmount { get; set; }
        
        [JsonProperty("depreciation")]
        public string DepreciationSysId { get; set; }

        [JsonProperty("depreciation_date")]
        public DateTime? DepreciationEffectiveDate { get; set; }

        [JsonProperty("delivery_date")]
        public DateTime? DeliveryDate { get; set; }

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

        [JsonProperty("u_investment_relevant")]
        public bool InvestmentRelevant { get; set; }

        [JsonProperty("u_hostname")]
        public string HostName { get; set; }

        [JsonProperty("u_inventory_state")]
        public string InventoryState { get; set; }

        [JsonProperty("u_inventory_confirmed_by")]
        public string InventoryConfirmedBy { get; set; }

        [JsonProperty("u_inventory_last_confirmed")]
        public DateTime? InventoryDate { get; set; }
        
        [JsonProperty("install_date")]
        public string InstallDate { get; set; }

        [JsonProperty("install_status")]
        public int? InstallStatus { get; set; }

        [JsonProperty("invoice_number")]
        public string InvoiceNumber { get; set; }
        
        [JsonProperty("justification")]
        public string Justification { get; set; }

        [JsonProperty("lease_id")]
        public string LeaseId { get; set; }

        [JsonProperty("location")]
        public string LocationSysId { get; set; }
        
        [JsonProperty("managed_by")]
        public string ManagedBySysId { get; set; }

        [JsonProperty("model")]
        public string ModelSysId { get; set; }

        [JsonProperty("model_category")]
        public string ModelCategorySysId { get; set; }

        [JsonProperty("old_status")]
        public string OldStatus { get; set; }

        [JsonProperty("old_substatus")]
        public string OldSubstatus { get; set; }

        [JsonProperty("order_date")]
        public string OrderDate { get; set; }

        [JsonProperty("owned_by")]
        public string OwnedBySysId { get; set; }

        [JsonProperty("parent")]
        public string ParentSysId { get; set; }

        [JsonProperty("po_number")]
        public string PoNumber { get; set; }

        [JsonProperty("pre_allocated")]
        public string PreAllocated { get; set; }

        [JsonProperty("purchase_date")]
        public string PurchaseDate { get; set; }

        [JsonProperty("purchase_line")]
        public string PurchaseLineSysId { get; set; }

        [JsonProperty("receiving_line")]
        public string ReceivingLineSysId { get; set; }

        [JsonProperty("quantity")]
        public int? Quantity { get; set; }

        [JsonProperty("request_line")]
        public string RequestLineSysId { get; set; }

        [JsonProperty("resale_price")]
        public string ResalePrice { get; set; }

        [JsonProperty("reserved_for")]
        public string ReservedForSysId { get; set; }

        [JsonProperty("residual_date")]
        public string ResidualDate { get; set; }
        
        [JsonProperty("retired")]
        public string Retired { get; set; }

        [JsonProperty("retirement_date")]
        public string RetirementDate { get; set; }

        [JsonProperty("salvage_value")]
        public string SalvageValue { get; set; }

        [JsonProperty("serial_number")]
        public string SerialNumber { get; set; }

        [JsonProperty("skip_sync")]
        public string SkipSync { get; set; }

        [JsonProperty("stockroom")]
        public string StockroomSysId { get; set; }

        [JsonProperty("substatus")]
        public string Substatus { get; set; }

        [JsonProperty("support_group")]
        public string SupportGroupSysId { get; set; }

        [JsonProperty("supported_by")]
        public string SupportedBySysId { get; set; }

        [JsonProperty("sys_class_name")]
        public string SysClassName { get; set; }

        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }

        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }

        [JsonProperty("sys_domain")]
        public string SysDomainSysId { get; set; }

        [JsonProperty("sys_domain_path")]
        public string SysDomainPath { get; set; }

        [JsonProperty("u_manufacturer_model")]
        public string ManufacturerModelSysId { get; set; }

        [JsonProperty("u_assigned_manually")]
        public DateTime? AssignedManually { get; set; }

        [JsonProperty("u_mobiles_category")]
        public string MobilesCategory { get; set; }
        
        [JsonProperty("vendor")]
        public string VendorSysId { get; set; }

        [JsonProperty("warranty_expiration")]
        public string WarrantyExpiration { get; set; }

        [JsonProperty("work_notes")]
        public string WorkNotes { get; set; }
        
    }
}
