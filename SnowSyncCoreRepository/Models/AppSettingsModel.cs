using Newtonsoft.Json;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.NotificationHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using log4net;
using SnowSyncCoreRepository.Constants;
using SnowSyncCoreRepository.Tam;

namespace SnowSyncCoreRepository.Models
{
    public class AppSettingsModel
    {
        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);
        
        /// <summary>
        /// Gets or sets the notification settings
        /// </summary>
        public NotificationSettings NotificationSettings { get; set; }

        /// <summary>
        /// Gets or sets the notification by type settings
        /// </summary>
        public NotificationByType NotificationByTypeSettings { get; set; }

        /// <summary>
        /// Gets or sets the snowinstances
        /// </summary>
        public SnowInstances SnowInstances { get; set; }

        /// <summary>
        /// Gets or sets the tam bereichIds which are relevant for import 
        /// </summary>
        public List<TamCustomer> TamCustomers { get; set; }

        /// <summary>
        /// Gets or sets the customer masterdatea update settings
        /// </summary>
        public CustomerMasterDataUpdate CustomerMasterDataUpdate { get; set; }

        /// <summary>
        /// Gets or sets the tam exluded geraet_types for import
        /// </summary>
        public List<int> TamExcludedModelCategories { get; set; }

        /// <summary>
        /// Gets or sets the tam excluded software geraet for import
        /// </summary>
        public List<int> TamExcludedSoftwareModels { get; set; }

        /// <summary>
        /// Gets or sets the tam excluded hardware geraet for import
        /// </summary>
        public List<int> TamExcludedHardwareModels { get; set; }

        /// <summary>
        /// Gets or sets the WebClientTimeout value
        /// </summary>
        public int WebClientTimeout { get; set; }

        /// <summary>
        /// Gets or sets the interfaceMonitoring value
        /// </summary>
        public bool InterfaceMonitoring { get; set; }

        public AppSettingsModel GetAppSettingsModel()
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                var appSettings = ctx.AppSettings.ToList();
                if (appSettings.Any())
                {
                    //Notification
                    var notificationSettings = appSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppItsmNotification);
                    if (notificationSettings != null)
                    {
                        NotificationSettings = JsonConvert.DeserializeObject<NotificationSettings>(notificationSettings.Value);
                        NotificationSettings.SmtpPassword = SnowConnector.Utils.Decryptdata(NotificationSettings.SmtpPassword);
                    }

