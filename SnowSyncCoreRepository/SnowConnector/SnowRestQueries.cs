using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using log4net;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Newtonsoft.Json;
using SnowSyncCoreRepository.Enums;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.SnowExternalKeyStore;
using SnowSyncCoreRepository.SnowKeyModels.RequestModels;
using SnowSyncCoreRepository.SnowKeyModels.ResponseModels;

namespace SnowSyncCoreRepository.SnowConnector
{
    public class SnowRestQueries
    {
        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);

        /// <summary>
        /// snowrestqueries constructor
        /// </summary>
        /// <param name="snowInstanz"></param>
        /// <param name="snowApiClient"></param>
        public SnowRestQueries(Data.Models.InstanceSettings snowInstanz, SnowApiClient snowApiClient)
        {
            InstanzSettings = snowInstanz;
            SnowApiClient = snowApiClient;
        }

        /// <summary>
        /// Gets or sets the snow instance
        /// </summary>
        private Data.Models.InstanceSettings InstanzSettings { get; set; }

        /// <summary>
        /// Gets or sets the SnowApiClient
        /// </summary>
        private SnowApiClient SnowApiClient { get; set; }

        /// <summary>
        /// get service-now external key record
        /// </summary>
        /// <param name="extKey"></param>
        /// <param name="extSource"></param>
        /// <returns></returns>
        public ExternalKeyStoreModel GetExternalKeyMapping(string extKey, ExternalKeyStoreSourceEnum extSource)
        {
            if (string.IsNullOrWhiteSpace(extKey))
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Cannot process REST API getekskeystoremapping. ExternalKeyStore param extkey is null for Source: {extSource}.");
                return null;
            }
            
