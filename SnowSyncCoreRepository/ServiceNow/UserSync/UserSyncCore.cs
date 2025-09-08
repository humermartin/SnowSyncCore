using log4net;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Enums;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.SnowConnector;
using SnowSyncCoreRepository.SnowKeyModels.RequestModels;
using SnowSyncCoreRepository.SnowKeyModels.ResponseModels;
using SnowSyncCoreRepository.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace SnowSyncCoreRepository.ServiceNow.UserSync
{
    public class UserSyncCore
    {

        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);

        /// <summary>
        /// execute remedy user import to ServiceNOW
        /// </summary>
        /// <param name="stageId"></param>
        /// <param name="usedServiceNowInstanceses"></param>
        public void ProcessRemedyUsers(Guid stageId, List<UsedServiceNowInstances> usedServiceNowInstanceses) 
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                foreach (var instance in usedServiceNowInstanceses)
                {
                    var instanzSettings = ctx.InstanceSettings.FirstOrDefault(i => i.InstanzName == instance.UsedInstance);
                    if (instanzSettings == null)
                    {
                        Log.Error($"{MethodBase.GetCurrentMethod()?.Name}: Could not get Service-Now instance.");
                        return;
                    }

                    var snowApiClient = new SnowApiClient(instanzSettings);
                    var snowRestQueries = new SnowRestQueries(instanzSettings, snowApiClient);
                    var snowGlideRecord = new SnowGlideRecord(instanzSettings, snowApiClient, snowRestQueries);

                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Start import to instance: {instance.UsedInstance} with StageId: {stageId}...");
                    
                    //load users
                    List<UserCoreStaging> remedyUserList = ctx.UserCoreStaging.Where(u => u.StageId == stageId).ToList();
                    foreach (var remedyUser in remedyUserList)
                    {
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Try to start import Remedy User: {remedyUser.UserName}, FirstName: {remedyUser.FirstName}, LastName: {remedyUser.LastName}.");
                        //process user
                        ProcessUser(instance, snowGlideRecord, snowRestQueries, remedyUser);
                    }
                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Finished import to instance: {instance.UsedInstance} with StageId: {remedyUserList?.First().StageId}.");
                }
            }
        }

        /// <summary>
        /// process ServiceNow User
        /// </summary>
        /// <param name="snowGlideRecord"></param>
        /// <param name="snowRestQueries"></param>
        /// <param name="remedyUser"></param>
        private void ProcessUser(UsedServiceNowInstances instance, SnowGlideRecord snowGlideRecord, SnowRestQueries snowRestQueries, UserCoreStaging remedyUser)
        {
            try
            {
                using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                {
                    UserCoreStaging currentImportUser = ctx.UserCoreStaging.FirstOrDefault(u => u.StageId == remedyUser.StageId && u.Id == remedyUser.Id);
                    if (currentImportUser != null)
                    {
                        if (instance.UsedInstance.Equals("a1kit"))
                        {
                            currentImportUser.ImportStartTimeA1Kit = DateTime.Now;
                        }
                        else if (instance.UsedInstance.Equals("a1int"))
                        {
                            currentImportUser.ImportStartTimeA1Int = DateTime.Now;
                        }
                        else if (instance.UsedInstance.Equals("a1prod"))
                        {
                            currentImportUser.ImportStartTimeA1Prod = DateTime.Now;
                        }
                        currentImportUser.Updated = DateTime.Now;
                        ctx.SaveChanges();
                    }
                   
                    //get core_company from user
                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Try to get core_company by KumsNr: {remedyUser.KumsNr} for user: {remedyUser.UserName}.");
                    var coreCompany = snowRestQueries.GetCoreCompanyByKumsId(remedyUser.KumsNr);
                    if (coreCompany != null && coreCompany.CoreCompanyModel.Any())
                    {
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Found core_company by KumsNr: {remedyUser.KumsNr} for user: {remedyUser.UserName}. SysId: {coreCompany.CoreCompanyModel.First().SysId}");
                    }
                    else
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. No company found for user: {remedyUser.UserName} and KumsNr: {remedyUser.KumsNr}");
                    }

                    //get location from user
                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Try to get location for user: {remedyUser.UserName}.");
                    var locationSysId = snowRestQueries.GetOrCreateLocation(remedyUser.CountryCode, remedyUser.Zip, remedyUser.City, remedyUser.Street, coreCompany?.CoreCompanyModel.First().SysId);
                    if (!string.IsNullOrWhiteSpace(locationSysId))
                    {
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Found location for user: {remedyUser.UserName}. SysId: {locationSysId}");
                    }
                    else
                    {
                        Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. No location found and created for user: {remedyUser.UserName} and Zip: {remedyUser.Zip}, City: {remedyUser.City}, Street: {remedyUser.Street}");
                    }

                    //check if user already exits in ServiceNOW instance
                    SingleUserResponse sysUserResponse = snowRestQueries.GetSnowUser($"user_name={remedyUser.UserName}^company.u_kums={remedyUser.KumsNr}");
                    if (sysUserResponse?.Results.Count == 0)
                    {
                        //start user mapping
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Start mapping for user: {remedyUser.UserName}");
                        var sysUserModel = MapSysUserModel(snowRestQueries, remedyUser, locationSysId, coreCompany?.CoreCompanyModel.First().SysId);

                        //create snow user
                        if (sysUserModel != null)
                        {
                            try
                            {
                                var snowSysUser = snowGlideRecord.AddOrUpdateGlideRecord<SysUserModelResponse, SysUser>(sysUserModel, null, null, ExternalKeyStoreSourceEnum.KeyStoreNotUsed, null, PostMethodEnum.POST);
                                //update import end time
                                if (currentImportUser != null)
                                {
                                    if (instance.UsedInstance.Equals("a1kit"))
                                    {
                                        currentImportUser.ImportEndTimeA1Kit = DateTime.Now;
                                        currentImportUser.ImportedA1Kit= true;
                                    }
                                    else if (instance.UsedInstance.Equals("a1int"))
                                    {
                                        currentImportUser.ImportEndTimeA1Int = DateTime.Now;
                                        currentImportUser.ImportedA1Int = true;
                                    }
                                    else if (instance.UsedInstance.Equals("a1prod"))
                                    {
                                        currentImportUser.ImportEndTimeA1Prod = DateTime.Now;
                                        currentImportUser.ImportedA1Prod = true;
                                    }
                                    currentImportUser.Updated = DateTime.Now;
                                    ctx.SaveChanges();
                                }
                                Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. User: {sysUserModel.UserName}, FirstName:{sysUserModel.FirstName}, LastName:{sysUserModel.LastName} successfully imported to ServiceNOW. Created user sys_id: {snowSysUser?.SnowTable.SysId}");

                            }
                            catch (Exception ex)
                            {
                                if (currentImportUser != null)
                                {
                                    if (instance.UsedInstance.Equals("a1kit"))
                                    {
                                        currentImportUser.ImportErrorMessageA1Kit = ex.Message;
                                        currentImportUser.ImportEndTimeA1Kit = DateTime.Now;
                                    }
                                    else if (instance.UsedInstance.Equals("a1int"))
                                    {
                                        currentImportUser.ImportErrorMessageA1Int = ex.Message;
                                        currentImportUser.ImportEndTimeA1Int = DateTime.Now;
                                    }
                                    else if (instance.UsedInstance.Equals("a1prod"))
                                    {
                                        currentImportUser.ImportErrorMessageA1Prod = ex.Message;
                                        currentImportUser.ImportEndTimeA1Prod = DateTime.Now;
                                    }
                                    currentImportUser.Updated = DateTime.Now;
                                    ctx.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error in mapping for user: {remedyUser.UserName}. Not possible to create a ServiceNow user.");
                        }
                    }
                    else
                    {
                        //update user
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. User: {remedyUser.UserName}. was already imported. No further action needed.");
                        
                        //start user mapping
                        Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Start mapping for user: {remedyUser.UserName}");
                        var sysUserModel = MapSysUserModel(snowRestQueries, remedyUser, locationSysId, coreCompany?.CoreCompanyModel.First().SysId);

                        if (sysUserModel != null)
                        {
                            try
                            {
                                var snowSysUser = snowGlideRecord.AddOrUpdateGlideRecord<SysUserModelResponse, SysUser>(sysUserModel, null, null, ExternalKeyStoreSourceEnum.KeyStoreNotUsed, null, PostMethodEnum.PUT, sysUserResponse?.Results.First().SysId);

                                //update import end time
                                if (currentImportUser != null)
                                {
                                    if (instance.UsedInstance.Equals("a1kit"))
                                    {
                                        currentImportUser.ImportErrorMessageA1Kit = "User was already imported. Update done.";
                                        currentImportUser.ImportEndTimeA1Kit = DateTime.Now;
                                        currentImportUser.ImportedA1Kit = true;
                                    }
                                    else if (instance.UsedInstance.Equals("a1int"))
                                    {
                                        currentImportUser.ImportErrorMessageA1Int = "User was already imported. Update done.";
                                        currentImportUser.ImportEndTimeA1Int = DateTime.Now;
                                        currentImportUser.ImportedA1Int = true;
                                    }
                                    else if (instance.UsedInstance.Equals("a1prod"))
                                    {
                                        currentImportUser.ImportErrorMessageA1Prod = "User was already imported. Update done.";
                                        currentImportUser.ImportEndTimeA1Prod = DateTime.Now;
                                        currentImportUser.ImportedA1Prod = true;
                                    }
                                    ctx.SaveChanges();

                                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. User: {sysUserModel.UserName}, FirstName:{sysUserModel.FirstName}, LastName:{sysUserModel.LastName} successfully updated in ServiceNOW. User sys_id: {snowSysUser?.SnowTable.SysId}");
                                }
                            }
                            catch (Exception ex)
                            {
                                if (currentImportUser != null)
                                {
                                    if (instance.UsedInstance.Equals("a1kit"))
                                    {
                                        currentImportUser.ImportErrorMessageA1Kit = ex.Message;
                                        currentImportUser.ImportEndTimeA1Kit = DateTime.Now;
                                    }
                                    else if (instance.UsedInstance.Equals("a1int"))
                                    {
                                        currentImportUser.ImportErrorMessageA1Int = ex.Message;
                                        currentImportUser.ImportEndTimeA1Int = DateTime.Now;
                                    }
                                    else if (instance.UsedInstance.Equals("a1prod"))
                                    {
                                        currentImportUser.ImportErrorMessageA1Prod = ex.Message;
                                        currentImportUser.ImportEndTimeA1Prod = DateTime.Now;
                                    }
                                    currentImportUser.Updated = DateTime.Now;
                                    ctx.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error in mapping for user: {remedyUser.UserName}. Not possible to update ServiceNow user.");
                        }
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
        /// map Remedy User
        /// </summary>
        /// <param name="snowRestQueries"></param>
        /// <param name="remedyUser"></param>
        /// <param name="locationSysId"></param>
        /// <param name="coreCompanySysId"></param>
        /// <returns></returns>
        private SysUser MapSysUserModel(SnowRestQueries snowRestQueries, UserCoreStaging remedyUser, string locationSysId, string coreCompanySysId)
        {
            
            //create user
            SysUser snowUser = new SysUser();

            //active
            snowUser.Active = remedyUser.Status;
            
            //phone
            snowUser.Phone = remedyUser.Phone;

            //company
            if (!string.IsNullOrWhiteSpace(coreCompanySysId))
            {
                snowUser.CompanySysId = coreCompanySysId;
            }
            else
            {
                Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Could not map core_company reference because auf null company sys_id.");
            }

            //company visibility
            snowUser.CompanyVisibilityType = "by companies";

            //eamil
            snowUser.Email = remedyUser.Email;

            //first_name
            snowUser.FirstName = remedyUser.FirstName;

            //preffered_language
            snowUser.PreferredLanguage = remedyUser.Language;

            //last_name
            snowUser.LastName = remedyUser.LastName;

            //location
            if (!string.IsNullOrWhiteSpace(locationSysId))
            {
                snowUser.LocationSysId = locationSysId;
            }
            else
            {
                Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. Could not map location reference because auf null location sys_id.");
            }

            //mobile_phone
            snowUser.MobilePhone = remedyUser.Mobile;

            //user_name
            snowUser.UserName = remedyUser.UserName;

            return snowUser;
            
        }

        /// <summary>
        /// remove usercore staging by stageId
        /// </summary>
        /// <param name="stageId"></param>
        public void RemoveStagingUsers(Guid stageId)
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                var userCoreList = ctx.UserCoreStaging.Where(s => s.StageId == stageId).ToList();
                RemoveStagingUsers(userCoreList);
            }
        }

        /// <summary>
        /// remove selected users from usercore staging
        /// </summary>
        /// <param name="userCoreList"></param>
        public List<UserCoreStaging> RemoveStagingUsers(List<UserCoreStaging> userCoreList)
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                try
                {

                    foreach (var userCore in userCoreList)
                    {
                        var stagedUser = ctx.UserCoreStaging.First(u => u.Id == userCore.Id && u.StageId == userCore.StageId);

                        if (stagedUser != null)
                        {
                            ctx.UserCoreStaging.Remove(stagedUser);
                        }
                    }

                    ctx.SaveChanges();
                    return ctx.UserCoreStaging.Where(x => x.StageId == userCoreList.FirstOrDefault().StageId).ToList();

                }
                catch (Exception e)
                {
                    Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: {e.Message}");
                    return ctx.UserCoreStaging.Where(x => x.StageId == userCoreList.FirstOrDefault().StageId).ToList();
                }
            }
        }
    }
}
