using log4net;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Enums;
using SnowSyncCoreRepository.ExceptionHandler;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.NotificationHelper;
using SnowSyncCoreRepository.SnowConnector;
using SnowSyncCoreRepository.SnowExternalKeyStore;
using SnowSyncCoreRepository.SnowKeyModels.RequestModels;
using SnowSyncCoreRepository.SnowKeyModels.ResponseModels;
using SnowSyncCoreRepository.Tam;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using SnowSyncCoreRepository.Constants;
using SnowSyncCoreRepository.SnowKeyModels.UpdateModels;
using TamAccess;
using EnumHelper = SnowSyncCoreRepository.Enums.EnumHelper;

[assembly: log4net.Config.XmlConfigurator(ConfigFile = "log4net.config", Watch = true)]
namespace SnowSyncCoreRepository
{
    public class AssetSyncProcessor
    {
        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);
        
        /// <summary>
        /// Gets or sets the SnowRestQueries
        /// </summary>
        protected SnowRestQueries SnowRestQueries { get; set; }

        /// <summary>
        /// Gets or sets the SnowGlideRecord
        /// </summary>
        protected SnowGlideRecord SnowGlideRecord { get; set; }

        /// <summary>
        /// Gets or sets the TamMapper
        /// </summary>
        protected TamMapper TamMapper { get; set; }

        /// <summary>
        /// Gets or sets the Notification Handler
        /// </summary>
        protected NotificationHandler NotificationHandler { get; set; }

        /// <summary>
        /// Gets or sets the customer masterdata update flag
        /// </summary>
        protected CustomerMasterDataUpdate CustomMasterUpdateAllowed { get; set; }

        /// <summary>
        /// Gets ir sets the MonitoringResponse object
        /// </summary>
        protected InterfaceMonitoringResponse MonitoringResponse { get; set; }

        /// <summary>
        /// Gets or sets the Asset repsonse
        /// </summary>
        protected  AlmAssetModelResponse AssetResponse { get; set; }

        /// <summary>
        /// Gets or sets the PurchaseOrder repsonse
        /// </summary>
        protected PurchaseOrderModelResponse PurchaseOrderResponse { get; set; }

        /// <summary>
        /// Gets or sets the PurchaseOrderLineItem repsonse
        /// </summary>
        protected PurchaseOrderLineItemModelResponse PurchaseOrderLineItemResponse { get; set; }

        /// <summary>
        /// Gets or sets the Receiving Slip repsonse
        /// </summary>
        protected ReceivingSlipResponse ReceivingSlipResponse { get; set; }

        /// <summary>
        /// Gets or sets the Receiving Slip Line repsonse
        /// </summary>
        protected ReceivingSlipLineModelResponse ReceivingSlipLineResponse { get; set; }

