namespace SnowSyncCoreRepository.Models
{
    public class CustomerMasterDataUpdate
    {
        /// <summary>
        /// Gets or sets the customer id
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the user update allowed flag
        /// </summary>
        public bool UserUpdateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the user create allowed falg
        /// </summary>
        public bool UserCreateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the location update allowed flag
        /// </summary>
        public bool LocationUpdateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the location create allowed flag
        /// </summary>
        public bool LocationCreateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the cost center update allowed flag
        /// </summary>
        public bool CostCenterUpdateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the costcenter create allowed flag
        /// </summary>
        public bool CostCenterCreateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the product category update allowed flag
        /// </summary>
        public bool ProductCategoryUpdateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the product category create allowed flag
        /// </summary>
        public bool ProductCategoryCreateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the product model update allowed flag
        /// </summary>
        public bool ProductModelUpdateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the product model create allowed flag
        /// </summary>
        public bool ProductModelCreateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the stockroom update allowed flag
        /// </summary>
        public bool StockRoomUpdateAllowed { get; set; }

        /// <summary>
        /// Get or sets the stockroom create allowed flag
        /// </summary>
        public bool StockRoomCreateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the asset update allowed flag
        /// </summary>
        public bool AssetUpdateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the asset create allowed flag
        /// </summary>
        public bool AssetCreateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the manufacterer update allowed flag
        /// </summary>
        public bool ManufactererUpdateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the manufacterer create allowed flag
        /// </summary>
        public bool ManufactererCreateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the purchase order create allowed flag
        /// </summary>
        public bool PurchaseOrderCreateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the purchase order line item update allowed flag
        /// </summary>
        public bool PurchaseOrderLineItemUpdateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the purchase order line item create allowed flag
        /// </summary>
        public bool PurchaseOrderLineItemCreateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the purchase order update allowed flag
        /// </summary>
        public bool PurchaseOrderUpdateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the receiving slip create allowed flag
        /// </summary>
        public bool ReceivingSlipCreateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the receiving slip update allowed flag
        /// </summary>
        public bool ReceivingSlipUpdateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the receiving slip line create allowed flag
        /// </summary>
        public bool ReceivingSlipLineCreateAllowed { get; set; }

        /// <summary>
        /// Gets or sets the receiving slip line update allowed flag
        /// </summary>
        public bool ReceivingSlipLineUpdateAllowed { get; set; }
    }
}