                    //NotificationByType
                    var notificationByTypeSettings = appSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppNotificationByType);
                    if (notificationByTypeSettings != null)
                    {
                        NotificationByTypeSettings = JsonConvert.DeserializeObject<NotificationByType>(notificationByTypeSettings.Value);
                    }

                    //SnowInstances
                    var snowInstances = appSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppSnowInstances);
                    if (snowInstances != null)
                    {
                        SnowInstances = JsonConvert.DeserializeObject<SnowInstances>(snowInstances.Value);
                    }

                    //TamClients
                    var tamClients = appSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppTamClients);
                    if (tamClients != null)
                    {
                        var tamCustomerIds = !string.IsNullOrWhiteSpace(tamClients.Value) ? tamClients.Value.Split(',').Select(int.Parse).ToList() : new List<int>();
                        TamCustomers = new TamModel(0).GetTamCustomerByIds(tamCustomerIds).OrderBy(s => s.Name).ToList();
                    }

                    //TamExcludedModelCategories
                    var tamExcludedModelCategories = appSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppTamExcludedModelCategories);
                    if (tamExcludedModelCategories != null)
                    {
                        TamExcludedModelCategories = !string.IsNullOrWhiteSpace(tamExcludedModelCategories.Value) ? tamExcludedModelCategories.Value.Split(',').Select(int.Parse).ToList() : new List<int>();
                    }

                    //TamExcludedSoftwareModels
                    var tamExcludedSoftwareModels = appSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppTamExcludedSoftwareModels);
                    if (tamExcludedSoftwareModels != null)
                    {
                        TamExcludedSoftwareModels = !string.IsNullOrWhiteSpace(tamExcludedSoftwareModels.Value) ? tamExcludedSoftwareModels.Value.Split(',').Select(int.Parse).ToList() : new List<int>();
                    }

                    //TamExcludedHardwareModels
                    var tamExcludedHardwareModels = appSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppTamExcludedHardwareModels);
                    if (tamExcludedHardwareModels != null)
                    {
                        TamExcludedHardwareModels = !string.IsNullOrWhiteSpace(tamExcludedHardwareModels.Value) ? tamExcludedHardwareModels.Value.Split(',').Select(int.Parse).ToList() : new List<int>();
                    }

                    //WebClientTimeout
                    var webClientTimeout = appSettings.FirstOrDefault(a => a.Key == "WebClientTimeout");
                    if (webClientTimeout != null)
                    {
                        WebClientTimeout = !string.IsNullOrWhiteSpace(webClientTimeout.Value) ? int.Parse(webClientTimeout.Value) : 200000;
                    }

                    //InterfaceMonitoring
                    var interfaceMonitoring = appSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppInterfaceMonitoring);
                    if (interfaceMonitoring?.Value != null)
                    {
                        InterfaceMonitoring = bool.Parse(interfaceMonitoring.Value);
                    }

                    
                }
            }

            return this;
        }
        /// <summary>
        /// Update application settings
        /// </summary>
        /// <param name="model"></param>
        public void UpdateAppSettings(AppSettingsModel model)
        {
            try
            {
                using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                {
                    bool modified = false;

                    //Snow Instances
                    if (model.SnowInstances != null)
                    {
                        var snowInstances = ctx.AppSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppSnowInstances);
                        if (snowInstances != null)
                        {
                            SnowInstances serSnowInstances = JsonConvert.DeserializeObject<SnowInstances>(snowInstances?.Value);
                            serSnowInstances.SnowInstanceA1Prod = model.SnowInstances.SnowInstanceA1Prod;
                            serSnowInstances.SnowInstanceA1Int = model.SnowInstances.SnowInstanceA1Int;
                            serSnowInstances.SnowInstanceA1Kit = model.SnowInstances.SnowInstanceA1Kit;

                            var serializedSnowInstances = JsonConvert.SerializeObject(serSnowInstances);
                            snowInstances.Value = serializedSnowInstances;
                            modified = true;
                        }
                    }

                    //Interface Monitoring
                    var interfaceMonitoring = ctx.AppSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppInterfaceMonitoring);
                    if (interfaceMonitoring != null)
                    {
                        interfaceMonitoring.Value = model.InterfaceMonitoring.ToString();
                        modified = true;
                    }
                    
                    //TamClients
                    if (model.TamCustomers != null)
                    {
                        var tamClients = ctx.AppSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppTamClients);
                        if (tamClients != null)
                        {
                            tamClients.Value = string.Join(",", model.TamCustomers.Select(s => s.Id).ToArray());
                            modified = true;
                        }

                    }

                    //Customer MasterData Update Settings
                    if (model.CustomerMasterDataUpdate != null)
                    {
                        if (model.CustomerMasterDataUpdate.CustomerId > 0)
                        {
                            var customerMasterDataUpdate = ctx.AppSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppCrudTamMasterData);
                            if (customerMasterDataUpdate != null)
                            {
                                List<CustomerMasterDataUpdate> lstCustomerUpdateAllowed = JsonConvert.DeserializeObject<List<CustomerMasterDataUpdate>>(customerMasterDataUpdate?.Value);

                                CustomerMasterDataUpdate foundSelCustomer = lstCustomerUpdateAllowed.FirstOrDefault(c => c.CustomerId == model.CustomerMasterDataUpdate.CustomerId);

                                if (foundSelCustomer != null)
                                {
                                    //update
                                    foundSelCustomer.UserUpdateAllowed = model.CustomerMasterDataUpdate.UserUpdateAllowed;
                                    foundSelCustomer.UserCreateAllowed = model.CustomerMasterDataUpdate.UserCreateAllowed;
                                    foundSelCustomer.ManufactererUpdateAllowed = model.CustomerMasterDataUpdate.ManufactererUpdateAllowed;
                                    foundSelCustomer.ManufactererCreateAllowed = model.CustomerMasterDataUpdate.ManufactererCreateAllowed;
                                    foundSelCustomer.LocationUpdateAllowed = model.CustomerMasterDataUpdate.LocationUpdateAllowed;
                                    foundSelCustomer.LocationCreateAllowed = model.CustomerMasterDataUpdate.LocationCreateAllowed;
                                    foundSelCustomer.CostCenterUpdateAllowed = model.CustomerMasterDataUpdate.CostCenterUpdateAllowed;
                                    foundSelCustomer.CostCenterCreateAllowed = model.CustomerMasterDataUpdate.CostCenterCreateAllowed;
                                    foundSelCustomer.ProductModelUpdateAllowed = model.CustomerMasterDataUpdate.ProductModelUpdateAllowed;
                                    foundSelCustomer.ProductModelCreateAllowed = model.CustomerMasterDataUpdate.ProductModelCreateAllowed;
                                    foundSelCustomer.ProductCategoryUpdateAllowed = model.CustomerMasterDataUpdate.ProductCategoryUpdateAllowed;
                                    foundSelCustomer.ProductCategoryCreateAllowed = model.CustomerMasterDataUpdate.ProductCategoryCreateAllowed;
                                    foundSelCustomer.StockRoomUpdateAllowed = model.CustomerMasterDataUpdate.StockRoomUpdateAllowed;
                                    foundSelCustomer.StockRoomCreateAllowed = model.CustomerMasterDataUpdate.StockRoomCreateAllowed;
                                    foundSelCustomer.AssetUpdateAllowed = model.CustomerMasterDataUpdate.AssetUpdateAllowed;
                                    foundSelCustomer.AssetCreateAllowed = model.CustomerMasterDataUpdate.AssetCreateAllowed;
                                    foundSelCustomer.PurchaseOrderUpdateAllowed = model.CustomerMasterDataUpdate.PurchaseOrderUpdateAllowed;
                                    foundSelCustomer.PurchaseOrderCreateAllowed = model.CustomerMasterDataUpdate.PurchaseOrderCreateAllowed;
                                    foundSelCustomer.PurchaseOrderLineItemUpdateAllowed = model.CustomerMasterDataUpdate.PurchaseOrderLineItemUpdateAllowed;
                                    foundSelCustomer.PurchaseOrderLineItemCreateAllowed = model.CustomerMasterDataUpdate.PurchaseOrderLineItemCreateAllowed;
                                    foundSelCustomer.ReceivingSlipCreateAllowed = model.CustomerMasterDataUpdate.ReceivingSlipCreateAllowed;
                                    foundSelCustomer.ReceivingSlipUpdateAllowed = model.CustomerMasterDataUpdate.ReceivingSlipUpdateAllowed;
                                    foundSelCustomer.ReceivingSlipLineCreateAllowed = model.CustomerMasterDataUpdate.ReceivingSlipLineCreateAllowed;
                                    foundSelCustomer.ReceivingSlipLineUpdateAllowed = model.CustomerMasterDataUpdate.ReceivingSlipLineUpdateAllowed;
                                }
                                else
                                {
                                    //add
                                    CustomerMasterDataUpdate addCustomerUpdateAllowed = new CustomerMasterDataUpdate();
                                    addCustomerUpdateAllowed.CustomerId = model.CustomerMasterDataUpdate.CustomerId;
                                    addCustomerUpdateAllowed.UserUpdateAllowed = model.CustomerMasterDataUpdate.UserUpdateAllowed;
                                    addCustomerUpdateAllowed.UserCreateAllowed = model.CustomerMasterDataUpdate.UserCreateAllowed;
                                    addCustomerUpdateAllowed.ManufactererUpdateAllowed = model.CustomerMasterDataUpdate.ManufactererUpdateAllowed;
                                    addCustomerUpdateAllowed.ManufactererCreateAllowed = model.CustomerMasterDataUpdate.ManufactererCreateAllowed;
                                    addCustomerUpdateAllowed.LocationUpdateAllowed = model.CustomerMasterDataUpdate.LocationUpdateAllowed;
                                    addCustomerUpdateAllowed.LocationCreateAllowed = model.CustomerMasterDataUpdate.LocationCreateAllowed;
                                    addCustomerUpdateAllowed.CostCenterUpdateAllowed = model.CustomerMasterDataUpdate.CostCenterUpdateAllowed;
                                    addCustomerUpdateAllowed.CostCenterCreateAllowed = model.CustomerMasterDataUpdate.CostCenterCreateAllowed;
                                    addCustomerUpdateAllowed.ProductModelUpdateAllowed = model.CustomerMasterDataUpdate.ProductModelUpdateAllowed;
                                    addCustomerUpdateAllowed.ProductModelCreateAllowed = model.CustomerMasterDataUpdate.ProductModelCreateAllowed;
                                    addCustomerUpdateAllowed.ProductCategoryUpdateAllowed = model.CustomerMasterDataUpdate.ProductCategoryUpdateAllowed;
                                    addCustomerUpdateAllowed.ProductCategoryCreateAllowed = model.CustomerMasterDataUpdate.ProductCategoryCreateAllowed;
                                    addCustomerUpdateAllowed.StockRoomUpdateAllowed = model.CustomerMasterDataUpdate.StockRoomUpdateAllowed;
                                    addCustomerUpdateAllowed.StockRoomCreateAllowed = model.CustomerMasterDataUpdate.StockRoomCreateAllowed;
                                    addCustomerUpdateAllowed.AssetUpdateAllowed = model.CustomerMasterDataUpdate.AssetUpdateAllowed;
                                    addCustomerUpdateAllowed.AssetCreateAllowed = model.CustomerMasterDataUpdate.AssetCreateAllowed;
                                    addCustomerUpdateAllowed.PurchaseOrderCreateAllowed = model.CustomerMasterDataUpdate.PurchaseOrderCreateAllowed;
                                    addCustomerUpdateAllowed.PurchaseOrderUpdateAllowed = model.CustomerMasterDataUpdate.PurchaseOrderUpdateAllowed;
                                    addCustomerUpdateAllowed.PurchaseOrderLineItemCreateAllowed = model.CustomerMasterDataUpdate.PurchaseOrderLineItemCreateAllowed;
                                    addCustomerUpdateAllowed.PurchaseOrderLineItemUpdateAllowed = model.CustomerMasterDataUpdate.PurchaseOrderLineItemUpdateAllowed;
                                    addCustomerUpdateAllowed.ReceivingSlipCreateAllowed = model.CustomerMasterDataUpdate.ReceivingSlipCreateAllowed;
                                    addCustomerUpdateAllowed.ReceivingSlipUpdateAllowed = model.CustomerMasterDataUpdate.ReceivingSlipUpdateAllowed;
                                    addCustomerUpdateAllowed.ReceivingSlipLineCreateAllowed = model.CustomerMasterDataUpdate.ReceivingSlipLineCreateAllowed;
                                    addCustomerUpdateAllowed.ReceivingSlipLineUpdateAllowed = model.CustomerMasterDataUpdate.ReceivingSlipLineUpdateAllowed;

                                    lstCustomerUpdateAllowed.Add(addCustomerUpdateAllowed);

                                }

                                var serializedJsonCustUpdate = JsonConvert.SerializeObject(lstCustomerUpdateAllowed);

                                customerMasterDataUpdate.Value = serializedJsonCustUpdate;
                                modified = true;
                            }
                        }
                    }

                    //Tam ModelCategories
                    if (model.TamExcludedModelCategories != null)
                    {
                        var tamExcludedModelCategories = ctx.AppSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppTamExcludedModelCategories);
                        if (tamExcludedModelCategories != null)
                        {
                            tamExcludedModelCategories.Value = string.Join(",", model.TamExcludedModelCategories.ToArray());
                            modified = true;
                        }

                    }

                    //Tam SoftwareModels
                    if (model.TamExcludedSoftwareModels != null)
                    {
                        var tamExcludedSoftwareModels = ctx.AppSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppTamExcludedSoftwareModels);
                        if (tamExcludedSoftwareModels != null)
                        {
                            tamExcludedSoftwareModels.Value = string.Join(",", model.TamExcludedSoftwareModels.ToArray());
                            modified = true;
                        }

                    }

                    //Tam HardwareModels
                    if (model.TamExcludedHardwareModels != null)
                    {
                        var tamExcludedHardwareModels = ctx.AppSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppTamExcludedHardwareModels);
                        if (tamExcludedHardwareModels != null)
                        {
                            tamExcludedHardwareModels.Value = string.Join(",", model.TamExcludedHardwareModels.ToArray());
                            modified = true;
                        }

                    }

                    if (modified)
                    {
                        ctx.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: {ex.Message}");
                throw;
            }
            
        }

        /// <summary>
        /// Get specific customer masterdata settings
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        public CustomerMasterDataUpdate GetCustomerMasterDataSettings(int customerId)
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                var customerMasterDataUpdate = ctx.AppSettings.FirstOrDefault(a => a.Key == AssetSyncConstants.AppCrudTamMasterData);
                if (customerMasterDataUpdate != null)
                {
                    List<CustomerMasterDataUpdate> lstCustomerUpdateAllowed = JsonConvert.DeserializeObject<List<CustomerMasterDataUpdate>>(customerMasterDataUpdate?.Value);

                    CustomerMasterDataUpdate foundSelCustomer = lstCustomerUpdateAllowed.FirstOrDefault(c => c.CustomerId == customerId);

                    return foundSelCustomer;
                }
            }

            return null;
        }
    }
}
