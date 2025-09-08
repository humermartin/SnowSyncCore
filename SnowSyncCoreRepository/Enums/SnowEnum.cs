using System.ComponentModel;

namespace SnowSyncCoreRepository.Enums
{
    public enum SnowEnum
    {
        [Description("SysUser")]
        sys_user,

        [Description("Location")]
        cmn_location,

        [Description("CostCenter")]
        cmn_cost_center,

        [Description("AlmAsset")]
        alm_asset,

        [Description("HardwareModel")]
        cmdb_hardware_product_model,

        [Description("SoftwareModel")]
        cmdb_software_product_model,

        [Description("ModelCategory")]
        cmdb_model_category,

        
    }

}
