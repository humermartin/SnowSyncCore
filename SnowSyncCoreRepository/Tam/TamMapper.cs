using log4net;
using Newtonsoft.Json;
using SnowSyncCoreRepository.Enums;
using SnowSyncCoreRepository.SnowConnector;
using SnowSyncCoreRepository.SnowKeyModels.RequestModels;
using SnowSyncCoreRepository.SnowExternalKeyStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.SnowKeyModels.ResponseModels;
using SnowApiClient = SnowSyncCoreRepository.SnowConnector.SnowApiClient;
using Utils = SnowSyncCoreRepository.SnowConnector.Utils;

namespace SnowSyncCoreRepository.Tam
{
    public class TamMapper
    {
        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);

        /// <summary>
        /// tam mapper constructor
        /// </summary>
        /// <param name="snowInstance"></param>
        public TamMapper(Data.Models.InstanceSettings snowInstance, SnowRestQueries snowRestQueries)
        {
            InstanzSettings = snowInstance;
            SnowRestQueries = snowRestQueries;
        }

        /// <summary>
        /// Gets or sets the snow instance
        /// </summary>
        private Data.Models.InstanceSettings InstanzSettings { get; set; }

        /// <summary>
        /// Gets or sets the snow rest queries
        /// </summary>
        private SnowRestQueries SnowRestQueries { get; set; }

        /// <summary>
        /// map tam benutzer to snow sys_user
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="benutzerId"></param>
        /// <param name="eksCostCenter"></param>
        /// <param name="eksLocation"></param>
        /// <returns></returns>
        public SysUser MapSysUser(TamModel tamModel, int benutzerId, ExternalKeyStoreModel eksCostCenter, ExternalKeyStoreModel eksLocation)
        {
            var tamUser = tamModel.Tam.GetBenutzer(benutzerId);
            SysUser snowUser = new SysUser();
            
            //u_academic_title
            snowUser.AcademicTitle = tamUser.titel;
            
            //active
            snowUser.Active = tamUser.anzeigen != null && (bool)tamUser.anzeigen;
            
            //phone
            snowUser.Phone = tamUser.telefon_fest;
            
            //company
            snowUser.CompanySysId = GetTamCoreCompanyMappingSysId(tamUser.bereich_id);
            
            //cost_center
            if (eksCostCenter != null && !string.IsNullOrWhiteSpace(eksCostCenter.TargetRecordSysId))
            {
                snowUser.CostCenterSysId = eksCostCenter.TargetRecordSysId;
            }

            //company visibility
            snowUser.CompanyVisibilityType = "by companies";
            
            //eamil
            snowUser.Email = tamUser.email;

            //employee_number
            snowUser.EmployeeNumber = tamUser.personal_nr;

            //u_fax_phone
            snowUser.FaxPhone = tamUser.fax;

            //first_name
            snowUser.FirstName = tamUser.vorname;

            //preffered_language
            snowUser.PreferredLanguage = tamUser.sprache;

            //last_name
            snowUser.LastName = tamUser.nachname;

            //location
            if (eksLocation != null && !string.IsNullOrWhiteSpace(eksLocation.TargetRecordSysId))
            {
                snowUser.LocationSysId = eksLocation.TargetRecordSysId;
            }

            //mobile_phone
            snowUser.MobilePhone = tamUser.telefon_mobil;

            //u_room_number
            snowUser.RoomNumber = $"{tamUser.standort_stock} {tamUser.standort_zimmer}";

            //user_name
            snowUser.UserName = tamUser.uid.Split(@"\").Last();

            return snowUser;
        }

        /// <summary>
        /// map tam kostenstelle to snow cmn_cost_center
        /// </summary>
        /// <param name="tamKostenstelle"></param>
        /// <param name="costCenterManager"></param>
        /// <returns></returns>
        public CostCenter MapCostCenter(TamAccess.tamKostenstelle tamKostenstelle, ExternalKeyStoreModel costCenterManager)
        {
            CostCenter costCenterModel = new CostCenter();
            {
                //account_number
                costCenterModel.AccountNumber = tamKostenstelle.nummer;

                //active
                costCenterModel.Active = tamKostenstelle.anzeigen != null && (bool)tamKostenstelle.anzeigen; 
                
                //company
                costCenterModel.CompanySysId = GetTamCoreCompanyMappingSysId(tamKostenstelle.bereich_id);

                //manager
                if (costCenterManager != null)
                {
                    costCenterModel.ManagerSysId = costCenterManager.TargetRecordSysId;
                }

                //name
                costCenterModel.Name = Utils.ParseStringRegex(tamKostenstelle.bezeichnung);

                //valid_from
                costCenterModel.ValidFrom = tamKostenstelle.gueltig_ab;

                //valid_to
                costCenterModel.ValidTo = tamKostenstelle.gueltig_bis;
                
                costCenterModel.AccountingArea = tamKostenstelle.kurzbezeichnung;
            };
            return costCenterModel;
        }

        /// <summary>
        /// map tam standort to snow cmn_location
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="standortId"></param>
        /// <returns></returns>
        public Location MapLocation(TamModel tamModel, int standortId)
        {
            var tamStandort = tamModel.Tam.GetStandort(standortId);
            string shortCountryName = string.Empty;

            Location mappedLocation = new Location();

            //active
            mappedLocation.Active = tamStandort.anzeigen != null && (bool)tamStandort.anzeigen;

            //country code
            var tamCountry = tamModel.Tam.GetLocationCountry(standortId);
            if (tamCountry != null && !string.IsNullOrWhiteSpace(tamCountry.bezeichnung_kurz))
            {
                CoreCountryResponse coreCountryResponse = SnowRestQueries.GetSnowCountry(tamCountry.bezeichnung_kurz);

                if (coreCountryResponse != null)
                {
                    mappedLocation.CountryCode = coreCountryResponse.CoreCountryModel.First().SysId;
                    
                    switch (tamCountry.bezeichnung_kurz)
                    {
                        case "AT":
                            shortCountryName = "A";
                            break;

                        case "BA":
                            shortCountryName = "BIH";
                            break;

                        case "BE":
                            shortCountryName = "B";
                            break;

                        case "BG":
                            shortCountryName = "BG";
                            break;

                        case "BY":
                            shortCountryName = "BLR";
                            break;

                        case "BM":
                            shortCountryName = "BMU";
                            break;

                        case "CA":
                            shortCountryName = "CDN";
                            break;

                        case "CH":
                            shortCountryName = "CH";
                            break;

                        case "CZ":
                            shortCountryName = "CZ";
                            break;

                        case "DE":
                            shortCountryName = "D";
                            break;

                        case "FI":
                            shortCountryName = "FIN";
                            break;

                        case "LI":
                            shortCountryName = "FL";
                            break;

                        case "FR":
                            shortCountryName = "F";
                            break;

                        case "HR":
                            shortCountryName = "HR";
                            break;
                        
                        case "IE":
                            shortCountryName = "IRE";
                            break;

                        case "IT":
                            shortCountryName = "I";
                            break;
                    }
                    
                }
            }
            else
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Not possible to set 'country_code' on location table for standortId: {standortId}. tamCountry delivers no isoShort value. InventarId: {tamModel.Inventar.id}");
            }
            
            //city
            mappedLocation.City = tamStandort.ort;
            
            //name
            mappedLocation.Name = !string.IsNullOrWhiteSpace(shortCountryName) ? $"{shortCountryName} {tamStandort.plz} {tamStandort.ort}, {tamStandort.anschrift}" : $"{tamStandort.plz} {tamStandort.ort}, {tamStandort.anschrift}";
            
            //street
            mappedLocation.Street = tamStandort.anschrift;

            //plz
            mappedLocation.Zip = tamStandort.plz;

            return mappedLocation;
        }
        