        /// <summary>
        /// run tam asset import
        /// </summary>
        /// <param name="inventarId"></param>
        /// <param name="tamCtx"></param>
        public virtual void ExecuteTamAssetImport(int inventarId, IncomingMsg incomingMsg, TamCtx tamCtx = null)
        {
           
            TamModel tamModel = new TamModel(inventarId, tamCtx);
            if (tamModel.Inventar != null)
            {
                ExecuteTamAssetImport(tamModel, incomingMsg);
            }
            else
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: Cannot start Tam Import for InventarId: {inventarId}. Inventar not found in TAM");
            }
            
        }

        /// <summary>
        /// execute tam asset
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="incomingMsg"></param>
        public virtual void ExecuteTamAssetImport(TamModel tamModel, IncomingMsg incomingMsg)
        {
            AppSettingsModel appSettingsModel = new AppSettingsModel().GetAppSettingsModel();
            //List<string> snowInstances = appSettingsModel.SnowInstances.GetActiveInstances;
            List<string> snowInstances = new List<string>{"a1prod"};
            //run through all instances - a1prod must always the last
            foreach (var snowInstance in snowInstances)
            {
                try
                {
                    string interfaceMirroring = appSettingsModel.InterfaceMonitoring ? "On" : "Off";
                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: ---------- Start Tam Import for InventarId: {tamModel.Inventar.id}. Timeout value is set to: {TimeSpan.FromMilliseconds(appSettingsModel.WebClientTimeout).TotalSeconds} seconds. Interface-Mirroring is :{interfaceMirroring} ----------");

                    NotificationHandler = new NotificationHandler();
                    CustomMasterUpdateAllowed = appSettingsModel.GetCustomerMasterDataSettings(tamModel.Inventar.bereich_id ?? 0);

                    AssetSyncConstants.WebClientTimeout = appSettingsModel.WebClientTimeout;
                    Data.Models.InstanceSettings instanzSettings;
                    SnowApiClient snowApiClient;
                    AssetResponse = null;
                    PurchaseOrderResponse = null;
                    PurchaseOrderLineItemResponse = null;
                    ReceivingSlipResponse = null;
                    ReceivingSlipLineResponse = null;

                    using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                    {
                        instanzSettings = ctx.InstanceSettings.FirstOrDefault(i => i.InstanzName == snowInstance);
                        if (instanzSettings == null)
                        {
                            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: Could not get Service-Now instance.");
                            return;
                        }
                        
                        snowApiClient = new SnowApiClient(instanzSettings);
                        SnowRestQueries = new SnowRestQueries(instanzSettings, snowApiClient);
                        SnowGlideRecord = new SnowGlideRecord(instanzSettings, snowApiClient, SnowRestQueries);
                        TamMapper = new TamMapper(instanzSettings, SnowRestQueries);
                        
                    }

                    //only for test
                    CustomMasterUpdateAllowed ??= new CustomerMasterDataUpdate();
                    CustomMasterUpdateAllowed.UserCreateAllowed = true;
                    CustomMasterUpdateAllowed.UserUpdateAllowed = true;
                    CustomMasterUpdateAllowed.ProductModelCreateAllowed = true;
                    CustomMasterUpdateAllowed.ProductModelUpdateAllowed = true;
                    CustomMasterUpdateAllowed.AssetUpdateAllowed = true;
                    CustomMasterUpdateAllowed.AssetCreateAllowed = true;

                    //Step 1: update inventar user-costcenter responsible. we do not create a costcenter responsible
                    var invSysUserResponse = GetCostCenterResponsible<SysUserModelResponse>(tamModel, tamModel.GetBenutzerKostenstelle?.verantwortlich_id, incomingMsg);

                    //Step 2: create or update inventar-user costcenter.
                    var invUserCc = CreateOrUpdateCostCenter<CostCenterResponse>(tamModel, tamModel.GetBenutzerKostenstelle, invSysUserResponse, incomingMsg);

                    //Step 3: create or update inventar-user location.
                    var invUserLoc = CreateOrUpdateLocation<LocationResponse>(tamModel, tamModel.GetBenutzerStandort, incomingMsg);

                    //Step 4: create or update inventar-user.
                    var invUser = CreateOrUpdateUser<SysUserModelResponse>(TamMapper, tamModel, tamModel.GetBenutzer, invUserCc, invUserLoc, incomingMsg);

                    //Step 5: create or update inventar-location.
                    var invLoc = CreateOrUpdateLocation<LocationResponse>(tamModel, tamModel.GetInventarStandort, incomingMsg);

                    //Step 6: update inventar costcenter responsible. we do not create a costcenter responsible
                    var invCcResponse = GetCostCenterResponsible<SysUserModelResponse>(tamModel, tamModel.GetInventarKostenstelle?.verantwortlich_id, incomingMsg);

                    //Step 7: create or update inventar-costcenter.
                    var invCc = CreateOrUpdateCostCenter<CostCenterResponse>(tamModel, tamModel.GetInventarKostenstelle, invCcResponse, incomingMsg);

                    //Step 8: create or update product-category.
                    var prodCat = CreateOrUpdateProductCategory<ModelCategoryResponse>(tamModel, incomingMsg);

                    //Step 9: create or update product-model.
                    var geraetGruppe = GetGeraetGruppe(tamModel);
                    if (geraetGruppe.Equals("hardware"))
                    {
                        var hardwareModel = CreateOrUpdateProductModel<HardwareModelResponse>(tamModel, tamModel.Inventar.geraet_id, prodCat, incomingMsg);

                        //create or update asset
                        SnowRootObject<AlmAssetModelResponse> assetResponse = CreateOrUpdateAsset<AlmAssetModelResponse, SnowRootObject<HardwareModelResponse>>(tamModel, tamModel.Inventar.id, tamModel.Inventar.bereich_id, hardwareModel, prodCat, invCc, invLoc, invUser, incomingMsg);
                        if (assetResponse?.SnowTable != null)
                        {
                            AssetResponse = assetResponse.SnowTable;
                        }
                    }
                    else if (geraetGruppe.Equals("software"))
                    {
                        var softwareModel = CreateOrUpdateProductModel<SoftwareModelResponse>(tamModel, tamModel.Inventar.geraet_id, prodCat, incomingMsg);

                        //create or update asset
                        SnowRootObject<AlmAssetModelResponse> assetResponse = CreateOrUpdateAsset<AlmAssetModelResponse, SnowRootObject<SoftwareModelResponse>>(tamModel, tamModel.Inventar.id, tamModel.Inventar.bereich_id, softwareModel, prodCat, invCc, invLoc, invUser, incomingMsg);
                        AssetResponse = assetResponse?.SnowTable;
                        
                    }

                    //Step 10: create or update Purchase Order - proc_po
                    if (AssetResponse != null) 
                    {
                        Log.Info($"{MethodBase.GetCurrentMethod().Name}. Step 10: Create or Update Purchase Order from Asset: {AssetResponse.AssetTag}");

                        //create or update purchase order
                        SnowRootObject<PurchaseOrderModelResponse> purchaseOrderResponse = CreateOrUpdatePurchaseOrder<PurchaseOrderModelResponse, SnowRootObject<PurchaseOrderModel>>(tamModel, tamModel.Inventar.id, tamModel.Inventar.bereich_id, AssetResponse, incomingMsg);
                        PurchaseOrderResponse = purchaseOrderResponse?.SnowTable;

                        //add or update SAP MaterialNumber to KeyStore
                        AddOrUpdateSapMaterialNumber(tamModel, AssetResponse.Model.Value);
                        
                    }

                    //Step 11: create or update Purchase Order Line Item - proc_po_item
                    if (PurchaseOrderResponse != null)
                    {
                        Log.Info($"{MethodBase.GetCurrentMethod().Name}. Step 11: Create or Update Purchase Order Line Item for Purchase Order: {PurchaseOrderResponse.Number} and Asset: {AssetResponse.AssetTag}");

                        //create or update purchase order line item
                        SnowRootObject<PurchaseOrderLineItemModelResponse> purchaseOrderLineItemResponse = CreateOrUpdatePurchaseOrderLineItem<PurchaseOrderLineItemModelResponse, SnowRootObject<PurchaseOrderLineItemModel>>(tamModel, tamModel.Inventar.id, tamModel.Inventar.bereich_id, AssetResponse, PurchaseOrderResponse, incomingMsg);
                        PurchaseOrderLineItemResponse = purchaseOrderLineItemResponse?.SnowTable;
                    }

                    //Step 12: create or update Receiving Slip - proc_rec_slip
                    if (PurchaseOrderResponse != null)
                    {
                        Log.Info($"{MethodBase.GetCurrentMethod().Name}. Step 12: Create or Update Receiving Slip from Asset: {AssetResponse.AssetTag} and Purchase Order: {PurchaseOrderResponse.Number}");

                        //create or update receiving slip
                        SnowRootObject<ReceivingSlipResponse> receivingSlipResponse = CreateOrUpdateReceivingSlip<ReceivingSlipResponse, SnowRootObject<ReceivingSlipModel>>(tamModel, tamModel.Inventar.id, tamModel.Inventar.bereich_id, PurchaseOrderResponse, incomingMsg);
                        ReceivingSlipResponse = receivingSlipResponse?.SnowTable;
                        
                    }

                    //Step 13: create or update Receiving Slip Line - proc_rec_slip_item
                    if (ReceivingSlipResponse != null)
                    {
                        Log.Info($"{MethodBase.GetCurrentMethod().Name}. Step 12: Create or Update Receiving Slip Line for Receiving Slip: {ReceivingSlipResponse.Number} and Asset: {AssetResponse.AssetTag} and Purchase Order: {PurchaseOrderResponse.Number}");

                        //create or update receiving slip line
                        SnowRootObject<ReceivingSlipLineModelResponse> receivingSlipLineResponse = CreateOrUpdateReceivingSlipLine<ReceivingSlipLineModelResponse, SnowRootObject<ReceivingSlipLineModel>>(tamModel, tamModel.Inventar.id, tamModel.Inventar.bereich_id, AssetResponse, ReceivingSlipResponse, PurchaseOrderLineItemResponse, incomingMsg);
                        ReceivingSlipLineResponse = receivingSlipLineResponse?.SnowTable;

                    }
                    
                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: ---------- Finished Tam Import for InventarId: {tamModel.Id} ----------");
                }
                catch (Exception ex)
                {
                    Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: Error for InventarId: {tamModel.Inventar.id}, Instanz: {snowInstance}, Message: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Get geraet gruppe
        /// 
        /// </summary>
        /// <param name="tamModel"></param>
        /// <returns></returns>
        private string GetGeraetGruppe(TamModel tamModel)
        {
            var tamGeraet = tamModel.GetGeraet;
            var gerGruppe = tamGeraet.gruppe;

            if (gerGruppe == null) return "hardware";
            if (gerGruppe.ToLower().Equals("hardware"))
            {
                return "hardware";
            } 
                
            if (gerGruppe.ToLower().Equals("software"))
            {
                return "software";
            }
                
            return "hardware";

        }

        /// <summary>
        /// update inventar user-costcenter responsible.
        /// we do not create a costcenter responsible
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tamModel"></param>
        /// <param name="verantwortlichId"></param>
        /// <param name="incomingMsg"></param>
        /// <returns>Service-Now User SysId</returns>
        private ExternalKeyStoreModel GetCostCenterResponsible<T>(TamModel tamModel, int? verantwortlichId, IncomingMsg incomingMsg)
        {
            try
            {
                if (verantwortlichId == null || verantwortlichId == 0)
                {
                    Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Get CostCenter responsible not possible. TAM responsible userId is null or 0.");
                    return null;
                }
                var benutzer = tamModel.Tam.GetBenutzer((int) verantwortlichId);
                string userName = benutzer?.uid.Split(@"\").Last();
                
                ExternalKeyStoreModel eksCostCenterManager = SnowRestQueries.GetExternalKeyMapping($"{verantwortlichId}", ExternalKeyStoreSourceEnum.A1_TAM_User);
                if (!eksCostCenterManager.KeyStoreObjectFound)
                {
                    if (!string.IsNullOrWhiteSpace(userName))
                    {
                        eksCostCenterManager = SnowRestQueries.GetExternalKeyMapping(userName, ExternalKeyStoreSourceEnum.A1_CD_Person);
                    }
                    else
                    {
                        Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Cannot process GetExternalKeyMapping for verantwortlichId: {verantwortlichId}. Username is null");
                    }
                    
                    if (!eksCostCenterManager.KeyStoreObjectFound)
                    {
                        incomingMsg.ProcessingMessage = $"No EKS entry found for User: {verantwortlichId}. UserName: {userName}. MandantId: {tamModel.Inventar.bereich_id}. EKS Source: {EnumHelper.GetDescriptionFromEnum(ExternalKeyStoreSourceEnum.A1_TAM_User)}. InventarId:{tamModel.Id}";

                        try
                        {
                            var blockquote = $"<p>Id: {verantwortlichId}</p><p>Name: {benutzer?.vorname} {benutzer?.nachname}</p><p>Email:{benutzer?.email}</p>";
                            var mailTemplate = Resources.MailTemplates.MissingMasterDataTemplate.Replace("{subject}", AssetSyncConstants.MissingUserMasterData).Replace("{body}", incomingMsg.ProcessingMessage).Replace("{blockquote}", blockquote);
                            throw new ObjectNotFoundException(AssetSyncConstants.MissingUserMasterData, mailTemplate, (int)verantwortlichId, (int)tamModel.Inventar.bereich_id, ExternalKeyStoreSourceEnum.A1_TAM_User, NotificationHandler);
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. {incomingMsg.ProcessingMessage}. {ex.Message} execute processing...");
                            return null;
                        }
                    }
                }
                else
                {
                    return eksCostCenterManager;
                }

                return null;
            }
            catch (Exception ex)
            {
                incomingMsg.ProcessingMessage = ex.Message;
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}. {ex.InnerException}, CostCenterResponsibleUserId: {verantwortlichId}");
                throw;
            }
        }

        /// <summary>
        /// create or update snow costcenter
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tamModel"></param>
        /// <param name="tamCostCenter"></param>
        /// <param name="costCenterManager"></param>
        /// <param name="incomingMsg"></param>
        /// <returns></returns>
        private ExternalKeyStoreModel CreateOrUpdateCostCenter<T>(TamModel tamModel, tamKostenstelle tamCostCenter, ExternalKeyStoreModel costCenterManager, IncomingMsg incomingMsg)
        {
            try
            {
                if (tamCostCenter == null || tamCostCenter.id == 0)
                {
                    return null;
                }

                TamAccess.tamKostenstelle tamKostenstelle = tamModel.Tam.GetKostenstelle(tamCostCenter.id);

                ExternalKeyStoreModel eksCdCostCenter = null;

                if (!string.IsNullOrWhiteSpace(tamCostCenter.nummer))
                {
                    eksCdCostCenter = SnowRestQueries.GetExternalKeyMapping($"{tamCostCenter.nummer}", ExternalKeyStoreSourceEnum.A1_CD_CostCenter);
                }
                
                if (!(eksCdCostCenter is {KeyStoreObjectFound: true}))
                {
                    ExternalKeyStoreModel eksCostCenter = SnowRestQueries.GetExternalKeyMapping($"{tamCostCenter.id}", ExternalKeyStoreSourceEnum.A1_TAM_CostCenter);
                    if (eksCostCenter.KeyStoreObjectFound)
                    {
                        if (!CustomMasterUpdateAllowed.CostCenterUpdateAllowed)
                        {
                            Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. CostCenter update method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                            return eksCostCenter;
                        }

                        //update user costcenter
                        if (costCenterManager != null && !string.IsNullOrWhiteSpace(costCenterManager.TargetRecordSysId))
                        {
                            CostCenterUpdateModel costCenterModel = new CostCenterUpdateModel() { ManagerSysId = costCenterManager.TargetRecordSysId };

                            var snowCostCenter = SnowGlideRecord.AddOrUpdateGlideRecord<CostCenterResponse, CostCenterUpdateModel>(costCenterModel, $"{tamCostCenter.id}", tamKostenstelle.nummer, ExternalKeyStoreSourceEnum.A1_TAM_CostCenter, tamCostCenter.bereich_id.ToString(), PostMethodEnum.PUT, eksCostCenter.TargetRecordSysId);
                            snowCostCenter.ExternalKeyStoreModel = eksCostCenter;
                            Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: EKS entry found for CostCenter. AccountNumber: '{tamKostenstelle.nummer}'. TamKostenstellenId: {tamCostCenter.id}. MandantId: {tamModel.Inventar.bereich_id}. EKS-Number: {eksCostCenter.Number}");
                        }
                        return eksCostCenter;
                    }
                    else
                    {
                        //create costcenter
                        if (CustomMasterUpdateAllowed.CostCenterCreateAllowed)
                        {
                            CostCenter costCenterModel = TamMapper.MapCostCenter(tamKostenstelle, costCenterManager);
                            var snowCostCenter = SnowGlideRecord.AddOrUpdateGlideRecord<CostCenterResponse, CostCenter>(costCenterModel, $"{tamCostCenter.id}", costCenterModel.AccountNumber, ExternalKeyStoreSourceEnum.A1_TAM_CostCenter, tamCostCenter.bereich_id.ToString(), PostMethodEnum.POST);
                            return snowCostCenter.ExternalKeyStoreModel;
                        }
                        else
                        {
                            incomingMsg.ProcessingMessage = $"Create CostCenter not allowed. No EKS entry found for CostCenter: {tamCostCenter.id}. MandantId: {tamModel.Inventar.bereich_id}. EKS Source: {EnumHelper.GetDescriptionFromEnum(ExternalKeyStoreSourceEnum.A1_TAM_CostCenter)}. InventarId:{tamModel.Id}";

                            try
                            {
                                var blockquote = $"<p>Id: {tamCostCenter.id}</p><p>Bezeichnung: {tamKostenstelle.bezeichnung}</p><p>Nummer:{tamKostenstelle.nummer}</p>";
                                var mailTemplate = Resources.MailTemplates.MissingMasterDataTemplate.Replace("{subject}", AssetSyncConstants.MissingCostCenterMasterData).Replace("{body}", incomingMsg.ProcessingMessage).Replace("{blockquote}", blockquote);
                                throw new ObjectNotFoundException(AssetSyncConstants.MissingCostCenterMasterData, mailTemplate, (int)tamCostCenter.id, (int)tamModel.Inventar.bereich_id, ExternalKeyStoreSourceEnum.A1_TAM_CostCenter, NotificationHandler);
                            }
                            catch (Exception ex)
                            {
                                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. {incomingMsg.ProcessingMessage}. {ex.Message} execute processing...");
                                return null;
                            }
                        }
                    }
                }
                else
                {
                    return eksCdCostCenter;
                }

            }
            catch (Exception ex)
            {
                incomingMsg.ProcessingMessage = ex.Message;
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}. {ex.InnerException}, CostCenterId: {tamCostCenter.id}");
                throw;
            }
        }

        /// <summary>
        /// create or update snow stockroom
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tamModel"></param>
        /// <param name="lagerId"></param>
        /// <param name="bereichId"></param>
        /// <param name="incomingMsg"></param>
        /// <returns></returns>
        private ExternalKeyStoreModel CreateOrUpdateStockRoom<T>(TamModel tamModel, int lagerId, int bereichId, IncomingMsg incomingMsg)
        {
            try
            {
                TamAccess.tamLager tamLager = tamModel.Tam.GetLager(lagerId);

                ExternalKeyStoreModel eksStockRoom = SnowRestQueries.GetExternalKeyMapping($"{lagerId}", ExternalKeyStoreSourceEnum.A1_TAM_Stockroom);
                if (eksStockRoom.KeyStoreObjectFound)
                {
                    if (!CustomMasterUpdateAllowed.StockRoomUpdateAllowed)
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. StockRoom update method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                        return eksStockRoom;
                    }

                    //update stockroom
                    StockRoomUpdateModel stockRoomModel = new StockRoomUpdateModel();
                    if (tamLager == null ) return eksStockRoom;
                    ExternalKeyStoreModel eksLocation = SnowRestQueries.GetExternalKeyMapping($"{tamLager.standort_id}", ExternalKeyStoreSourceEnum.A1_TAM_Location);

                    if (eksLocation.KeyStoreObjectFound && !string.IsNullOrWhiteSpace(eksLocation.TargetRecordSysId))
                    {
                        stockRoomModel.LocationSysId = eksLocation.TargetRecordSysId;
                    }
                    stockRoomModel.Name = tamLager.bezeichnung;
                    
                    var snowStockRoom = SnowGlideRecord.AddOrUpdateGlideRecord<StockRoomResponse, StockRoomUpdateModel>(stockRoomModel, $"{lagerId}", tamLager.bezeichnung, ExternalKeyStoreSourceEnum.A1_TAM_Stockroom, bereichId.ToString(), PostMethodEnum.PUT, eksStockRoom.TargetRecordSysId);
                    snowStockRoom.ExternalKeyStoreModel = eksStockRoom;
                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: EKS entry found for StockRoom. Lagerbezeichnung: '{tamLager.bezeichnung}'. TamLagerId: {lagerId}. MandantId: {tamModel.Inventar.bereich_id}. EKS-Number: {eksStockRoom.Number}");
                    
                    return eksStockRoom;
                }
                else
                {
                    //create stockroom
                    if (CustomMasterUpdateAllowed.StockRoomCreateAllowed)
                    {
                        StockRoom stockRoomModel = TamMapper.MapStockRoom(tamModel, lagerId);
                        if (stockRoomModel != null)
                        {
                            var snowStockRoom = SnowGlideRecord.AddOrUpdateGlideRecord<StockRoomResponse, StockRoom>(stockRoomModel, $"{lagerId}", stockRoomModel.Name, ExternalKeyStoreSourceEnum.A1_TAM_Stockroom, bereichId.ToString(), PostMethodEnum.POST);
                            return snowStockRoom.ExternalKeyStoreModel;
                        }

                        return null;
                    }
                    else
                    {
                        incomingMsg.ProcessingMessage = $"Create StockRoom not allowed. No EKS entry found for LagerId: {lagerId}. MandantId: {tamModel.Inventar.bereich_id}. EKS Source: {EnumHelper.GetDescriptionFromEnum(ExternalKeyStoreSourceEnum.A1_TAM_Stockroom)}. InventarId:{tamModel.Id}";

                        try
                        {
                            var blockquote = $"<p>Id: {lagerId}</p><p>Bezeichnung: {tamLager.bezeichnung}</p>";
                            var mailTemplate = Resources.MailTemplates.MissingMasterDataTemplate.Replace("{subject}", AssetSyncConstants.MissingStockRoomMasterData).Replace("{body}", incomingMsg.ProcessingMessage).Replace("{blockquote}", blockquote);
                            throw new ObjectNotFoundException(AssetSyncConstants.MissingStockRoomMasterData, mailTemplate, (int)lagerId, (int)tamModel.Inventar.bereich_id, ExternalKeyStoreSourceEnum.A1_TAM_Stockroom, NotificationHandler);
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. {incomingMsg.ProcessingMessage}. {ex.Message} execute processing...");
                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                incomingMsg.ProcessingMessage = ex.Message;
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}. {ex.InnerException}, LagerId: {lagerId}");
                throw;
            }
        }

        /// <summary>
        /// create or update snow location
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tamModel"></param>
        /// <param name="tamLocation"></param>
        /// <param name="incomingMsg"></param>
        /// <returns></returns>
        private ExternalKeyStoreModel CreateOrUpdateLocation<T>(TamModel tamModel, tamStandort tamLocation, IncomingMsg incomingMsg)
        {
            try
            {
                if (tamLocation == null)
                {
                    return null;
                }

                var tamStandort = tamModel.Tam.GetStandort(tamLocation.id);
                
                if (tamLocation.id == AssetSyncConstants.TamDefaultStandort)
                {
                    var locationSysId = MapTamDefaultToCompanyLocation(tamModel);

                    ExternalKeyStoreModel locEksModel = new ExternalKeyStoreModel();

                    locEksModel.KeyStoreObjectFound = true;
                    locEksModel.TargetRecordSysId = locationSysId;

                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Mapped TAM Default location: {tamLocation.id} to Service-Now user location: {locationSysId}");
                    return locEksModel;
                }
                
                
                ExternalKeyStoreModel eksLocation = SnowRestQueries.GetExternalKeyMapping($"{tamLocation.id}", ExternalKeyStoreSourceEnum.A1_TAM_Location);
                if (eksLocation.KeyStoreObjectFound)
                {
                    if (!CustomMasterUpdateAllowed.LocationUpdateAllowed)
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Location update method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                        return eksLocation;
                    }
                    //update user location 
                    return eksLocation;
                }
                else
                {
                    if (CustomMasterUpdateAllowed.LocationCreateAllowed)
                    {
                        //create user location 
                        Location locationModel = TamMapper.MapLocation(tamModel, tamLocation.id);
                        var snowLocation = SnowGlideRecord.AddOrUpdateGlideRecord<LocationResponse, Location>(locationModel, $"{tamLocation.id}", locationModel.Name, ExternalKeyStoreSourceEnum.A1_TAM_Location, tamStandort.bereich_id.ToString(), PostMethodEnum.POST);
                        
                        //create m2m location-company
                        if (snowLocation != null && snowLocation.ExternalKeyStoreModel.KeyStoreObjectFound)
                        {
                            CompanyLocation compLocModel = new CompanyLocation();
                            compLocModel.LocationSysId = snowLocation.ExternalKeyStoreModel.TargetRecordSysId;
                            if (tamStandort.bereich_id != null)
                            {
                                compLocModel.CompanySysId = TamMapper.GetTamCoreCompanyMappingSysId(tamStandort.bereich_id.Value);
                            }
                            
                            var m2mMapping = SnowRestQueries.GetSnowM2MCompanyLocationModel(compLocModel.LocationSysId, compLocModel.CompanySysId);

                            if (m2mMapping.CompanyLocationModel != null && m2mMapping.CompanyLocationModel.Any())
                            {
                                Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. M2MCompanyLocation exists already. Mo mapping created for location: {compLocModel.LocationSysId} and company: {compLocModel.CompanySysId}.");
                            }
                            else
                            {
                                SnowGlideRecord.AddOrUpdateGlideRecord<CompanyLocationResponse, CompanyLocation>(compLocModel, $"{tamLocation.id}", locationModel.Name, ExternalKeyStoreSourceEnum.KeyStoreNotUsed, tamStandort.bereich_id.ToString(), PostMethodEnum.POST);
                            }
                            
                        }
                        else
                        {
                            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Cannot create M2M Company Location record. EKS entry for location: {tamLocation.id} and source 'A1 TAM Location' not found or not created.");
                        }
                        
                        return snowLocation.ExternalKeyStoreModel;
                    }
                    else
                    {
                        incomingMsg.ProcessingMessage = $"Create Location not allowed. No EKS entry found for Location: {tamLocation.id}. MandantId: {tamModel.Inventar.bereich_id}. EKS Source: {EnumHelper.GetDescriptionFromEnum(ExternalKeyStoreSourceEnum.A1_TAM_Location)}. InventarId:{tamModel.Id}";
                        try
                        {
                            var blockquote = $"<p>Id: {tamLocation.id}</p><p>Plz: {tamStandort.plz}</p><p>Ort:{tamStandort.ort}</p><p>Street:{tamStandort.anschrift}</p>";
                            var mailTemplate = Resources.MailTemplates.MissingMasterDataTemplate.Replace("{subject}", AssetSyncConstants.MissingLocationMasterData).Replace("{body}", incomingMsg.ProcessingMessage).Replace("{blockquote}", blockquote);
                            throw new ObjectNotFoundException(AssetSyncConstants.MissingLocationMasterData, mailTemplate, (int)tamLocation.id, (int)tamModel.Inventar.bereich_id, ExternalKeyStoreSourceEnum.A1_TAM_Location, NotificationHandler);
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. {incomingMsg.ProcessingMessage}. {ex.Message} execute processing...");
                            return null;
                        }
                        
                    }
                    
                }
            }
            catch (Exception ex)
            {
                incomingMsg.ProcessingMessage = ex.Message;
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}. {ex.InnerException}, LocationId: {tamLocation.id}");
                throw ;
            }
        }

        /// <summary>
        /// create or update snow user
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tamMapper"></param>
        /// <param name="tamModel"></param>
        /// <param name="tamUser"></param>
        /// <param name="eksCostCenter"></param>
        /// <param name="eksLocation"></param>
        /// <param name="incomingMsg"></param>
        /// <returns></returns>
        private ExternalKeyStoreModel CreateOrUpdateUser<T>(TamMapper tamMapper, TamModel tamModel, tamBenutzer tamUser, ExternalKeyStoreModel eksCostCenter, ExternalKeyStoreModel eksLocation, IncomingMsg incomingMsg)
        {
            try
            {
                if (tamUser == null) return null;
                var benutzer = tamModel.Tam.GetBenutzer((int)tamUser.id);
                string userName = benutzer?.uid.Split(@"\").Last();

                ExternalKeyStoreModel eksSysUser = SnowRestQueries.GetExternalKeyMapping($"{tamUser.id}", ExternalKeyStoreSourceEnum.A1_TAM_User);
                if (!eksSysUser.KeyStoreObjectFound)
                {
                    if (!string.IsNullOrWhiteSpace(userName))
                    {
                        eksSysUser = SnowRestQueries.GetExternalKeyMapping(userName, ExternalKeyStoreSourceEnum.A1_CD_Person);
                    }
                    else
                    {
                        Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Cannot process GetExternalKeyMapping for UserId: {tamUser.id}. Username is null");
                    }

                    if (!eksSysUser.KeyStoreObjectFound)
                    {
                        //No EKS record found for user. Finally check if username exists in SNOW
                        var companySysId = tamMapper.GetTamCoreCompanyMappingSysId(tamUser.bereich_id);
                        var snowUser = SnowRestQueries.GetSysUserByUserName(userName, companySysId);
                        if (snowUser == null || !snowUser.Results.Any() && !String.IsNullOrWhiteSpace(tamUser.email))
                        {
                            //user with username in SNOW not found - try to search by email and company
                            snowUser = SnowRestQueries.GetSysUserByEmailName(tamUser.email, companySysId);
                        }
                        if (snowUser != null && snowUser.Results.Any())
                        {
                            //user found create EKS record
                            Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. User found in ServiceNOW but no EKS record found. Try to create an EKS record for user: {tamUser.vorname} {tamUser.nachname}, {tamUser.uid}");
                            ExternalKeyStoreModel eksResult = SnowRestQueries.CreateExternalKeyMappingByTargetSysId(tamUser.id.ToString(), 
                                                                                                                    ExternalKeyStoreSourceEnum.A1_TAM_User,
                                                                                                                    userName, 
                                                                                                                    $"{tamUser.nachname} {tamUser.vorname}", 
                                                                                                                    snowUser.Results.First().SysId, 
                                                                                                                    "sys_user");
                            eksSysUser =  eksResult;
                        }
                    }
                }
                
                if (eksSysUser.KeyStoreObjectFound && eksSysUser.TargetTable == "sys_user")
                {
                    if (!CustomMasterUpdateAllowed.UserUpdateAllowed)
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. User update method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                        return eksSysUser;
                    }

                    //update snow user 
                    SysUserUpdateModel sysUser = new SysUserUpdateModel();
                    if (eksCostCenter != null && !string.IsNullOrWhiteSpace(eksCostCenter.TargetRecordSysId))
                    {
                        sysUser.CostCenterSysId = eksCostCenter.TargetRecordSysId;
                    }
                    if (eksLocation != null && !string.IsNullOrWhiteSpace(eksLocation.TargetRecordSysId))
                    {
                        sysUser.LocationSysId = eksLocation.TargetRecordSysId;
                    }

                    if (!string.IsNullOrWhiteSpace(sysUser.CostCenterSysId) || !string.IsNullOrWhiteSpace(sysUser.LocationSysId))
                    {
                        var snowSysUser = SnowGlideRecord.AddOrUpdateGlideRecord<SysUserModelResponse, SysUserUpdateModel>(sysUser, $"{tamUser.id}", userName, ExternalKeyStoreSourceEnum.A1_TAM_User, tamUser.bereich_id.ToString(), PostMethodEnum.PUT, eksSysUser.TargetRecordSysId);
                        snowSysUser.ExternalKeyStoreModel = eksSysUser;
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: EKS entry found for User '{userName}'. Id: {tamUser.id}. MandantId: {tamUser.id}. EKS-Number: {eksSysUser.Number}");
                    }

                    return eksSysUser;
                }

                if (eksSysUser.KeyStoreObjectFound && eksSysUser.TargetTable != "sys_user")
                {
                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: EKS entry found for User '{userName}'. User mapped to: {eksSysUser.TargetTable}. Id: {tamUser.id}. MandantId: {tamUser.id}. EKS-Number: {eksSysUser.Number}");
                    return null;
                }
                else
                {
                    if (CustomMasterUpdateAllowed.UserCreateAllowed)
                    {
                        //create snow user 
                        SysUser sysUserModel = TamMapper.MapSysUser(tamModel, tamUser.id, eksCostCenter, eksLocation);
                        //check if user exists already with user_name
                        sysUserModel = SnowRestQueries.CheckUniqueUserName(sysUserModel);
                        string extDv = !string.IsNullOrWhiteSpace(sysUserModel.UserName) ? sysUserModel.UserName : sysUserModel.LastName + " " + sysUserModel.FirstName;
                        var snowSysUser = SnowGlideRecord.AddOrUpdateGlideRecord<SysUserModelResponse, SysUser>(sysUserModel, $"{tamUser.id}", extDv, ExternalKeyStoreSourceEnum.A1_TAM_User, tamUser.bereich_id.ToString(), PostMethodEnum.POST);
                        var snowResponse = (SnowRootObject<T>)Convert.ChangeType(snowSysUser, typeof(SnowRootObject<T>));
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Created Service-Now user. DisplayName: '{sysUserModel.UserName}'. TamBenutzerId: {tamUser.id}. EKS-Number: {snowSysUser.ExternalKeyStoreModel?.Number}");
                        return snowResponse.ExternalKeyStoreModel;
                    }
                    else
                    {
                        incomingMsg.ProcessingMessage = $"Create User not allowed. No EKS entry found for User: {tamUser.id}, UserName: {userName}. MandantId: {tamUser.bereich_id}. EKS Source: {EnumHelper.GetDescriptionFromEnum(ExternalKeyStoreSourceEnum.A1_TAM_User)}. InventarId:{tamModel.Id}";

                        try
                        {
                            var blockquote = $"<p>Id: {tamUser.id}</p><p>Name: {benutzer?.vorname} {benutzer?.nachname}</p><p>Email:{benutzer?.email}</p>";
                            var mailTemplate = Resources.MailTemplates.MissingMasterDataTemplate.Replace("{subject}", AssetSyncConstants.MissingUserMasterData).Replace("{body}", incomingMsg.ProcessingMessage).Replace("{blockquote}", blockquote);
                            throw new ObjectNotFoundException(AssetSyncConstants.MissingUserMasterData, mailTemplate, (int)tamUser.id, (int)tamUser.bereich_id, ExternalKeyStoreSourceEnum.A1_TAM_User, NotificationHandler);
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. {incomingMsg.ProcessingMessage}. {ex.Message} execute processing...");
                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                incomingMsg.ProcessingMessage = ex.Message;
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}. {ex.InnerException}, BenutzerId: {tamUser.id}");
                throw;
            }
        }

        /// <summary>
        /// create or update snow model category
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tamModel"></param>
        /// <param name="incomingMsg"></param>
        /// <returns></returns>
        private ExternalKeyStoreModel CreateOrUpdateProductCategory<T>(TamModel tamModel, IncomingMsg incomingMsg)
        {
            try
            {
                var geraetType = tamModel.GetGeraetTyp;

                ExternalKeyStoreModel eksModelCategory = SnowRestQueries.GetExternalKeyMapping($"{geraetType.id}", ExternalKeyStoreSourceEnum.A1_TAM_ProductType);
                if (eksModelCategory.KeyStoreObjectFound)
                {
                    if (!CustomMasterUpdateAllowed.ProductCategoryUpdateAllowed)
                    {
                        //update not allowed - return default model included EKS
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. ProductModelCategory update method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                        return eksModelCategory;
                    }

                    //update product model category
                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: EKS entry found for ModelCategory. Id: '{geraetType.id}'. EKS-Number: {eksModelCategory.Number}"); 
                    return eksModelCategory;
                }
                else
                {
                    if (CustomMasterUpdateAllowed.ProductCategoryCreateAllowed)
                    {
                        //create product category 
                        SnowKeyModels.RequestModels.ModelCategory modelCategory = TamMapper.MapModelCategory(tamModel, geraetType.id, geraetType.bereich_id);
                        var snowModelCategory = SnowGlideRecord.AddOrUpdateGlideRecord<ModelCategoryResponse, SnowKeyModels.RequestModels.ModelCategory>(modelCategory, $"{geraetType.id}", tamModel.GetGeraetTyp.bezeichnung, ExternalKeyStoreSourceEnum.A1_TAM_ProductType, geraetType.bereich_id.ToString(), PostMethodEnum.POST);
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Created Service-Now product category. DisplayName: '{modelCategory.Name}'. TamGerätTypeId: {geraetType.id}. EKS-Number: {snowModelCategory.ExternalKeyStoreModel?.Number}");
                        return snowModelCategory.ExternalKeyStoreModel;
                    }
                    else
                    {
                        incomingMsg.ProcessingMessage = $"Create ProductCategory not allowed. No EKS entry found for ModelCategory .Id: {geraetType.id}. MandantId: {tamModel.Inventar.bereich_id}. EKS Source: {EnumHelper.GetDescriptionFromEnum(ExternalKeyStoreSourceEnum.A1_TAM_ProductType)}. InventarId:{tamModel.Id}";

                        try
                        {
                            var blockquote = $"<p>Id: {geraetType.id}</p><p>Bezeichnung: {geraetType.bezeichnung}</p><p>Kategorie:{geraetType.kategorie}</p><p>Gruppe:{geraetType.gruppe}</p>";
                            var mailTemplate = Resources.MailTemplates.MissingMasterDataTemplate.Replace("{subject}", AssetSyncConstants.MissingModelCategoryMasterData).Replace("{body}", incomingMsg.ProcessingMessage).Replace("{blockquote}", blockquote);
                            throw new ObjectNotFoundException(AssetSyncConstants.MissingModelCategoryMasterData, mailTemplate, (int)geraetType.id, (int)tamModel.Inventar.bereich_id, ExternalKeyStoreSourceEnum.A1_TAM_ProductType, NotificationHandler);
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. {incomingMsg.ProcessingMessage}. {ex.Message} execute processing...");
                            return null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                incomingMsg.ProcessingMessage = ex.Message;
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}. {ex.InnerException}");
                throw;
            }
            
        }

        /// <summary>
        /// create or update snow productmodel
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tamModel"></param>
        /// <param name="geraetId"></param>
        /// <param name="eksModelCat"></param>
        /// <param name="incomingMsg"></param>
        /// <returns></returns>
        private SnowRootObject<T> CreateOrUpdateProductModel<T>(TamModel tamModel, int geraetId, ExternalKeyStoreModel eksModelCat, IncomingMsg incomingMsg)
        {
            try
            {
                Type productType = typeof(T);
                if (productType == typeof(HardwareModelResponse))
                {
                    var tamGeraet = tamModel.Tam.GetGeraet(geraetId);
                    HardwareModel hardwareModel = TamMapper.MapHardwareModel(tamModel, tamGeraet.id, tamGeraet.bereich_id, eksModelCat, CustomMasterUpdateAllowed);

                    ExternalKeyStoreModel eksHardwareModel = SnowRestQueries.GetExternalKeyMapping($"{geraetId}", ExternalKeyStoreSourceEnum.A1_TAM_Hardware);
                    if (eksHardwareModel.KeyStoreObjectFound)
                    {
                        if (!CustomMasterUpdateAllowed.ProductModelUpdateAllowed)
                        {
                            //update not allowed - return default model included EKS
                            Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. HardwareModel update method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                            var result = SnowRestQueries.GetHardwareModel(eksHardwareModel.TargetRecordSysId);
                            result.ExternalKeyStoreModel = eksHardwareModel;
                            var snowResponse = (SnowRootObject<T>)Convert.ChangeType(result, typeof(SnowRootObject<T>));
                            return snowResponse;
                        }

                        //update snow hardware model
                        var snowHardwareModel = SnowGlideRecord.AddOrUpdateGlideRecord<HardwareModelResponse, HardwareModel>(hardwareModel, $"{tamGeraet.id}", $"{tamGeraet.familie} {tamGeraet.type}", ExternalKeyStoreSourceEnum.A1_TAM_Hardware, tamGeraet.bereich_id.ToString(), PostMethodEnum.PUT, eksHardwareModel.TargetRecordSysId);
                        if (snowHardwareModel == null)
                        {
                            incomingMsg.ProcessingMessage = $"Cannot update product model hardware. Failed create Hardware-Model for ExternalId. '{tamModel.Inventar.geraet_id}'. EKS Source: {EnumHelper.GetDescriptionFromEnum(ExternalKeyStoreSourceEnum.A1_TAM_Hardware)}";

                            try
                            {
                                var blockquote = $"<p>Id: {tamModel.Inventar.geraet_id}</p><p>Kurzbezeichnung: {tamModel.GetGeraet.kurzbezeichnung}</p><p>Familie:{tamModel.GetGeraet.familie}</p><p>Typ:{tamModel.GetGeraet.type}</p><p>Model:{tamModel.GetGeraet.modell}</p>";
                                var mailTemplate = Resources.MailTemplates.MissingMasterDataTemplate.Replace("{subject}", AssetSyncConstants.FailedImportAsset).Replace("{body}", incomingMsg.ProcessingMessage).Replace("{blockquote}", blockquote);
                                throw new ObjectNotFoundException(AssetSyncConstants.FailedImportAsset, mailTemplate, (int)tamModel.Inventar.geraet_id, (int)tamModel.Inventar.bereich_id, ExternalKeyStoreSourceEnum.A1_TAM_Software, NotificationHandler);
                            }
                            catch (Exception ex)
                            {
                                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. {incomingMsg.ProcessingMessage}. {ex.Message} execute processing...");
                                return null;
                            }
                            
                        }
                        else
                        {
                            snowHardwareModel.ExternalKeyStoreModel = eksHardwareModel;
                            var snowResponse = (SnowRootObject<T>)Convert.ChangeType(snowHardwareModel, typeof(SnowRootObject<T>));
                            Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: EKS entry found for HardwareModel. DisplayName: '{tamGeraet.familie} {tamGeraet.type}'. TamGerätId: {tamGeraet.id}. EKS-Number: {eksHardwareModel.Number}");

                            return snowResponse;
                        }
                    }
                    else
                    {
                        if (CustomMasterUpdateAllowed.ProductModelCreateAllowed)
                        {
                            //create snow hardware model 
                            var snowHardwareModel = SnowGlideRecord.AddOrUpdateGlideRecord<HardwareModelResponse, HardwareModel>(hardwareModel, $"{tamGeraet.id}", $"{tamGeraet.familie} {tamGeraet.type}", ExternalKeyStoreSourceEnum.A1_TAM_Hardware, tamGeraet.bereich_id.ToString(), PostMethodEnum.POST);
                            var snowResponse = (SnowRootObject<T>)Convert.ChangeType(snowHardwareModel, typeof(SnowRootObject<T>));
                            Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Created HardwareModel. DisplayName: '{tamGeraet.familie} {tamGeraet.type}'. TamGerätId: {tamGeraet.id}. EKS-Number: {snowHardwareModel.ExternalKeyStoreModel?.Number}");

                            return snowResponse;
                        }
                        else
                        {
                            Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. HardwareModel create method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                            return null;
                        }
                        
                    }
                }
                else if (productType == typeof(SoftwareModelResponse))
                {
                    var tamGeraet = tamModel.Tam.GetGeraet(geraetId);
                    SoftwareModel softwareModel = TamMapper.MapSoftwareModel(tamModel, tamGeraet.id, tamGeraet.bereich_id, eksModelCat, CustomMasterUpdateAllowed);

                    ExternalKeyStoreModel eksSoftwareModel = SnowRestQueries.GetExternalKeyMapping($"{geraetId}", ExternalKeyStoreSourceEnum.A1_TAM_Software);
                    if (eksSoftwareModel.KeyStoreObjectFound)
                    {
                        if (!CustomMasterUpdateAllowed.ProductModelUpdateAllowed)
                        {
                            //update not allowed - return default model included EKS
                            Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. ProductSoftwareModel update method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                            SnowRootObject<SoftwareModelResponse> snowSoftwareModelResponse = new SnowRootObject<SoftwareModelResponse>();
                            snowSoftwareModelResponse.ExternalKeyStoreModel = eksSoftwareModel;
                            var snowResponse = (SnowRootObject<T>)Convert.ChangeType(snowSoftwareModelResponse, typeof(SnowRootObject<T>));
                            return snowResponse;
                        }

                        //update snow software model
                        var snowSoftwareModel = SnowGlideRecord.AddOrUpdateGlideRecord<SoftwareModelResponse, SoftwareModel>(softwareModel, $"{tamGeraet.id}", $"{tamGeraet.familie} {tamGeraet.type}", ExternalKeyStoreSourceEnum.A1_TAM_Software, tamGeraet.bereich_id.ToString(), PostMethodEnum.PUT, eksSoftwareModel.TargetRecordSysId);
                        if (snowSoftwareModel == null)
                        {
                            incomingMsg.ProcessingMessage = $"Cannot update product model software. Failed create Software-Model for ExternalId. '{tamModel.Inventar.geraet_id}'. EKS Source: {EnumHelper.GetDescriptionFromEnum(ExternalKeyStoreSourceEnum.A1_TAM_Software)}";

                            try
                            {
                                var blockquote = $"<p>Id: {tamModel.Inventar.geraet_id}</p><p>Kurzbezeichnung: {tamModel.GetGeraet.kurzbezeichnung}</p><p>Familie:{tamModel.GetGeraet.familie}</p><p>Typ:{tamModel.GetGeraet.type}</p><p>Model:{tamModel.GetGeraet.modell}</p>";
                                var mailTemplate = Resources.MailTemplates.MissingMasterDataTemplate.Replace("{subject}", AssetSyncConstants.FailedImportAsset).Replace("{body}", incomingMsg.ProcessingMessage).Replace("{blockquote}", blockquote);
                                throw new ObjectNotFoundException(AssetSyncConstants.FailedImportAsset, mailTemplate, (int)tamModel.Inventar.geraet_id, (int)tamModel.Inventar.bereich_id, ExternalKeyStoreSourceEnum.A1_TAM_Software, NotificationHandler);
                            }
                            catch (Exception ex)
                            {
                                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. {incomingMsg.ProcessingMessage}. {ex.Message} execute processing...");
                                return null;
                            }
                            
                        }
                        else
                        {
                            snowSoftwareModel.ExternalKeyStoreModel = eksSoftwareModel;
                            var snowResponse = (SnowRootObject<T>)Convert.ChangeType(snowSoftwareModel, typeof(SnowRootObject<T>));
                            Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: EKS entry found for SoftwareModel. DisplayName: '{tamGeraet.familie} {tamGeraet.type}'. TamGerätId: {tamGeraet.id}. EKS-Number: {eksSoftwareModel.Number}");

                            return snowResponse;
                        }
                        
                    }
                    else
                    {
                        //create snow software model
                        if (CustomMasterUpdateAllowed.ProductModelCreateAllowed)
                        {
                            var snowSoftwareModel = SnowGlideRecord.AddOrUpdateGlideRecord<SoftwareModelResponse, SoftwareModel>(softwareModel, $"{tamGeraet.id}", $"{tamGeraet.familie} {tamGeraet.type}", ExternalKeyStoreSourceEnum.A1_TAM_Software, tamGeraet.bereich_id.ToString(), PostMethodEnum.POST);
                            var snowResponse = (SnowRootObject<T>)Convert.ChangeType(snowSoftwareModel, typeof(SnowRootObject<T>));
                            Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Created Service-Now SoftwareModel. DisplayName: '{tamGeraet.familie} {tamGeraet.type}'. TamGerätId: {tamGeraet.id}. EKS-Number: {snowSoftwareModel.ExternalKeyStoreModel?.Number}");
                            return snowResponse;
                        }
                        else
                        {
                            Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. ProductSoftwareModel create method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                            return null;
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                incomingMsg.ProcessingMessage = ex.Message;
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}. {ex.InnerException}, GerätId: {geraetId}");
                throw;
            }
        }

        /// <summary>
        /// create or update snow alm asset
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="R"></typeparam>
        /// <param name="tamModel"></param>
        /// <param name="inventarId"></param>
        /// <param name="inventarBereichId"></param>
        /// <param name="productModel"></param>
        /// <param name="eksModelCat"></param>
        /// <param name="eksCostCenter"></param>
        /// <param name="eksLocation"></param>
        /// <param name="eksSysUser"></param>
        /// <param name="incomingMsg"></param>
        /// <returns></returns>
        private SnowRootObject<T> CreateOrUpdateAsset<T, R>(TamModel tamModel, in int inventarId, int? inventarBereichId, R productModel, ExternalKeyStoreModel eksModelCat, ExternalKeyStoreModel eksCostCenter, ExternalKeyStoreModel eksLocation, ExternalKeyStoreModel eksSysUser, IncomingMsg incomingMsg)
        {
            try
            {
                AlmAssetModel almAssetModel = new AlmAssetModel();
                
                //Stockroom
                ExternalKeyStoreModel eksStockRoom = new ExternalKeyStoreModel();

                if (tamModel.Inventar.lager_id != null && tamModel.Inventar.lager_id > 0 && tamModel.Inventar.bereich_id != null)
                {
                    eksStockRoom = CreateOrUpdateStockRoom<StockRoomResponse>(tamModel, (int)tamModel.Inventar.lager_id, (int)tamModel.Inventar.bereich_id, incomingMsg);
                    
                    if (eksStockRoom != null && !eksStockRoom.KeyStoreObjectFound)
                    {
                        var lager = tamModel.GetLager;
                        incomingMsg.ProcessingMessage = $"No EKS entry found for StockRoom: Id: {tamModel.Inventar.lager_id}. MandantId: {tamModel.Inventar.bereich_id}. EKS Source: {EnumHelper.GetDescriptionFromEnum(ExternalKeyStoreSourceEnum.A1_TAM_Stockroom)}. InventarId:{tamModel.Id}";

                        try
                        {
                            var blockquote = $"<p>Id: {tamModel.Inventar.lager_id}</p><p>Bezeichnung: {lager.bezeichnung}</p><p>Bezeichnung: {lager.standort_id}</p>";
                            var mailTemplate = Resources.MailTemplates.MissingMasterDataTemplate.Replace("{subject}", AssetSyncConstants.MissingStockRoomMasterData).Replace("{body}", incomingMsg.ProcessingMessage).Replace("{blockquote}", blockquote);
                            throw new ObjectNotFoundException(AssetSyncConstants.MissingStockRoomMasterData, mailTemplate, (int)tamModel.Inventar.lager_id, (int)tamModel.Inventar.bereich_id, ExternalKeyStoreSourceEnum.A1_TAM_Stockroom, NotificationHandler);
                        }
                        catch (Exception ex)
                        {
                            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. {incomingMsg.ProcessingMessage}. {ex.Message} execute processing...");
                            return null;
                        }
                        
                    }
                }
                else
                {
                    Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}: StockRoom mapping failed. Tam lagerId is null for InventarId: {inventarId} and for external Source: {EnumHelper.GetDescriptionFromEnum(ExternalKeyStoreSourceEnum.A1_TAM_Stockroom)}");
                }
                

                Type productModelType = typeof(R);
                if (productModelType == typeof(SnowRootObject<HardwareModelResponse>))
                {
                    var hardwareModel = (SnowRootObject<HardwareModelResponse>)Convert.ChangeType(productModel, typeof(SnowRootObject<HardwareModelResponse>));
                    almAssetModel = TamMapper.MapAlmAssetModel(tamModel, inventarId, inventarBereichId, eksSysUser, eksCostCenter, eksLocation, hardwareModel?.ExternalKeyStoreModel?.TargetRecordSysId, eksModelCat, eksStockRoom);
                }
                else if (productModelType == typeof(SnowRootObject<SoftwareModelResponse>))
                {
                    var softwareModel = (SnowRootObject<SoftwareModelResponse>)Convert.ChangeType(productModel, typeof(SnowRootObject<SoftwareModelResponse>));
                    almAssetModel = TamMapper.MapAlmAssetModel(tamModel, inventarId, inventarBereichId, eksSysUser, eksCostCenter, eksLocation, softwareModel?.ExternalKeyStoreModel?.TargetRecordSysId, eksModelCat, eksStockRoom);
                }

                ExternalKeyStoreModel eksAsset = SnowRestQueries.GetExternalKeyMapping($"{inventarId}", ExternalKeyStoreSourceEnum.A1_TAM_Asset);
                if (eksAsset.KeyStoreObjectFound)
                {
                    if (!CustomMasterUpdateAllowed.AssetUpdateAllowed)
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Asset update method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                        return null;
                    }

                    //update snow asset
                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: EKS entry found for Asset. AssetTag: '{almAssetModel.AssetTag}'. TamInventarId: {inventarId}. EKS-Number: {eksAsset.Number}. Start update.");
                    var snowAlmAssetModel = SnowGlideRecord.AddOrUpdateGlideRecord<AlmAssetModelResponse, AlmAssetModel>(almAssetModel, $"{inventarId}", $"{almAssetModel.AssetTag}", ExternalKeyStoreSourceEnum.A1_TAM_Asset, inventarBereichId.ToString(), PostMethodEnum.PUT, eksAsset.TargetRecordSysId);
                    if (snowAlmAssetModel.SnowTable != null && snowAlmAssetModel.SnowTable.PurchaseLine != null)
                    {
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Asset: {snowAlmAssetModel.SnowTable.AssetTag} updated. Purchase Line: {snowAlmAssetModel.SnowTable.PurchaseLine.Value}");
                    }
                    snowAlmAssetModel.ExternalKeyStoreModel = eksAsset;
                    var snowResponse = (SnowRootObject<T>)Convert.ChangeType(snowAlmAssetModel, typeof(SnowRootObject<T>));
                    return snowResponse;
                }
                else
                {
                    //create snow asset
                    if (CustomMasterUpdateAllowed.AssetCreateAllowed)
                    {
                        var snowAlmAssetModel = SnowGlideRecord.AddOrUpdateGlideRecord<AlmAssetModelResponse, AlmAssetModel>(almAssetModel, $"{inventarId}", $"{almAssetModel.AssetTag}", ExternalKeyStoreSourceEnum.A1_TAM_Asset, inventarBereichId.ToString(), PostMethodEnum.POST);
                        var snowResponse = (SnowRootObject<T>)Convert.ChangeType(snowAlmAssetModel, typeof(SnowRootObject<T>));
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Created Service-Now Asset. AssetTag: '{almAssetModel.AssetTag}'. TamInventarId: {inventarId}. EKS-Number: {snowAlmAssetModel.ExternalKeyStoreModel.Number}");

                        return snowResponse;
                    }
                    else
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Create new Asset record for InventarId: {inventarId} is not allowed.");
                        return null;
                    }
                    
                }
            }
            catch (Exception ex)
            {
                incomingMsg.ProcessingMessage = ex.Message;
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}. {ex.InnerException}, InventarId: {inventarId}");
                throw;
            }
            
        }

        /// <summary>
        /// create or update snow alm asset
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="R"></typeparam>
        /// <param name="tamModel"></param>
        /// <param name="inventarId"></param>
        /// <param name="inventarBereichId"></param>
        /// <param name="almAssetModelResponse"></param>
        /// <param name="incomingMsg"></param>
        /// <returns></returns>
        private SnowRootObject<T> CreateOrUpdatePurchaseOrder<T, R>(TamModel tamModel, in int inventarId, int? inventarBereichId, AlmAssetModelResponse almAssetModelResponse, IncomingMsg incomingMsg)
        {
            try
            {
                //get or create purchase order
                var mappedPurchaseOrderModel = TamMapper.MapPurchaseOrderModel(tamModel, inventarId);

                //validate TAM Abrufnummer
                if (string.IsNullOrWhiteSpace(mappedPurchaseOrderModel.PurchaseOrderNumber ))
                {
                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: No Purchase Order will be created because of empty TAM Abrufnummer.");
                    return null;
                }
                else
                {
                    Int64 i = 0;
                    bool isNumeric = Int64.TryParse(mappedPurchaseOrderModel.PurchaseOrderNumber, out i);
                    if (!isNumeric)
                    {
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: No Purchase Order will be created because of not numeric TAM Abrufnummer: {mappedPurchaseOrderModel.PurchaseOrderNumber}");
                        return null;
                    }
                }

                var purchaseOrderModelResponse = SnowRestQueries.GetPurchaseOrder(mappedPurchaseOrderModel.PurchaseOrderNumber);

                if (purchaseOrderModelResponse != null && purchaseOrderModelResponse.SnowTable != null)
                {
                    //already existing purchase order number found - update not necessary because only PurchaseOrderNumber is mapped from TAM - but we log
                    if (CustomMasterUpdateAllowed.PurchaseOrderCreateAllowed)
                    {
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. PurchaseOrder: {purchaseOrderModelResponse.SnowTable.Number} update allowed but not necessary because only field PurchaseOrderNumber is mapped.");
                    }
                    else
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. PurchaseOrder update method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                    }
                    
                    var snowResponse = (SnowRootObject<T>)Convert.ChangeType(purchaseOrderModelResponse, typeof(SnowRootObject<T>));
                    return snowResponse;
                } 
                else 
                {
                    //create new purchase order
                    if (CustomMasterUpdateAllowed.PurchaseOrderCreateAllowed)
                    {
                        var purchaseOrderResponse = SnowGlideRecord.AddOrUpdateGlideRecord<PurchaseOrderModelResponse, PurchaseOrderModel>(mappedPurchaseOrderModel, $"{inventarId}", null, ExternalKeyStoreSourceEnum.A1_TAM_Asset, inventarBereichId.ToString(), PostMethodEnum.POST);
                        if (purchaseOrderResponse.SnowTable != null)
                        {
                            Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Purchase Order: {purchaseOrderResponse.SnowTable.Number} with Purchase Order Number: {purchaseOrderResponse.SnowTable.PurchaseOrderNumber} created.");
                            var snowResponse = (SnowRootObject<T>)Convert.ChangeType(purchaseOrderResponse, typeof(SnowRootObject<T>));
                            return snowResponse;
                        }

                    }
                    else
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. PurchaseOrder create method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                        return null;
                    }
                }

                return null;
                    
            }
            catch (Exception ex)
            {
                incomingMsg.ProcessingMessage = ex.Message;
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}. {ex.InnerException}, InventarId: {inventarId}");
                throw;
            }

        }

        /// <summary>
        /// create or update snow alm asset
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="R"></typeparam>
        /// <param name="tamModel"></param>
        /// <param name="inventarId"></param>
        /// <param name="inventarBereichId"></param>
        /// <param name="almAssetModelResponse"></param>
        /// <param name="poModelResponse"></param>
        /// <param name="incomingMsg"></param>
        /// <returns></returns>
        private SnowRootObject<T> CreateOrUpdatePurchaseOrderLineItem<T, R>(TamModel tamModel, in int inventarId, int? inventarBereichId, AlmAssetModelResponse almAssetModelResponse, PurchaseOrderModelResponse poModelResponse, IncomingMsg incomingMsg)
        {
            try
            {

                //get or create purchase order line item
                var mappedPoLineItemModel = TamMapper.MapPurchaseOrderLineItemModel(tamModel, poModelResponse);
                
                //check if asset purchase line item already exists
                if (almAssetModelResponse.PurchaseLine != null)
                {
                    //update purchase order line item
                    var purchaseOrderLineItemModelResponse = SnowRestQueries.GetPurchaseOrderLineItem(almAssetModelResponse.PurchaseLine.Value);

                    if (CustomMasterUpdateAllowed.PurchaseOrderLineItemUpdateAllowed)
                    {
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. PurchaseOrderLineItem: {almAssetModelResponse.PurchaseLine.Value} update allowed but not necessary because only field PurchaseOrder is mapped.");
                    }
                    else
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. PurchaseOrderLineItem update method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                    }

                    var snowResponse = (SnowRootObject<T>)Convert.ChangeType(purchaseOrderLineItemModelResponse, typeof(SnowRootObject<T>));
                    return snowResponse;
                }
                else
                {
                    //create purchase order line item for asset and purchase order
                    if (CustomMasterUpdateAllowed.PurchaseOrderLineItemCreateAllowed)
                    {
                        var poLineItemResponse = SnowGlideRecord.AddOrUpdateGlideRecord<PurchaseOrderLineItemModelResponse, PurchaseOrderLineItemModel>(mappedPoLineItemModel, $"{inventarId}", null, ExternalKeyStoreSourceEnum.A1_TAM_Asset, inventarBereichId.ToString(), PostMethodEnum.POST);
                        if (poLineItemResponse.SnowTable != null)
                        {
                            Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Purchase Order Line Item: {poLineItemResponse.SnowTable.Number} with Purchase Order Number: {poModelResponse.Number} and Asset: {almAssetModelResponse.AssetTag} created.");
                            
                            //at least assign asset to purchase order line item
                            AlmAssetModel almAssetModel = new AlmAssetModel
                            {
                                PurchaseLineSysId = poLineItemResponse.SnowTable.SysId,
                                AssetTag = almAssetModelResponse.AssetTag
                            };
                            var snowAlmAssetModel = SnowGlideRecord.AddOrUpdateGlideRecord<AlmAssetModelResponse, AlmAssetModel>(almAssetModel, $"{inventarId}", $"{almAssetModel.AssetTag}", ExternalKeyStoreSourceEnum.A1_TAM_Asset, inventarBereichId.ToString(), PostMethodEnum.PUT,almAssetModelResponse.SysId);
                            if (snowAlmAssetModel != null && snowAlmAssetModel.SnowTable != null)
                            {
                                Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Purchase Order Line Item: {poLineItemResponse.SnowTable.Number} with Purchase Order Number: {poModelResponse.Number} assigned to Asset: {almAssetModelResponse.AssetTag}.");
                            }
                            else
                            {
                                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: Could not assign Purchase Order Line Item: {poLineItemResponse.SnowTable.Number} with Purchase Order Number: {poModelResponse.Number} to Asset: {almAssetModelResponse.AssetTag}.");
                            }

                            var snowResponse = (SnowRootObject<T>)Convert.ChangeType(poLineItemResponse, typeof(SnowRootObject<T>));
                            return snowResponse;
                        }
                    }
                    else
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. PurchaseOrderLineItem create method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                        return null;
                    }
                }
               

                return null;

            }
            catch (Exception ex)
            {
                incomingMsg.ProcessingMessage = ex.Message;
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}. {ex.InnerException}, InventarId: {inventarId}");
                throw;
            }

        }

        /// <summary>
        /// create or update receiving slip
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="R"></typeparam>
        /// <param name="tamModel"></param>
        /// <param name="inventarId"></param>
        /// <param name="inventarBereichId"></param>
        /// <param name="purchaseOrderModelResponse"></param>
        /// <param name="incomingMsg"></param>
        /// <returns></returns>
        private SnowRootObject<T> CreateOrUpdateReceivingSlip<T, R>(TamModel tamModel, in int inventarId, int? inventarBereichId, PurchaseOrderModelResponse purchaseOrderModelResponse, IncomingMsg incomingMsg)
        {
            try
            {
                //get receiving slip by purchase order sys_id
                ReceivingSlipModelResponse receivingSlipModelResponse = SnowRestQueries.GetReceivingSlip(purchaseOrderModelResponse.SysId);

                if (receivingSlipModelResponse != null && receivingSlipModelResponse.ReceivingSlipResponse.Any())
                {
                    if (CustomMasterUpdateAllowed.ReceivingSlipUpdateAllowed)
                    {
                        var mappedReceivingSlipModel = TamMapper.MapReceivingSlipModel(tamModel, inventarId);

                        //update existing receiving slip
                        var receivingSlipResponse = SnowGlideRecord.AddOrUpdateGlideRecord<ReceivingSlipResponse, ReceivingSlipModel>(mappedReceivingSlipModel, $"{inventarId}", null, ExternalKeyStoreSourceEnum.A1_TAM_Asset, inventarBereichId.ToString(), PostMethodEnum.PUT, receivingSlipModelResponse.ReceivingSlipResponse.FirstOrDefault().SysId);
                        if (receivingSlipResponse.SnowTable != null)
                        {
                            Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Receiving Slip: {receivingSlipResponse.SnowTable.Number} updated. Received(Lieferscheindatum): {receivingSlipResponse.SnowTable.Received}");
                        }

                        var snowResponse = (SnowRootObject<T>)Convert.ChangeType(receivingSlipResponse, typeof(SnowRootObject<T>));
                        return snowResponse;
                    }
                    else
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Receiving Slip update method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId} and purchase order: {purchaseOrderModelResponse.Number}'");
                        return null;
                    }
                }
                else
                {
                    if (CustomMasterUpdateAllowed.ReceivingSlipCreateAllowed)
                    {
                        var mappedReceivingSlipModel = TamMapper.MapReceivingSlipModel(tamModel, inventarId, purchaseOrderModelResponse.SysId);

                        //create existing receiving slip
                        var receivingSlipResponse = SnowGlideRecord.AddOrUpdateGlideRecord<ReceivingSlipResponse, ReceivingSlipModel>(mappedReceivingSlipModel, $"{inventarId}", null, ExternalKeyStoreSourceEnum.A1_TAM_Asset, inventarBereichId.ToString(), PostMethodEnum.POST);
                        if (receivingSlipResponse.SnowTable != null)
                        {
                            Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Receiving Slip: {receivingSlipResponse.SnowTable.Number} created with number: {receivingSlipResponse.SnowTable.Number} and Purchase Order: {receivingSlipResponse.SnowTable.PurchaseOrder.Value}");
                        }

                        var snowResponse = (SnowRootObject<T>)Convert.ChangeType(receivingSlipResponse, typeof(SnowRootObject<T>));
                        return snowResponse;
                    }
                    else
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Create Receiving Slip method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId} and purchase order: {purchaseOrderModelResponse.Number}'");
                        return null;
                    }

                }
                
            }
            catch (Exception ex)
            {
                incomingMsg.ProcessingMessage = ex.Message;
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}. {ex.InnerException}, InventarId: {inventarId}");
                throw;
            }

        }

        /// <summary>
        /// create or update receiving slip line
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="R"></typeparam>
        /// <param name="tamModel"></param>
        /// <param name="inventarId"></param>
        /// <param name="inventarBereichId"></param>
        /// <param name="receivingSlipModelResponse"></param>
        /// <param name="poLineItemResponse"></param>
        /// <param name="incomingMsg"></param>
        /// <returns></returns>
        private SnowRootObject<T> CreateOrUpdateReceivingSlipLine<T, R>(TamModel tamModel, in int inventarId, int? inventarBereichId, AlmAssetModelResponse almAssetModelResponse, ReceivingSlipResponse receivingSlipModelResponse, PurchaseOrderLineItemModelResponse poLineItemResponse, IncomingMsg incomingMsg)
        {
            try
            {

                //get or create purchase order
                var mappedRecSlipLineModel = TamMapper.MapReceivingSlipLineModel(tamModel, inventarId, almAssetModelResponse, receivingSlipModelResponse, poLineItemResponse);

                //check if asset receiving line already exists
                if (almAssetModelResponse.ReceivingLine != null)
                {
                    //update receiving line
                    var recSlipLineModelResponse = SnowRestQueries.GetReceivingLine(almAssetModelResponse.ReceivingLine.Value);
                    
                    if (CustomMasterUpdateAllowed.ReceivingSlipLineUpdateAllowed)
                    {
                        var recSlipLineResponse = SnowGlideRecord.AddOrUpdateGlideRecord<ReceivingSlipLineModelResponse, ReceivingSlipLineModel>(mappedRecSlipLineModel, $"{inventarId}", null, ExternalKeyStoreSourceEnum.A1_TAM_Asset, inventarBereichId.ToString(), PostMethodEnum.PUT, almAssetModelResponse.ReceivingLine.Value);
                        if (recSlipLineResponse.SnowTable != null)
                        {
                            Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Receiving Line: {recSlipLineModelResponse.SnowTable.Number} update allowed.");
                            var snowResponse = (SnowRootObject<T>)Convert.ChangeType(recSlipLineModelResponse, typeof(SnowRootObject<T>));
                            return snowResponse;
                        }
                    }
                    else
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Receiving Line update method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                        return null;
                    }
                    
                }
                else
                {
                    //create receiving slip line item for asset and receiving slip
                    if (CustomMasterUpdateAllowed.ReceivingSlipLineCreateAllowed)
                    {
                        var recSlipLineResponse = SnowGlideRecord.AddOrUpdateGlideRecord<ReceivingSlipLineModelResponse, ReceivingSlipLineModel>(mappedRecSlipLineModel, $"{inventarId}", null, ExternalKeyStoreSourceEnum.A1_TAM_Asset, inventarBereichId.ToString(), PostMethodEnum.POST);
                        if (recSlipLineResponse.SnowTable != null)
                        {
                            if (recSlipLineResponse.SnowTable.PurchaseLine == null)
                            {
                                if (!CustomMasterUpdateAllowed.PurchaseOrderLineItemCreateAllowed)
                                {
                                    Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}: Receiving Slip Line: {recSlipLineResponse.SnowTable.Number} with Asset: {almAssetModelResponse.AssetTag} created. But Purchase Order Line is not assigned because Purchase Order Line creation ist not allowed.");
                                }
                            }
                            else
                            {
                                Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Receiving Slip Line: {recSlipLineResponse.SnowTable.Number} with Purchase Order Line SysId: {recSlipLineResponse.SnowTable.PurchaseLine.Value} and Asset: {almAssetModelResponse.AssetTag} created.");
                            }



                            //at least assign asset to receiving slip line
                            AlmAssetModel almAssetModel = new AlmAssetModel();
                            almAssetModel.AssetTag = almAssetModelResponse.AssetTag;
                            
                            if (almAssetModelResponse.AssignedTo != null)
                            {
                                almAssetModel.AssignedToSysId = almAssetModelResponse.AssignedTo.Value;
                            }

                            if (recSlipLineResponse.SnowTable != null)
                            {
                                almAssetModel.ReceivingLineSysId = recSlipLineResponse.SnowTable.SysId;
                            }

                            if (almAssetModelResponse.Company != null)
                            {
                                almAssetModel.CompanySysId = almAssetModelResponse.Company.Value;
                            }

                            if (almAssetModelResponse.SerialNumber != null)
                            {
                                almAssetModel.SerialNumber = almAssetModelResponse.SerialNumber;
                            }

                            if (almAssetModelResponse.Model != null)
                            {
                                almAssetModel.ModelSysId = almAssetModelResponse.Model.Value;
                            }

                            if (almAssetModelResponse.CostCenter != null)
                            {
                                almAssetModel.CostCenterSysId = almAssetModelResponse.CostCenter.Value;
                            }

                            if (almAssetModelResponse.SupportGroup != null)
                            {
                                almAssetModel.SupportGroupSysId = almAssetModelResponse.SupportGroup.Value;
                            }
                                
                            var snowAlmAssetModel = SnowGlideRecord.AddOrUpdateGlideRecord<AlmAssetModelResponse, AlmAssetModel>(almAssetModel, $"{inventarId}", $"{almAssetModel.AssetTag}", ExternalKeyStoreSourceEnum.A1_TAM_Asset, inventarBereichId.ToString(), PostMethodEnum.PUT, almAssetModelResponse.SysId);
                            if (snowAlmAssetModel != null && snowAlmAssetModel.SnowTable != null)
                            {
                                Log.Info($"{MethodBase.GetCurrentMethod()?.Name}: Receiving Slip Line: {recSlipLineResponse.SnowTable.Number} with Purchase Order Line SysId: {recSlipLineResponse.SnowTable.PurchaseLine.Value} assigned to Asset: {almAssetModelResponse.AssetTag}.");
                            }
                            else
                            {
                                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: Could not assign Receiving Line: {recSlipLineResponse.SnowTable.Number} with Purchase Order Line SysId: {recSlipLineResponse.SnowTable.PurchaseLine.Value} to Asset: {almAssetModelResponse.AssetTag}.");
                            }

                            var snowResponse = (SnowRootObject<T>)Convert.ChangeType(recSlipLineResponse, typeof(SnowRootObject<T>));
                            return snowResponse;
                        }
                    }
                    else
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Receiving Slip Line create method not allowed for TAM customer '{CustomMasterUpdateAllowed.CustomerId}'");
                        return null;
                    }
                }


                return null;

            }
            catch (Exception ex)
            {
                incomingMsg.ProcessingMessage = ex.Message;
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {ex.Message}. {ex.InnerException}, InventarId: {inventarId}");
                throw;
            }

        }

        /// <summary>
        /// Get default location
        /// </summary>
        /// <param name="tamModel"></param>
        /// <returns></returns>
        private string MapTamDefaultToCompanyLocation(TamModel tamModel)
        {
            var user = tamModel.GetBenutzer;

            if (user == null) return null;

            int benutzerId = tamModel.GetBenutzer.id;
            string userName = tamModel.GetBenutzer?.uid.Split(@"\").Last();

            ExternalKeyStoreModel eksSysUser = SnowRestQueries.GetExternalKeyMapping($"{benutzerId}", ExternalKeyStoreSourceEnum.A1_TAM_User);
            if (!eksSysUser.KeyStoreObjectFound)
            {
                eksSysUser = SnowRestQueries.GetExternalKeyMapping(userName, ExternalKeyStoreSourceEnum.A1_CD_Person);
            }

            if (eksSysUser.KeyStoreObjectFound)
            {
                //user sys_id
                var snowUser = SnowRestQueries.GetSnowUserLocation(eksSysUser.TargetRecordSysId);
                if (snowUser != null && snowUser.Location != null)
                {
                    return snowUser.Location.Value;
                }
            }

            return null;
        }
        
        /// <summary>
        /// add or update SAP Material number in KeyStore and reference to asset
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="modelSysId"></param>
        private void AddOrUpdateSapMaterialNumber(TamModel tamModel, string modelSysId)
        {
            try
            {
                var tamGeraet = tamModel.GetGeraet;
                if (tamGeraet != null && !string.IsNullOrWhiteSpace(tamGeraet.beschreibung) && tamGeraet.beschreibung.Contains("SAP Mat"))
                {
                    
                    string pattern18 = @"\b\d{18}\b"; // Sucht nach einer 18-stelligen Zahl

                    Match match18 = Regex.Match(tamGeraet.beschreibung, pattern18);

                    if (match18.Success)
                    {
                        
                        string extractedSapNumber = match18.Value.Trim();
                        if (extractedSapNumber.StartsWith("00000000"))
                        {
                            extractedSapNumber = extractedSapNumber.Remove(0, 8);
                        }

                        ExternalKeyStoreModel eksSapNumber = SnowRestQueries.GetExternalKeyMapping(extractedSapNumber, ExternalKeyStoreSourceEnum.SAP_Materialnummer);
                        if (!eksSapNumber.KeyStoreObjectFound)
                        {
                            ExternalKeyStoreModel eksResult = SnowRestQueries.CreateExternalKeyMappingByTargetSysId(extractedSapNumber, ExternalKeyStoreSourceEnum.SAP_Materialnummer, extractedSapNumber, extractedSapNumber, modelSysId, "cmdb_hardware_product_model");
                            Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Added SAP Material number:{extractedSapNumber} for Hardware Model:{modelSysId} and Inventar: {tamModel?.Inventar?.id}.");
                        }
                    }
                    else
                    {
                        string pattern10 = @"\b\d{10}\b"; // Sucht nach einer 10-stelligen Zahl
                        
                        Match match10 = Regex.Match(tamGeraet.beschreibung, pattern10);

                        if (match10.Success)
                        {
                            string extractedSapNumber = match10.Value.Trim();

                            ExternalKeyStoreModel eksSapNumber = SnowRestQueries.GetExternalKeyMapping(extractedSapNumber, ExternalKeyStoreSourceEnum.SAP_Materialnummer);
                            if (!eksSapNumber.KeyStoreObjectFound)
                            {
                                ExternalKeyStoreModel eksResult = SnowRestQueries.CreateExternalKeyMappingByTargetSysId(extractedSapNumber, ExternalKeyStoreSourceEnum.SAP_Materialnummer, extractedSapNumber, extractedSapNumber, modelSysId, "cmdb_hardware_product_model");
                                Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Added SAP Material number:{extractedSapNumber} for Hardware Model:{modelSysId} and Inventar: {tamModel?.Inventar?.id}.");
                            }
                        }
                        else
                        {
                            Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Could not create or update KeyStore mapping for SAP Material number and Asset for inventar: {tamModel?.Inventar?.id}. Gerät Beschreibung: {tamGeraet.beschreibung}");
                        }
                    } 

                }
            }
            catch (Exception e)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Could not create or update KeyStore mapping for SAP Material number and Asset for inventar: {tamModel?.Inventar?.id}. Error: {e.InnerException}");
            }
            
        }
    }
}