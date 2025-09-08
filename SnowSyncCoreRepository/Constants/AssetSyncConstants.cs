using System.Data.Entity.Infrastructure.Design;

namespace SnowSyncCoreRepository.Constants
{
    public static class AssetSyncConstants
    {
        public const string MissingUserMasterData = "Missing User MasterData in Service-Now";

        public const string MissingCostCenterMasterData = "Missing CostCenter MasterData in Service-Now";

        public const string MissingLocationMasterData = "Missing Location MasterData in Service-Now";

        public const string MissingModelCategoryMasterData = "Missing ModelCategory MasterData in Service-Now";

        public const string MissingHardwareModelMasterData = "Missing HardwareModel MasterData in Service-Now";

        public const string MissingSoftwareModelMasterData = "Missing SoftwareModel MasterData in Service-Now";

        public const string MissingStockRoomMasterData = "Missing StockRoom MasterData in Service-Now";

        public const string FailedImportAsset = "Failed to import Asset";

        public const int TamDefaultStandort = 9340;

        public const string CountryCodeAustria = "0d38b7111b121100763d91eebc0713f1";
        public static int WebClientTimeout {get; set; }

        //Interface Monitoring
        public const string MonitoringAppName = "TAM AssetSync";

        public const string MonitoringInbound = "Inbound";

        public const string MonitoringOutbound = "Outbound";

        public const string MonitoringRestMessageType = "REST";

        //AppSetting properties
        public const string AppWebClientTimeout = "WebClientTimeout";

        public const string AppItsmNotification = "ItsmNotification";

        public const string AppNotificationByType = "NotificationByType";

        public const string AppSnowInstances = "SnowInstances";

        public const string AppTamClients = "TamClients";

        public const string AppCrudTamMasterData = "CrudTamMasterData";

        public const string AppTamExcludedHardwareModels = "TamExcludedHardwareModels";

        public const string AppTamExcludedSoftwareModels = "TamExcludedSoftwareModels";

        public const string AppTamExcludedModelCategories = "TamExcludedModelCategories";

        public const string AppInterfaceMonitoring = "InterfaceMonitoring";
    }
}