        /// <summary>
        /// map tam geraet type to snow cmdb_model_category
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="geraetTypId"></param>
        /// <param name="bereichId"></param>
        /// <returns></returns>
        public SnowKeyModels.RequestModels.ModelCategory MapModelCategory(TamModel tamModel, in int geraetTypId, in int bereichId)
        {
            var tamGeraetType = tamModel.Tam.GetGeraetTyp(geraetTypId);
            SnowKeyModels.RequestModels.ModelCategory mappedModelCategory = new SnowKeyModels.RequestModels.ModelCategory();

            //name
            mappedModelCategory.Name = tamGeraetType.bezeichnung;

            //product_model_class
            mappedModelCategory.ProductModelClass = tamGeraetType.gruppe;
            
            return mappedModelCategory;
        }

        /// <summary>
        /// map tam geraet from type hardware to snow cmdb_hardware_product_model
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="geraetId"></param>
        /// <param name="bereichId"></param>
        /// <param name="eksModelCategory"></param>
        /// <param name="customerMasterDataUpdate"></param>
        /// <returns></returns>
        public HardwareModel MapHardwareModel(TamModel tamModel, in int geraetId, in int bereichId, ExternalKeyStoreModel eksModelCategory, CustomerMasterDataUpdate customerMasterDataUpdate)
        {
            var tamHardware = tamModel.Tam.GetGeraet(geraetId);
            
            HardwareModel mappedHardwareModel = new HardwareModel();

            //comments
            mappedHardwareModel.Comments = tamHardware.beschreibung;

            //description
            mappedHardwareModel.Description = tamHardware.bezeichnung;

            //manufacterer
            mappedHardwareModel.ManufacturerSysId = GetOrCreateCoreCompany(tamHardware.firma, tamModel.Inventar.id, geraetId, customerMasterDataUpdate);

            //company
            mappedHardwareModel.CompanySysId = GetTamCoreCompanyMappingSysId(tamHardware.bereich_id);

            //cmdb_model_category
            if (eksModelCategory != null && !string.IsNullOrWhiteSpace(eksModelCategory.TargetRecordSysId))
            {
                mappedHardwareModel.CmdbModelCategoryList = eksModelCategory.TargetRecordSysId;
            }

            //model_number
            mappedHardwareModel.ModelNumber = tamHardware.modell;

            //name
            if (eksModelCategory != null && (eksModelCategory.ExternalKey.Equals("33") || eksModelCategory.ExternalKey.Equals("133")))
            {
                //set concatenated name for model categories Tools & Measurement(33, 133)
                mappedHardwareModel.Name = $"{tamHardware?.firma} {tamHardware?.type} {tamHardware?.familie} ";
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(tamHardware.kurzbezeichnung))
                {
                    mappedHardwareModel.Name = !tamHardware.kurzbezeichnung.Equals(tamHardware.firma) ? tamHardware.kurzbezeichnung : $"{tamHardware.kurzbezeichnung} {tamHardware.type}";
                }
                else
                {
                    mappedHardwareModel.Name = $"{tamHardware?.firma} {tamHardware?.familie} {tamHardware?.type}";
                }
            }
            
