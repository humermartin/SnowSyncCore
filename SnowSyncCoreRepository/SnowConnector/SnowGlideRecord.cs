using log4net;
using Newtonsoft.Json;
using SnowSyncCoreRepository.Enums;
using SnowSyncCoreRepository.SnowKeyModels.ResponseModels;
using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using SnowSyncCoreRepository.SnowExternalKeyStore;

namespace SnowSyncCoreRepository.SnowConnector
{
    public class SnowGlideRecord
    {
        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);

        /// <summary>
        /// snowgliderecord constructor
        /// </summary>
        /// <param name="snowInstance"></param>
        /// <param name="snowApiClient"></param>
        /// <param name="snowRestQueries"></param>
        public SnowGlideRecord(Data.Models.InstanceSettings snowInstance, SnowApiClient snowApiClient, SnowRestQueries snowRestQueries)
        {
            InstanzSettings = snowInstance;
            SnowApiClient = snowApiClient;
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
        /// Gets or sets the SnowApiClient
        /// </summary>
        private SnowApiClient SnowApiClient { get; set; }

        /// <summary>
        /// add new service now glide record
        /// add new external key store mapping from glide record
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="R"></typeparam>
        /// <param name="newGlideRecord"></param>
        /// <param name="extKey"></param>
        /// <param name="extDv"></param>
        /// <param name="extSource"></param>
        /// <param name="extCompanyKey"></param>
        /// <param name="method"></param>
        /// <param name="sysId"></param>
        /// <returns></returns>
        public SnowRootObject<R> AddOrUpdateGlideRecord<R, T>(T newGlideRecord, string extKey, string extDv, ExternalKeyStoreSourceEnum extSource, string extCompanyKey, PostMethodEnum method, string sysId = null)
        {
            if (newGlideRecord == null)
            {
                Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. GlideRecord is null for extKey: {extKey} and extSource: {EnumHelper.GetDescriptionFromEnum(extSource)}. Obviously update is not allowed.");
                return null;
            }
            
            if (InstanzSettings != null)
            {
                var classNameAttribute = typeof(T).GetCustomAttributes(typeof(DisplayNameAttribute), true).FirstOrDefault() as DisplayNameAttribute;
                        
                if (classNameAttribute == null) return null;

                string body = JsonConvert.SerializeObject(newGlideRecord);

                if (method == PostMethodEnum.POST)
                {
                    string postUrl = $"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/{classNameAttribute.DisplayName}?sysparm_input_display_value=true";
                    var result = SnowApiClient.CreateOrUpdateGlideRecord<R>(postUrl, method, body, InstanzSettings.InstanzName);
                    if (result != null && result.SnowTable != null)
                    {
                        try
                        {
                            Type t = result.SnowTable.GetType();
                            PropertyInfo prop = t.GetProperty("SysId");
                            object propSysId = prop?.GetValue(result.SnowTable);
                            Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. ServiceNow GlideRecord created. SysId: {propSysId}. POST method URL: {postUrl}");

                            //create eks entry except u_m2m_company_location
                            if (!classNameAttribute.DisplayName.Equals("u_m2m_company_location") && 
                                !classNameAttribute.DisplayName.Equals("proc_po") &&
                                !classNameAttribute.DisplayName.Equals("proc_po_item") &&
                                !classNameAttribute.DisplayName.Equals("proc_rec_slip") &&
                                !classNameAttribute.DisplayName.Equals("proc_rec_slip_item") &&
                                extSource != ExternalKeyStoreSourceEnum.KeyStoreNotUsed)
                            {

                                if (string.IsNullOrWhiteSpace(extDv))
                                {
                                    extDv = extKey;
                                }
                                ExternalKeyStoreModel eksResult = SnowRestQueries.CreateExternalKeyMappingByTargetSysId(extKey, extSource, extDv, extDv, propSysId?.ToString(), classNameAttribute.DisplayName);
                                
                                result.ExternalKeyStoreModel = eksResult;

                                if (result.ExternalKeyStoreModel != null && result.ExternalKeyStoreModel.KeyStoreObjectFound)
                                {
                                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. EKS mapping: extSource: {extSource}, extKey: {extKey}");
                                }
                                else
                                {
                                    Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. EKS mapping failed. extSource: {extSource}, extKey: {extKey}, extDv: {extDv}, extCompanyKey: {extCompanyKey}, table: {classNameAttribute.DisplayName}. KeyStoreObject not created.");
                                }

                            }
                        }
                        catch (Exception e)
                        {
                            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Could not get created SysId. PostUrl: {postUrl}. Error: {e.Message} ");
                        }
                        
                        
                        var convObject = (SnowRootObject<R>)Convert.ChangeType(result, typeof(SnowRootObject<R>));
                        return convObject;
                    }
                    else
                    {
                        Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. CreateOrUpdateGlideRecord return a result.SnowTable null value in POST method. Could not create ExternalKeyStore record for extKey: {extKey}, extSource: {extSource}, extDv: {extDv}.");
                    }
                }
                else if (method == PostMethodEnum.PUT)
                {
                    string putUrl = $"https://{InstanzSettings.InstanzName}.service-now.com/api/now/table/{classNameAttribute.DisplayName}/{sysId}?sysparm_input_display_value=true";
                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Send PUT method URL: {putUrl}");
                    var result = SnowApiClient.CreateOrUpdateGlideRecord<R>(putUrl, method, body, InstanzSettings.InstanzName);
                    if (result != null && result.SnowTable != null)
                    {
                        var convObject = (SnowRootObject<R>)Convert.ChangeType(result, typeof(SnowRootObject<R>));
                        return convObject;
                    }
                    
                    Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. CreateOrUpdateGlideRecord return a result.SnowTable null value in PUT method for Url: {putUrl}");
                }
                        
            }

            return null;
        }
    }
}