            if (InstanzSettings != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/teaag/getekskeystoremapping/extkey/{extKey}/extsource/{EnumHelper.GetDescriptionFromEnum(extSource)}");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                ExternalKeyStoreModel eksModel = JsonConvert.DeserializeObject<ExternalKeyStoreModel>(result.RawJson);

                return eksModel;
            }
            return null;
        }

        /// <summary>
        /// Get single ServiceNow User by UserName and Company
        /// UserName is unique in ServiceNow
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="companySysId"></param>
        /// <returns></returns>
        public SingleUserResponse GetSysUserByUserName(string userName, string companySysId)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(companySysId))
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Cannot process REST API GetSysUserByUserName. UserName param or company is null.");
                return null;
            }

            if (InstanzSettings != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/sys_user?sysparm_query=user_name={userName}&company={companySysId}&sysparm_limit=1");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);

                SingleUserResponse sysUserModel = JsonConvert.DeserializeObject<SingleUserResponse>(result.RawJson);
                return sysUserModel;
                
            }
            return null;
        }

        /// <summary>
        /// Get single ServiceNow User by Email and Company
        /// </summary>
        /// <param name="email"></param>
        /// <param name="companySysId"></param>
        /// <returns></returns>
        public SingleUserResponse GetSysUserByEmailName(string email, string companySysId)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(companySysId))
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Cannot process REST API GetSysUserByUserName. Email param or company is null.");
                return null;
            }

            if (InstanzSettings != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/sys_user?sysparm_query=email={email}&company={companySysId}&sysparm_limit=1");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);

                SingleUserResponse sysUserModel = JsonConvert.DeserializeObject<SingleUserResponse>(result.RawJson);
                return sysUserModel;

            }
            return null;
        }

        /// <summary>
        /// Get single ServiceNow User by sysId
        /// </summary>
        /// <param name="sysId"></param>
        /// <returns></returns>
        public SingleUserResponse GetSysUserBySysId(string sysId)
        {
            if (string.IsNullOrWhiteSpace(sysId))
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Cannot process REST API GetSysUserBySysId. SysId param is null.");
                return null;
            }

            if (InstanzSettings != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/sys_user?sysparm_query=sys_id={sysId}&sysparm_limit=1");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                SingleUserResponse sysUserModel = JsonConvert.DeserializeObject<SingleUserResponse>(result.RawJson);

                return sysUserModel;
            }
            return null;
        }

        //check if user exists with delivered username
        public SysUser CheckUniqueUserName(SysUser userModel)
        {
            if (userModel == null)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Cannot process REST API CheckUniqueUserName. UserModel is null.");
                return null;
            }

            if (InstanzSettings != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/sys_user?sysparm_query=user_name={userModel.UserName}&sysparm_limit=1");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                SingleUserResponse sysUserModel = JsonConvert.DeserializeObject<SingleUserResponse>(result.RawJson);

                if (sysUserModel.Results.Count > 0)
                {
                    userModel.UserName = "";
                    return userModel;

                }
            }

            return userModel;
        }
        /// <summary>
        /// create service-now external key record
        /// </summary>
        /// <param name="extKey">value_companyId</param>
        /// <param name="extSource"></param>
        /// <param name="extDv"></param>
        /// <param name="extCompanyKey"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public ExternalKeyStoreModel CreateExternalKeyMapping(string extKey, ExternalKeyStoreSourceEnum extSource, string extDv, string extCompanyKey, string tableName)
        {
            if (InstanzSettings != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/teaag/createekskeystoremapping/extkey/{extKey}/extsource/{EnumHelper.GetDescriptionFromEnum(extSource)}/extdv/{extDv}/extcompanykey/{extCompanyKey}/table/{tableName}");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                ExternalKeyStoreModel eksModel = JsonConvert.DeserializeObject<ExternalKeyStoreModel>(result.RawJson);
                return eksModel;
            }
            return null;
        }

        /// <summary>
        /// create EKS entry by given TargetSysId
        /// </summary>
        /// <param name="extKey"></param>
        /// <param name="extSource"></param>
        /// <param name="extDv"></param>
        /// <param name="intDv"></param>
        /// <param name="targetSysId"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public ExternalKeyStoreModel CreateExternalKeyMappingByTargetSysId(string extKey, ExternalKeyStoreSourceEnum extSource, string extDv, string intDv,string targetSysId, string tableName)
        {
            if (InstanzSettings != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/teaag/createekskeyrecordbytargetsysid/eks?extkey={extKey}&extsource={EnumHelper.GetDescriptionFromEnum(extSource)}&extdv={extDv}&intdv={intDv}&targetsysid={targetSysId}&table={tableName}&noescape=true");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                ExternalKeyStoreModel eksModel = JsonConvert.DeserializeObject<ExternalKeyStoreModel>(result.RawJson);
                return eksModel;
            }
            return null;
        }

        /// <summary>
        /// Retrieve snow sys_choice values
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="element"></param>
        /// <param name="language"></param>
        /// <returns></returns>
        public SysChoiceResponse GetSnowSysChoiceModel(string tableName, string element, string language)
        {
            if (InstanzSettings != null)
            {
                var result = SnowApiClient.GetByQuery($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/sys_choice?sysparm_query=name={tableName}&element={element}&language={language}", InstanzSettings.InstanzName);
                SysChoiceResponse installStatusModel = JsonConvert.DeserializeObject<SysChoiceResponse>(result.RawJson);

                return installStatusModel;
            }
            return null;
        }

        public CompanyLocationResponse GetSnowM2MCompanyLocationModel(string location, string company)
        {
            if (InstanzSettings != null && location != null && company != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/u_m2m_company_location?sysparm_query=u_company={company}&u_location={location}&sysparm_limit=1");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                CompanyLocationResponse m2MCompanyLocationModel = JsonConvert.DeserializeObject<CompanyLocationResponse>(result.RawJson);

                return m2MCompanyLocationModel;
            }
            return null;
        }

        public CoreCountryResponse GetSnowCountry(string isoCode)
        {
            if (InstanzSettings != null)
            {
                var result = SnowApiClient.GetByQuery($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/core_country?sysparm_query=iso3166_2={isoCode}&sysparm_limit=1", InstanzSettings.InstanzName);
                CoreCountryResponse coreCountryModel = JsonConvert.DeserializeObject<CoreCountryResponse>(result.RawJson);

                return coreCountryModel;
            }
            return null;
        }

        /// <summary>
        /// Get purchase order from purchase order item
        /// </summary>
        /// <param name="sysId"></param>
        /// <returns></returns>
        public SnowRootObject<HardwareModelResponse> GetHardwareModel(string sysId)
        {
            if (InstanzSettings != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/cmdb_hardware_product_model?sysparm_query=sys_id={sysId}&sysparm_limit=1");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                if (result != null)
                {
                    SnowRootObject<List<HardwareModelResponse>> hardwareModelResponse = JsonConvert.DeserializeObject<SnowRootObject<List<HardwareModelResponse>>>(result.RawJson);
                    SnowRootObject<HardwareModelResponse> singleHardwareObject = new SnowRootObject<HardwareModelResponse>
                    {
                        SnowTable = hardwareModelResponse.SnowTable.FirstOrDefault(),
                        ExternalKeyStoreModel = hardwareModelResponse.ExternalKeyStoreModel
                    };
                    return singleHardwareObject;
                }
            }
            return null;
        }

        /// <summary>
        /// Get purchase order from purchase order item
        /// </summary>
        /// <param name="sapAbrufnummer"></param>
        /// <returns></returns>
        public SnowRootObject<PurchaseOrderModelResponse> GetPurchaseOrder(string sapAbrufnummer)
        {
            if (InstanzSettings != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/proc_po?sysparm_query=purchase_order_number={sapAbrufnummer}&sysparm_limit=1");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                if (result != null)
                {
                    SnowRootObject<List<PurchaseOrderModelResponse>> purchaseorderModelResponse = JsonConvert.DeserializeObject<SnowRootObject<List<PurchaseOrderModelResponse>>>(result.RawJson);
                    SnowRootObject<PurchaseOrderModelResponse> singlePurchaseObject = new SnowRootObject<PurchaseOrderModelResponse>
                    {
                        SnowTable = purchaseorderModelResponse.SnowTable.FirstOrDefault(),
                        ExternalKeyStoreModel = purchaseorderModelResponse.ExternalKeyStoreModel
                    };
                    return singlePurchaseObject;
                }
            }
            return null;
        }

        /// <summary>
        ///get purchase order line item
        /// </summary>
        /// <param name="assetPurchaseLine"></param>
        /// <returns></returns>
        public SnowRootObject<PurchaseOrderLineItemModelResponse> GetPurchaseOrderLineItem(string assetPurchaseLine)
        {
            if (InstanzSettings != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/proc_po_item?sysparm_query=number={assetPurchaseLine}&sysparm_limit=1");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                if (result != null)
                {
                    SnowRootObject<List<PurchaseOrderLineItemModelResponse>> purchaseorderModelResponse = JsonConvert.DeserializeObject<SnowRootObject<List<PurchaseOrderLineItemModelResponse>>>(result.RawJson);
                    SnowRootObject<PurchaseOrderLineItemModelResponse> singlePurchaseObject = new SnowRootObject<PurchaseOrderLineItemModelResponse>
                    {
                        SnowTable = purchaseorderModelResponse.SnowTable.FirstOrDefault(),
                        ExternalKeyStoreModel = purchaseorderModelResponse.ExternalKeyStoreModel
                    };
                    return singlePurchaseObject;
                }

            }
            return null;
        }
        
        /// <summary>
        /// Get receiving slip - proc_rec_slip by purchase order sys_id
        /// </summary>
        /// <param name="purchaseOrderSysId"></param>
        /// <returns></returns>
        public ReceivingSlipModelResponse GetReceivingSlip(string purchaseOrderSysId)
        {
            if (InstanzSettings != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/proc_rec_slip?sysparm_query=purchase_order={purchaseOrderSysId}&sysparm_limit=1");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                if (result != null)
                {
                    ReceivingSlipModelResponse receivingSlipModelResponse = JsonConvert.DeserializeObject<ReceivingSlipModelResponse>(result.RawJson);
                    return receivingSlipModelResponse;
                }
            }
            return null;
        }

        /// <summary>
        ///get purchase order line item
        /// </summary>
        /// <param name="assetReceiveLineSysId"></param>
        /// <returns></returns>
        public SnowRootObject<ReceivingSlipLineModelResponse> GetReceivingLine(string assetReceiveLineSysId)
        {
            if (InstanzSettings != null)
            {
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/proc_rec_slip_item?sysparm_query=sys_id={assetReceiveLineSysId}&sysparm_limit=1");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                if (result != null)
                {
                    SnowRootObject<List<ReceivingSlipLineModelResponse>> receivingSlipModelResponse = JsonConvert.DeserializeObject<SnowRootObject<List<ReceivingSlipLineModelResponse>>>(result.RawJson);
                    SnowRootObject<ReceivingSlipLineModelResponse> singleRecSlipObject = new SnowRootObject<ReceivingSlipLineModelResponse>
                        {
                            SnowTable = receivingSlipModelResponse.SnowTable.FirstOrDefault(),
                            ExternalKeyStoreModel = receivingSlipModelResponse.ExternalKeyStoreModel
                        };
                    return singleRecSlipObject;
                    
                }

            }
            return null;
        }

        /// <summary>
        /// Get ServiceNow user
        /// </summary>
        /// <param name="sysId"></param>
        /// <returns></returns>
        public SysUserModelResponse GetSnowUserLocation(string sysId)
        {
            if (InstanzSettings != null)
            {
                var result = SnowApiClient.GetByQuery($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/sys_user/{sysId}", InstanzSettings.InstanzName);
                SysUserModelResponse snowUserModel = JsonConvert.DeserializeObject<SysUserModelResponse>(result.RawJson);

                return snowUserModel;
            }
            return null;
        }

        /// <summary>
        /// Get ServiceNow user
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        public SingleUserResponse GetSnowUser(string query)
        {
            if (InstanzSettings != null)
            {
                var result = SnowApiClient.GetByQuery($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/sys_user?sysparm_query={query}&sysparm_limit=1", InstanzSettings.InstanzName);
                SingleUserResponse snowUserModel = JsonConvert.DeserializeObject<SingleUserResponse>(result.RawJson);
                return snowUserModel;
            }
            return null;
        }

        /// <summary>
        /// Get Model Category
        /// </summary>
        /// <param name="sysId"></param>
        /// <returns></returns>
        public ModelCategoryResponse GetModelCategory(string sysId)
        {
            if (InstanzSettings != null)
            {
                var result = SnowApiClient.GetByQuery($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/cmdb_model_category/{sysId}", InstanzSettings.InstanzName);
                ModelCategoryResponse snowUserModel = JsonConvert.DeserializeObject<ModelCategoryResponse>(result.RawJson);

                return snowUserModel;
            }
            return null;
        }

        /// <summary>
        /// Get or Create location
        /// </summary>
        /// <param name="countryCode"></param>
        /// <param name="zip"></param>
        /// <param name="city"></param>
        /// <param name="street"></param>
        /// <param name="companySysId"></param>
        /// <returns></returns>
        public string GetOrCreateLocation(string countryCode, string zip, string city, string street, string companySysId)
        {
            if (InstanzSettings != null)
            {
                if (countryCode == "AT")
                {
                    countryCode = "Austria";
                }

                //ServiceNow city col length = 40
                if (!string.IsNullOrWhiteSpace(city) && city.Length > 40)
                {
                    city = city.Substring(0, 40);
                }
                var encodedUrl = Uri.EscapeUriString($"https://{InstanzSettings.InstanzName}.service-now.com/api/teaag/getlkmslocation/kms?ccode={countryCode}&zip={zip}&city={city}&street={street}&company={companySysId}");
                var result = SnowApiClient.GetByQuery(encodedUrl, InstanzSettings.InstanzName);
                SingleResultResponse locationSysId = JsonConvert.DeserializeObject<SingleResultResponse>(result.RawJson);
                return locationSysId.Results.First();
            }
            return null;
        }

        /// <summary>
        /// Get ServiceNow core_company by kumsNr
        /// </summary>
        /// <param name="kumsNr"></param>
        /// <returns></returns>
        public CoreCompanyResponse GetCoreCompanyByKumsId(string kumsNr)
        {
            if (InstanzSettings != null)
            {
                var result = SnowApiClient.GetByQuery($"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/core_company?sysparm_query=u_kums={kumsNr}&sysparm_limit=1", InstanzSettings.InstanzName);
                CoreCompanyResponse snowCoreCompanyModel = JsonConvert.DeserializeObject<CoreCompanyResponse>(result.RawJson);

                return snowCoreCompanyModel;
            }
            return null;
        }
    }
}
