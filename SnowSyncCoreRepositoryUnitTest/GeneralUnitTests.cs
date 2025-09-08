using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using log4net;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using MimeKit;
using Newtonsoft.Json;
using OfficeOpenXml;
using Org.BouncyCastle.Crypto.Modes;
using SnowSyncCoreRepository;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Enums;
using SnowSyncCoreRepository.ExceptionHandler;
using SnowSyncCoreRepository.NotificationHelper;
using SnowSyncCoreRepository.SnowConnector;
using SnowSyncCoreRepository.SnowExternalKeyStore;
using SnowSyncCoreRepository.Tam;
using TamAccess.Base;
using Xunit;

namespace SnowSyncCoreRepositoryUnitTest
{
    public class GeneralUnitTests
    {

        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);


        IConfiguration config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

        [Fact]
        public void LoadMailBoxSettings()
        {

            string schemaChangeRecipientList = config.GetValue<string>("EmailRecipients");

            NotificationHandler notificationHandler = new NotificationHandler();
            notificationHandler.SendNotification("Test", "Mail from UnitTest");
        }

        
        [Fact]
        public void MapServiceNowLkmsLocation()
        {
            //using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            //{
            //    IConfiguration config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            //    var snowInstanz = config.GetValue<string>("SnowInstance");

            //    var instanzSettings = ctx.InstanceSettings.FirstOrDefault(i => i.InstanzName == snowInstanz);
            //    if (instanzSettings != null)
            //    {
            //        SnowApiClient snowApiClient = new SnowApiClient(instanzSettings);
            //        var snowRestQueries = new SnowRestQueries(instanzSettings, snowApiClient);

            //        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            //        using (var tamStandortePackage = new ExcelPackage(new FileInfo("TAM_LKMS_USE_FOR_SNOW_IMPORT.xlsx")))
            //        {

            //            ExcelWorksheet workSheet = tamStandortePackage.Workbook.Worksheets.First();
            //            const int tamStandortCol = 1;
            //            const int lkmsCol = 6;

            //            for (var rowNumber = 2; rowNumber <= workSheet.Dimension.End.Row; rowNumber++)
            //            {
            //                if (workSheet.Cells[rowNumber, tamStandortCol].Value != null)
            //                {
            //                    if (workSheet.Cells[rowNumber, tamStandortCol].Value != null && workSheet.Cells[rowNumber, lkmsCol].Value != null)
            //                    {
            //                        var tamStandortId = workSheet.Cells[rowNumber, tamStandortCol].Value.ToString().Trim();
            //                        var lkmsId = workSheet.Cells[rowNumber, lkmsCol].Value.ToString().Trim();

            //                        Log.Info("----------------------- Start -----------------------------------");
            //                        //Step 1: Search LKMS Id
            //                        ExternalKeyStoreModel eksLocation = snowRestQueries.GetExternalKeyMapping(lkmsId, ExternalKeyStoreSourceEnum.A1_LKMS);

            //                        if (eksLocation.KeyStoreObjectFound)
            //                        {
            //                            ExternalKeyStoreModel eksNewLocation = snowRestQueries.CreateExternalKeyMapping(tamStandortId, ExternalKeyStoreSourceEnum.A1_TAM_Location, Utils.ParseStringRegex(eksLocation.InternalDv), Utils.ParseStringRegex(eksLocation.InternalDv), eksLocation.TargetRecordSysId, "cmn_location");

            //                            if (eksNewLocation.NewEksRecordCreated == false)
            //                            {
            //                                if (eksNewLocation.KeyStoreObjectFound)
            //                                {
            //                                    Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. EKS entry already exists for TAM StandortId: {tamStandortId} and TargetSysId: {eksLocation.TargetRecordSysId}, LKMS-Id: {lkmsId}");
            //                                }

            //                                Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Failed create EKS for TAM StandortId: {tamStandortId} and TargetSysId: {eksLocation.TargetRecordSysId}, LKMS-Id: {lkmsId}");
            //                            }
            //                            else
            //                            {
            //                                Log.Info($"{MethodBase.GetCurrentMethod()?.Name}. Created EKS for TAM StandortId: {tamStandortId} and TargetSysId: {eksLocation.TargetRecordSysId}, LKMS-Id: {lkmsId}");
            //                            }
            //                        }
            //                        else
            //                        {
            //                            Log.Warn($"{MethodBase.GetCurrentMethod()?.Name}. LKMS ID not found. Cannot add TAM Location mapping. EKS entry not found for source 'A1 LKMS' and extKey: {lkmsId}.");
            //                        }

            //                        Log.Info("----------------------- End -----------------------------------");
            //                    }

            //                }
            //            }
            //        }
            //    }
            //}



        }



    }
}
