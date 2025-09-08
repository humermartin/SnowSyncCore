using System.ComponentModel;

namespace SnowSyncCoreRepository.Enums
{
    public enum ExternalKeyStoreSourceEnum
    {
        [Description("A1 TAM Bereich")]
        A1_TAM_Bereich,

        [Description("A1 TAM User")]
        A1_TAM_User,

        [Description("A1 TAM InventarUser Failed")]
        A1_TAM_InventarUserFailed,

        [Description("A1 CD Person")]
        A1_CD_Person,

        [Description("A1 TAM Location")]
        A1_TAM_Location,

        [Description("A1 LKMS")]
        A1_LKMS,

        [Description("A1 TAM CostCenter")]
        A1_TAM_CostCenter,

        [Description("A1 CD Costcenter")]
        A1_CD_CostCenter,

        [Description("A1 TAM Hardware")]
        A1_TAM_Hardware,

        [Description("A1 TAM Software")]
        A1_TAM_Software,

        [Description("A1 TAM ProductType")]
        A1_TAM_ProductType,
        
        [Description("A1 TAM Asset")]
        A1_TAM_Asset,

        [Description("A1 TAM Stockroom")]
        A1_TAM_Stockroom,

        [Description("NotUsed")]
        KeyStoreNotUsed,

        [Description("A1 TAM Mobile Category")]
        A1_TAM_Mobile_Category,

        [Description("SAP Materialnummer")]
        SAP_Materialnummer,

        [Description("A1 CD OrgUnit")]
        A1_CD_OrgUnit
    }

}