            //short_description
            mappedHardwareModel.ShortDescription = mappedHardwareModel.Name;

            return mappedHardwareModel;
        }

        /// <summary>
        /// map tam geraet from type software to snow cmdb_software_product_model
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="geraetId"></param>
        /// <param name="bereichId"></param>
        /// <param name="eksModelCategory"></param>
        /// <param name="customerMasterDataUpdate"></param>
        /// <returns></returns>
        public SoftwareModel MapSoftwareModel(TamModel tamModel, in int geraetId, in int bereichId, ExternalKeyStoreModel eksModelCategory, CustomerMasterDataUpdate customerMasterDataUpdate)
        {
            var tamSoftware = tamModel.Tam.GetGeraet(geraetId);

            SoftwareModel mappedSoftwareModel = new SoftwareModel();

            //comments
            mappedSoftwareModel.Comments = tamSoftware.beschreibung;

            //description
            mappedSoftwareModel.Description = tamSoftware.bezeichnung;

            //manufacterer
            mappedSoftwareModel.ManufacturerSysId = GetOrCreateCoreCompany(tamSoftware.firma, tamModel.Inventar.id, geraetId, customerMasterDataUpdate);
            
            //cmdb_model_category
            if (eksModelCategory != null && !string.IsNullOrWhiteSpace(eksModelCategory.TargetRecordSysId))
            {
                mappedSoftwareModel.CmdbModelCategoryList = eksModelCategory.TargetRecordSysId;
            }

            //model_number
            mappedSoftwareModel.ModelNumber = tamSoftware.modell;

            //name
            if (!string.IsNullOrWhiteSpace(tamSoftware.kurzbezeichnung))
            {
                mappedSoftwareModel.Name = !tamSoftware.kurzbezeichnung.Equals(tamSoftware.firma) ? tamSoftware.kurzbezeichnung : $"{tamSoftware.kurzbezeichnung} {tamSoftware.type}";
            }
            else
            {
                mappedSoftwareModel.Name = $"{tamSoftware?.firma} {tamSoftware?.familie} {tamSoftware?.type}";
            }

            //short_description
            mappedSoftwareModel.ShortDescription = mappedSoftwareModel.Name;

            return mappedSoftwareModel;
        }

        /// <summary>
        /// map tam lager to snow stockroom
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="lagerId"></param>
        /// <returns></returns>
        public StockRoom MapStockRoom(TamModel tamModel, int lagerId)
        {
            var tamLager = tamModel.Tam.GetLager(lagerId);

            StockRoom mappedStockRoomModel = new StockRoom();

            if (tamLager == null)
            {
                return null;
            }

            //name
            if (!string.IsNullOrWhiteSpace(tamLager.bezeichnung))
            {
                mappedStockRoomModel.Name = tamLager.bezeichnung;
            }
            
            //location
            ExternalKeyStoreModel eksLocation = SnowRestQueries.GetExternalKeyMapping($"{tamLager.standort_id}", ExternalKeyStoreSourceEnum.A1_TAM_Location);
            if (eksLocation.KeyStoreObjectFound && !string.IsNullOrWhiteSpace(eksLocation.TargetRecordSysId))
            {
                mappedStockRoomModel.LocationSysId = eksLocation.TargetRecordSysId;
            }

            //manager
            ExternalKeyStoreModel eksUser = SnowRestQueries.GetExternalKeyMapping($"{tamLager.benutzer_id}", ExternalKeyStoreSourceEnum.A1_TAM_User);
            if (eksUser != null)
            {
                if (eksUser.KeyStoreObjectFound && !string.IsNullOrWhiteSpace(eksUser.TargetRecordSysId))
                {
                    mappedStockRoomModel.ManagerSysId = eksUser.TargetRecordSysId;
                }
            }
            

            return mappedStockRoomModel;
        }

        /// <summary>
        /// map tam inventar to snow alm_asset
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="inventarId"></param>
        /// <param name="inventarBereichId"></param>
        /// <param name="eksSysUser"></param>
        /// <param name="eksCostCenter"></param>
        /// <param name="eksLocation"></param>
        /// <param name="productModelSysId"></param>
        /// <param name="eksModelCat"></param>
        /// <param name="eksStockRoom"></param>
        /// <returns></returns>
        public AlmAssetModel MapAlmAssetModel(TamModel tamModel, in int inventarId, int? inventarBereichId, ExternalKeyStoreModel eksSysUser, ExternalKeyStoreModel eksCostCenter, ExternalKeyStoreModel eksLocation, string productModelSysId, ExternalKeyStoreModel eksModelCat, ExternalKeyStoreModel eksStockRoom)
        {
            AlmAssetModel mappedAlmAssetModel = new AlmAssetModel();
            ModelCategoryResponse modelCategory = null;

            var inventar = tamModel.Tam.GetInventar(inventarId);
            var inventarAv = tamModel.Tam.GetInventarAv(inventarId);
            var invBookingClass = tamModel.Tam.GetTamClassificationLastBookTime(inventarId);

            if (eksModelCat != null && !string.IsNullOrWhiteSpace(eksModelCat.TargetRecordSysId))
            {
                modelCategory = SnowRestQueries.GetModelCategory(eksModelCat.TargetRecordSysId);
            }

            //asset_tag - use inventar_nr - if not exist set empty string
            if (!string.IsNullOrWhiteSpace(inventar.inventar_nr))
            {
                mappedAlmAssetModel.AssetTag = inventar.inventar_nr;
            }
            else
            {
                mappedAlmAssetModel.AssetTag = "";
            }
            
            //asset_source
            mappedAlmAssetModel.AssetSource = "TAM REST Interface";
            
            //assigned_to
            var assetIsAssignedToDepartment = tamModel.Tam.InventarAssignedToOrgUnit(inventar.benutzer_id);
            if (assetIsAssignedToDepartment)
            {
                //asset is assigned to department - set assignedTo empty
                Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Asset assigned to Department.");
                mappedAlmAssetModel.AssignedToSysId = "";
            }
            else
            {
                if (eksSysUser != null && !string.IsNullOrWhiteSpace(eksSysUser.TargetRecordSysId))
                {
                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Asset assigned to: {eksSysUser.InternalDv}");
                    mappedAlmAssetModel.AssignedToSysId = eksSysUser.TargetRecordSysId;
                }
            }

            //department
            if (eksSysUser != null)
            {
                if (assetIsAssignedToDepartment)
                {
                    //get TAM OrgUnit and assign it to department
                    if (inventar.benutzer_id != null)
                    {
                        var tamUser = tamModel.Tam.GetBenutzer(inventar.benutzer_id.Value);
                        if (tamUser != null && !string.IsNullOrWhiteSpace(tamUser.OrgUnitNumber))
                        {
                            ExternalKeyStoreModel eksOrgUnit = SnowRestQueries.GetExternalKeyMapping(tamUser.OrgUnitNumber, ExternalKeyStoreSourceEnum.A1_CD_OrgUnit);
                            if (eksOrgUnit != null && eksOrgUnit.KeyStoreObjectFound)
                            {
                                mappedAlmAssetModel.DepartmentSysId = eksOrgUnit.TargetRecordSysId;
                                Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Asset mapped to OrgUnit: {tamUser.OrgUnitNumber}, {tamUser.nachname}.");
                            }
                            else
                            {
                                Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. KeyStore mapping for TAM OrgUnit: {tamUser.OrgUnitNumber}, {tamUser.nachname} not found.");
                            }
                        }
                    }
                    
                }
                else
                {
                    // set users department
                    var snowUser = SnowRestQueries.GetSysUserBySysId(eksSysUser.TargetRecordSysId);
                    if (snowUser != null && snowUser.Results.Any())
                    {
                        if (snowUser.Results[0].Department != null)
                        {
                            mappedAlmAssetModel.DepartmentSysId = snowUser.Results[0].Department.Value;
                        }
                    }
                }
                
            }
            else
            {
                //Check for PseudoUser department mapping
                if (inventar.benutzer_id != null)
                {
                    ExternalKeyStoreModel eksUser = SnowRestQueries.GetExternalKeyMapping($"{inventar.benutzer_id}", ExternalKeyStoreSourceEnum.A1_TAM_User);
                    if (eksUser != null && eksUser.KeyStoreObjectFound && eksUser.TargetTable == "cmn_department")
                    {
                        //asset is assigned to department - set assignedTo empty and pseudo user department mapping
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Asset assigned to PseudoUsers's Department. {eksUser.TargetRecordSysId}");
                        mappedAlmAssetModel.DepartmentSysId = eksUser.TargetRecordSysId;
                        mappedAlmAssetModel.AssignedToSysId = "";
                    }
                }
                else
                {
                    Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Not possible to set Asset User/Department because of empty Inventar-User in TAM Inventar: {inventar.id}");
                }
                
            }
            
            //checked_in
            mappedAlmAssetModel.CheckedIn = inventar.inbetrieb_datum;


            mappedAlmAssetModel.Comments = inventar.bemerkung;

            //company
            mappedAlmAssetModel.CompanySysId = GetTamCoreCompanyMappingSysId((int)inventarBereichId);

            //cost
            mappedAlmAssetModel.Cost = inventar.kosten.ToString();

            //cost_center
            if (eksCostCenter != null && !string.IsNullOrWhiteSpace(eksCostCenter.TargetRecordSysId))
            {
                mappedAlmAssetModel.CostCenterSysId = eksCostCenter.TargetRecordSysId;
            }
            
            //depriciation_date
            mappedAlmAssetModel.DepreciationEffectiveDate = inventar.abschreibungsstart;

            //hostname
            mappedAlmAssetModel.HostName = inventar.hostname;

            //location
            if (eksLocation != null && !string.IsNullOrWhiteSpace(eksLocation.TargetRecordSysId))
            {
                mappedAlmAssetModel.LocationSysId = eksLocation.TargetRecordSysId;
            }

            //model
            if (!string.IsNullOrWhiteSpace(productModelSysId))
            {
                mappedAlmAssetModel.ModelSysId = productModelSysId;

                //u_manufacturer_model
                mappedAlmAssetModel.ManufacturerModelSysId = productModelSysId;
            }
            

            //model_category
            if (eksModelCat != null && !string.IsNullOrWhiteSpace(eksModelCat.TargetRecordSysId))
            {
                mappedAlmAssetModel.ModelCategorySysId = eksModelCat.TargetRecordSysId;
            }

            //delivery_date
            if (inventar.liefer_datum.HasValue)
            {
                mappedAlmAssetModel.DeliveryDate = inventar.liefer_datum.Value.Date;
            }
            
            //parent asset
            if (inventar.parent_id != null && inventar.parent_id > 0)
            {
                mappedAlmAssetModel.ParentSysId = GetParentInventarAsset((int)inventar.parent_id);
            }
            
            //po_number
            mappedAlmAssetModel.PoNumber = inventar.Abrufnummer;

            //quantity
            mappedAlmAssetModel.Quantity = 1;

            //serial_number
            mappedAlmAssetModel.SerialNumber = inventar.serien_nr;

            //install_status 
            var invStatus = GetInvStatusMapping(inventar.inv_status_id, "de");
            if (invStatus != null)
            {
                //installStatus
                mappedAlmAssetModel.InstallStatus = (int)invStatus.FirstOrDefault().Key;
                if (mappedAlmAssetModel.InstallStatus.Value == 6)
                {
                    //in stock = clear department
                    mappedAlmAssetModel.DepartmentSysId = "";
                }

                //subStatus
                mappedAlmAssetModel.Substatus = invStatus.FirstOrDefault().Value;

            }

            //booking date
            if (invStatus != null && invStatus.FirstOrDefault().Key == SnowAssetInstallStatus.InUse)
            {
                var bookingDate = tamModel.Tam.GetInvBookingDate(inventar.id);
            }

            //stockroom
            if (eksStockRoom != null && !string.IsNullOrWhiteSpace(eksStockRoom.TargetRecordSysId))
            {
                mappedAlmAssetModel.StockroomSysId = eksStockRoom.TargetRecordSysId;
            }

            //inventur datum
            if (inventar.inventur_datum != null)
            {
                mappedAlmAssetModel.InventoryDate = inventar.inventur_datum;
            }
            
            //inventur status
            switch (inventar.inventur_status)
            {
                case 0:
                    mappedAlmAssetModel.InventoryState = "rejected";
                    break;

                case 1:
                    mappedAlmAssetModel.InventoryState = "approved";
                    break;

                case -1:
                    mappedAlmAssetModel.InventoryState = "running";
                    break;

                case null:
                    mappedAlmAssetModel.InventoryState = string.Empty;
                    break;
            }

            //Inventory confirmed by
            if (inventar.inventur_benutzer_id != null)
            {
                try
                {
                    var eksInventurUser = SnowRestQueries.GetExternalKeyMapping($"{inventar.inventur_benutzer_id}", ExternalKeyStoreSourceEnum.A1_TAM_User);
                    if (eksInventurUser.KeyStoreObjectFound)
                    {
                        mappedAlmAssetModel.InventoryConfirmedBy = eksInventurUser.TargetRecordSysId;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"{MethodBase.GetCurrentMethod().Name}. Error mapping InventoryConfirmedBy: {ex.Message}");
                }
                
            }

            //gl_account
            mappedAlmAssetModel.GlAccount = inventar.anlagen_nr;

            //investment relevant
            if (inventar.sap_anlagenrelevant.HasValue)
            {
                mappedAlmAssetModel.InvestmentRelevant = inventar.sap_anlagenrelevant.Value;
            }

            //salvage value
            if (inventarAv?.Buchwert != null)
            {
                string buchWert = Regex.Replace(inventarAv?.Buchwert, @"\s", "");
                mappedAlmAssetModel.SalvageValue = buchWert;
            }

            //assigned manually
            if (inventar.klassifizierung_datum.HasValue)
            {
                mappedAlmAssetModel.AssignedManually = inventar.klassifizierung_datum.Value.AddHours(-2);
            }

            if (invBookingClass != null)
            {
                //assigned date
                if (invBookingClass.LastBookingDate.HasValue)
                {
                    mappedAlmAssetModel.AssignedDate = invBookingClass.LastBookingDate.Value.AddHours(-2);
                }
                
                //u_mobile_category
                if (invBookingClass.ClassificationId != null && invBookingClass.ClassificationId > 0)
                {
                    var eksMobileDeviceCategory = SnowRestQueries.GetExternalKeyMapping($"{invBookingClass.ClassificationId}", ExternalKeyStoreSourceEnum.A1_TAM_Mobile_Category);
                    if (eksMobileDeviceCategory.KeyStoreObjectFound)
                    {
                        mappedAlmAssetModel.MobilesCategory = eksMobileDeviceCategory.TargetRecordSysId;
                    }
                }
            }
            
            //asset_function
            try
            {
                if (modelCategory != null && modelCategory.CmdbCiClass.Equals("cmdb_ci_pc_hardware"))
                {
                    var classification = tamModel.Tam.GetAssetClassification(inventar.id);

                    if (classification != null)
                    {
                        mappedAlmAssetModel.AssetFunction = classification.AssetFunction;
                        mappedAlmAssetModel.ClassificationReason = classification.Reason;
                        Log.Info($"{MethodBase.GetCurrentMethod().Name}. Asset: {mappedAlmAssetModel.AssetTag} mapped to AssetFunction: {classification.AssetFunction}. Inventar: {inventar.id}");
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"{MethodBase.GetCurrentMethod().Name}. Error mapping AssetFunction for Inventar: {inventar.id}. Error: {ex.Message}");
            }

            //sys_class_name
            if (modelCategory != null && !string.IsNullOrWhiteSpace(modelCategory.AssetClass))
            {
                mappedAlmAssetModel.SysClassName = modelCategory.AssetClass;
            }

            return mappedAlmAssetModel;

        }

        /// <summary>
        /// map SAP purchase order number to snow proc_po
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="inventarId"></param>
        /// <returns></returns>
        public PurchaseOrderModel MapPurchaseOrderModel(TamModel tamModel, int inventarId)
        {
            PurchaseOrderModel mappedPurchaseOrderModel = new PurchaseOrderModel();
            var inventar = tamModel.Tam.GetInventar(inventarId);
            
            //SAP abrufnummer
            mappedPurchaseOrderModel.PurchaseOrderNumber = inventar.Abrufnummer;
            
            return mappedPurchaseOrderModel;

        }

        /// <summary>
        /// map to snow proc_po_item
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="poModelResponse"></param>
        /// <returns></returns>
        public PurchaseOrderLineItemModel MapPurchaseOrderLineItemModel(TamModel tamModel, PurchaseOrderModelResponse poModelResponse)
        {
            PurchaseOrderLineItemModel mappedPurchaseOrderLineItemModel = new PurchaseOrderLineItemModel();

            //product model
            mappedPurchaseOrderLineItemModel.PurchaseOrder = poModelResponse.SysId;
            
            return mappedPurchaseOrderLineItemModel;

        }

        /// <summary>
        /// map purchase order line item to asset
        /// </summary>
        /// <param name="purchaseLineSysId"></param>
        /// <returns></returns>
        public AlmAssetModel MapPurchaseOrderLineItemToAsset(string purchaseLineSysId)
        {
            AlmAssetModel mappedAssetModel = new AlmAssetModel();


            mappedAssetModel.PurchaseLineSysId = purchaseLineSysId;

            return mappedAssetModel;

        }

        /// <summary>
        /// map to snow proc_rec_slip
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="inventarId"></param>
        /// <param name="purchaseOrderSysId"></param>
        /// <returns></returns>
        public ReceivingSlipModel MapReceivingSlipModel(TamModel tamModel, in int inventarId, string purchaseOrderSysId = null)
        {
            ReceivingSlipModel mappedReceivingSlipModel = new ReceivingSlipModel();
            var inventar = tamModel.Tam.GetInventar(inventarId);

            if (inventar.lieferschein_datum.HasValue)
            {
                //lieferschein datum
                mappedReceivingSlipModel.Received = inventar.lieferschein_datum.Value.AddHours(-2);
            } 
            else if (inventar.liefer_datum.HasValue)
            {
                //lieferdatum
                mappedReceivingSlipModel.Received = inventar.liefer_datum.Value.AddHours(-2);
            }

            //lieferschein nummer
            mappedReceivingSlipModel.DeliveryReceiptNumber = inventar.lieferschein_nr;

            //purchase order
            if (!string.IsNullOrWhiteSpace(purchaseOrderSysId))
            {
                mappedReceivingSlipModel.PurchaseOrderSysId = purchaseOrderSysId;

            }
            

            return mappedReceivingSlipModel;

        }

        /// <summary>
        /// map to snow proc_rec_slip
        /// </summary>
        /// <param name="tamModel"></param>
        /// <param name="inventarId"></param>
        /// <param name="almAssetModelResponse"></param>
        /// <param name="receivingSlipResponse"></param>
        /// <param name="poLineItemResponse"></param>
        /// <returns></returns>
        public ReceivingSlipLineModel MapReceivingSlipLineModel(TamModel tamModel, in int inventarId, AlmAssetModelResponse almAssetModelResponse, ReceivingSlipResponse receivingSlipResponse, PurchaseOrderLineItemModelResponse poLineItemResponse)
        {
            ReceivingSlipLineModel mappedReceivingSlipLineModel = new ReceivingSlipLineModel();
            var inventar = tamModel.Tam.GetInventar(inventarId);

            if (inventar.lieferschein_datum.HasValue)
            {
                //lieferschein datum
                mappedReceivingSlipLineModel.Received = inventar.lieferschein_datum.Value.AddHours(-2);
            }
            else if (inventar.liefer_datum.HasValue)
            {
                //lieferdatum
                mappedReceivingSlipLineModel.Received = inventar.liefer_datum.Value.AddHours(-2);
            }

            //purchase line
            if (poLineItemResponse != null)
            {
                mappedReceivingSlipLineModel.PurchaseLineSysId = poLineItemResponse.SysId;
            }
            
            //receiving slip
            if (!string.IsNullOrWhiteSpace(receivingSlipResponse.SysId))
            {
                mappedReceivingSlipLineModel.ReceivingSlipSysId = receivingSlipResponse.SysId;
            }
            
            //quantity
            mappedReceivingSlipLineModel.Quantity = 1;

            return mappedReceivingSlipLineModel;

        }

        /// <summary>
        /// get mapped snow core_company sysid
        /// </summary>
        /// <param name="tamBereichId"></param>
        /// <returns></returns>
        public string GetTamCoreCompanyMappingSysId(int tamBereichId)
        {
            ExternalKeyStoreModel eksCoreCompany = SnowRestQueries.GetExternalKeyMapping(tamBereichId.ToString(), ExternalKeyStoreSourceEnum.A1_TAM_Bereich);
            if (eksCoreCompany.KeyStoreObjectFound)
            {
                return eksCoreCompany.TargetRecordSysId;
            }
            return null;
        }

        /// <summary>
        /// get mapped snow alm_asset sysid
        /// </summary>
        /// <param name="parendId"></param>
        /// <returns></returns>
        private string GetParentInventarAsset(int parendId)
        {
            ExternalKeyStoreModel eksCoreCompany = SnowRestQueries.GetExternalKeyMapping(parendId.ToString(), ExternalKeyStoreSourceEnum.A1_TAM_Asset);
            if (eksCoreCompany.KeyStoreObjectFound)
            {
                return eksCoreCompany.TargetRecordSysId;
            }
            return null;
        }
        /// <summary>
        /// Get InventarStatus mapping
        /// </summary>
        /// <param name="tamInvStatus"></param>
        /// <param name="language"></param>
        /// <returns></returns>
        public IDictionary<SnowAssetInstallStatus, string> GetInvStatusMapping(int tamInvStatus, string language)
        {
            var snowInvSubStatusValues = SnowRestQueries.GetSnowSysChoiceModel("alm_asset", "substatus", language);

            switch (tamInvStatus)
            {
                case 100: //in Betrieb -In Gebrauch/In use
                    return new Dictionary<SnowAssetInstallStatus, string>
                    {
                        {SnowAssetInstallStatus.InUse, null}
                    };

                case 200: //auf Lager - Auf Lager/In stock
                    string subStatus200 = snowInvSubStatusValues.InstallStatusModel.First(i => i.Value.ToLower().Equals("available") && i.DependentValue.Equals(Convert.ToString((int)SnowAssetInstallStatus.InStock))).Value;
                    return new Dictionary<SnowAssetInstallStatus, string>
                    {
                        {SnowAssetInstallStatus.InStock, subStatus200}
                    };

                case 201: //Abgang mit Erlös (Verkauf) - Deaktiviert /Retired
                    string subStatus201 = snowInvSubStatusValues.InstallStatusModel.First(i => i.Value.ToLower().Equals("sold") && i.DependentValue.Equals(Convert.ToString((int)SnowAssetInstallStatus.Retired))).Value;
                    return new Dictionary<SnowAssetInstallStatus, string>
                    {
                        {SnowAssetInstallStatus.Retired, subStatus201}
                    };

                case 203: //Diebstahl - Fehlend/Missing
                    string subStatus203 = snowInvSubStatusValues.InstallStatusModel.First(i => i.Value.ToLower().Equals("stolen") && i.DependentValue.Equals(Convert.ToString((int)SnowAssetInstallStatus.Missing))).Value;
                    return new Dictionary<SnowAssetInstallStatus, string>
                    {
                        {SnowAssetInstallStatus.Missing, subStatus203}
                    };

                case 204: //Verlust
                    string subStatus204 = snowInvSubStatusValues.InstallStatusModel.First(i => i.Value.ToLower().Equals("lost") && i.DependentValue.Equals(Convert.ToString((int)SnowAssetInstallStatus.Missing))).Value;
                    return new Dictionary<SnowAssetInstallStatus, string>
                    {
                        {SnowAssetInstallStatus.Missing, subStatus204}
                    };

                case 205: //Rückgabe -Leasing
                    return new Dictionary<SnowAssetInstallStatus, string>
                    {
                        {SnowAssetInstallStatus.Retired, null}
                    };

                case 202: //Verschrottung - Deaktiviert/Retired
                case 206: //Garantietausch
                case 207: //Abgang ohne Erlös
                case 208: //Rückgabe an Firma
                case 209: //Doppelbuchung
                case 210: //Inventurabgang
                case 212: //Verschiebung zu anderen Mandant
                    string subStatusDisposed = snowInvSubStatusValues.InstallStatusModel.First(i => i.Value.ToLower().Equals("disposed") && i.DependentValue.Equals(Convert.ToString((int)SnowAssetInstallStatus.Retired))).Value;
                    return new Dictionary<SnowAssetInstallStatus, string>
                    {
                        {SnowAssetInstallStatus.Retired, subStatusDisposed}
                    };

                
            }

            return null;
        }

        /// <summary>
        /// get and return core_company sysid
        /// if company not found create a new one in ServiceNOW
        /// </summary>
        /// <param name="tamFirma"></param>
        /// <param name="tamInventarId"></param>
        /// <param name="tamGeraetId"></param>
        /// <param name="customerMasterDataUpdate"></param>
        /// <returns></returns>
        private string GetOrCreateCoreCompany(string tamFirma, int tamInventarId, int tamGeraetId, CustomerMasterDataUpdate customerMasterDataUpdate)
        {
            try
            {
                using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                {
                    var instanceName = ctx.InstanceSettings.FirstOrDefault()?.InstanzName;
                    var instanzSettings = ctx.InstanceSettings.FirstOrDefault(i => i.InstanzName == instanceName);

                    SnowApiClient snowApiClient = new SnowApiClient(instanzSettings);
                    if (instanzSettings != null && !string.IsNullOrWhiteSpace(instanzSettings.InstanzName) && !string.IsNullOrWhiteSpace(tamFirma))
                    {
                        var encodedUrl = $"https://{instanzSettings.InstanzName}.service-now.com/api/now/table/core_company?sysparm_query={HttpUtility.UrlEncode($"name={tamFirma}")}&sysparm_limit=1";
                        var result = snowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                        CoreCompanyResponse coreCompanyResponse = JsonConvert.DeserializeObject<CoreCompanyResponse>(result.RawJson);
                        if (coreCompanyResponse != null && coreCompanyResponse.CoreCompanyModel != null && coreCompanyResponse.CoreCompanyModel.Count > 0)
                        {
                            return coreCompanyResponse.CoreCompanyModel.FirstOrDefault()?.SysId;
                        }
                        else
                        {
                            if (customerMasterDataUpdate.ManufactererCreateAllowed)
                            {
                                if (tamFirma.Contains("A1 Telekom"))
                                {
                                    Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Company create is enabled but not allowed for TAM FIrma '{tamFirma}'");
                                    return null;
                                }
                                CoreCompany coreCompany = new CoreCompany { Name = tamFirma };
                                string body = JsonConvert.SerializeObject(coreCompany);
                                string postUrl = $"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/core_company";
                                var response = snowApiClient.CreateOrUpdateGlideRecord<CoreCompanyModelResponse>(postUrl, PostMethodEnum.POST, body, InstanzSettings.InstanzName);
                                if (response?.SnowTable != null)
                                {
                                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Added new Company: {tamFirma}. SysId: {response.SnowTable.SysId}");
                                    return response.SnowTable.SysId;

                                }
                                else
                                {
                                    Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Could not get ServiceNow Manufacterer for TAM Firma: {tamFirma}. InventarId: {tamInventarId}");
                                }
                            }
                            else
                            {
                                Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Company create method not allowed for TAM FIrma '{tamFirma}'");
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception e)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error get manufacterer for InventarId: {tamInventarId} and geraetId: {tamGeraetId}. {e.Message}");
                return null;
            }
        }
    }
}
