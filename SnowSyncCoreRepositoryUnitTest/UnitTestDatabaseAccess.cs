using System;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using SnowSyncCoreRepository;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.Process;
using SnowSyncCoreRepository.SnowConnector;
using SnowSyncCoreRepository.Tam;
using Xunit;

namespace SnowSyncCoreRepositoryUnitTest
{
    public class UnitTestDatabaseAccess
    {
        IConfiguration config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

        [Fact]
        public void TestSimpleDatabaseAccess()
        {
           
            //var connStr = config.GetConnectionString("TAMAccessEntities");
            var tam = new TamCtx("TAMAccessEntitiesPROD"); // Tam(connStr);
            var inv = tam.GetInventar(1362660);//
            var tamGeraet = tam.GetGeraet(inv.geraet_id);

            if (tamGeraet != null && !string.IsNullOrWhiteSpace(tamGeraet.beschreibung) && tamGeraet.beschreibung.Contains("SAP Mat"))
            {
                // Definiere das Muster für die Zahl
                string pattern18 = @"\b\d{18}\b"; // Sucht nach einer 18-stelligen Zahl

                // Suche nach Übereinstimmungen
                Match match18 = Regex.Match(tamGeraet.beschreibung, pattern18);

                // Überprüfe, ob eine Übereinstimmung gefunden wurde
                if (match18.Success)
                {
                    // Extrahiere die Zahl aus der Übereinstimmung
                    string extractedSAPNumber = match18.Value.Trim();
                    if (extractedSAPNumber.StartsWith("00000000"))
                    {
                        extractedSAPNumber = extractedSAPNumber.Remove(0, 8);
                    }
                    
                }
                else
                {
                    // Definiere das Muster für die Zahl
                    string pattern10 = @"\b\d{10}\b"; // Sucht nach einer 10-stelligen Zahl
                    // Suche nach Übereinstimmungen
                    Match match10 = Regex.Match(tamGeraet.beschreibung, pattern10);

                    // Überprüfe, ob eine Übereinstimmung gefunden wurde
                    if (match10.Success)
                    {
                        // Extrahiere die Zahl aus der Übereinstimmung
                        string extractedSAPNumber = match10.Value.Trim();

                    }

                }
            }
        }
        
        [Fact]
        public void ExecuteTamAssetImportTest()
        {
            
            AssetSyncProcessor assetSyncProcessor = new AssetSyncProcessor();
            //218579 - last 6014103
            //Sync PC=1 to INT
            List<int> invIds = new List<int>
            {

                2087430,2087431,2087432,2087433,2087435,2087436,2087437,2087438,2087448,2087452,2087454,2087457,2087458,2089132,2089133,2089501,2089502,2089503,2089504,2089505,2089510,2090255,2090256,2090257,2090258,2090259,2090260,2097216,2097217,2097218,2097219,2097220,2097230,2097231,2097232,2097233,2097234,2097235,2097236,2097237,2097238,2097405,2097406,2097407,2097408,2097409,2097410,2097411,2097412,2097413,2097414,2097415,2103830,2103831,2103832,2103833,2103834,2103835,2103836,2103837,2103838,2103839,2103842,2103843,2103844,2103845,2103846,2103847,2103852,2103853,2103854,2103855,2103857,2103858,2103859,2103860,2103861,2103862,2103863,2103864,2103865,2185072,2185077,2185078,2185079,2185080,2185081,2185082,2185083,2185084,2185087,2185088,2185089,2185090,2185091,2185092,2185093,2213980,2213981,2213982,2213983,2213984,2213985,2213986,2213987,2213988,2213989,2213990,2213991,2213992,2213993,2221272,2221273,2221274,2221275,2221276,2221277,2221278,2221279,2221280,2221281,2221283,2221284,2221285,2221286,2221287,2221288,2221289,2221290,2221291,2256055,2256056,2352141,2352142,2352143,2364070,2364071,2385449,2385450,2385452,2385453,2385454,2385455,2385457,2385458,2385463,2385470,2385472,2385485,2385490,2385491,2385492,2446770,2446771,2446772,2446773,2446774,2446803,2446804,2446805,2446806,2801689,2801834,2801840,2801871,2801872,2801873,2801876,2801877,2801878,2801881,2801891,2806952,2806953,2860694,2860697,2860698,2860699,2860702,2865750,2931044,2931045,2931046,2931047,2931048,2931049,2931050,2931054,2931055,2931056,2931058,2931059,2931060,2931061,2931062,2931063,2931064,3258178,3258179,3258180,3258181,3258182,3277338,3277339,3277340,3277341,3277342,3277343,3277344,3926526,3926527,3926528,3926529,3926530,3926531,3926532,3926534,3926535,4316971,4316972,4316973,4316974,4316975,4316976,4316977,4316978,4316979,4316980,4316981,4316982,4456459,4456676,4456693,4460825,4460828,4460832,4460833,4463422,4463423,4463424,4463425,4463426,4463433,4484357,4484360,4484361,4484362,4484363,4484366,4542216,4542217,4542218,4542225,4542226,4573655,4573662,4573663,4573666,4573667,4573668,4574744,4574745,4574746,4574747,4574762,4631305,4631306,4631307,4631308,4631309,4631310,4631311,4631312,4631313,4631314,4631315,4631316,4669698,4669701,4669702,4685886,4685889,4685890,4685891,4690926,4690927,4690928,4690929,4690930,4690931,4690932,4690933,4694549,4694550,4694551,4694554,4694555,4705263,4705264,4705265,4705266,4705267,4768689,4768690,4768691,4768694,4768695,5099827,5099832,5099835,5276534
            }; //5842238, 5842238 - test id to check why it has to be synced twice for setting stockroom 

            foreach (var inventarId in invIds)
            {
                assetSyncProcessor.ExecuteTamAssetImport(inventarId, new IncomingMsg() { Id = inventarId }, new TamCtx("TAMAccessEntitiesPROD"));
            }
           
        }

        [Fact]
        public void RunProcessorInMsgTest()
        {
            var inMsgProc = new IncomingMsgProcessor();
            inMsgProc.Process();
            
        }

        [Fact]
        public void TriggerEventProcessorTest()
        {
            

            TriggerEventProcessor eventProcessor = new TriggerEventProcessor();
            //eventProcessor.Process();
            eventProcessor.ImportEvent(6055, new TamCtx("TAMAccessEntitiesPROD"));
        }

        [Fact]
        public void ImportTamEventsTest()
        {
            using (var tam = new TamCtx("TAMAccessEntitiesINT"))
            {
                try
                {
                    tam.BeginTransaction();

                    var id = tam.Ctx.tamInventarTriggerevents.OrderBy(evt => evt.timestamp).ThenBy(evt => evt.id).First();
                    id.status = null;
                    var inv = tam.Ctx.tamInventar.Where(i => i.id == id.inventarId).FirstOrDefault();
                    inv.inv_status_id = 100;
                    tam.Ctx.SaveChanges(); // do not commit yet

                    var ids = tam.GetNewestTriggeredInventarIds();

                    if (ids.Count > 0)
                    {
                        var trigEvtsProc = new TriggerEventProcessor();
                        var evt = trigEvtsProc.ImportEvent(ids[0].Value, tam);

                        Assert.True(evt.Customer != null);
                        Assert.True(evt.CreateTime != null);

                    }

                }
                finally
                {
                    tam.RollBack();
                }
            }
        }

        [Fact]
        public void RunProcessorTest()
        {
            using (var tam = new TamCtx("TAMAccessEntitiesPROD")) using (var sasCtx = new SnowAssetSyncContext())
            {
                try
                {
                    tam.BeginTransaction();

                    var id = tam.Ctx.tamInventarTriggerevents.OrderBy(evt => evt.timestamp).ThenBy(evt => evt.id).First();
                    id.status = null;
                    var inv = tam.Ctx.tamInventar.Where(i => i.id == id.inventarId).FirstOrDefault();
                    inv.inv_status_id = 100;
                    tam.Ctx.SaveChanges(); // do not commit yet

                    var inMsgProc = new IncomingMsgProcessor();
                    var assetSyncProc = new DummyAssetSyncProcessor();

                    List<IncomingMsg> inMsgs = sasCtx.IncomingMsgs
                        .Where(im => im.Status == (int)InMsgStatus.NEW && im.JsonMessage != null)
                        .OrderBy(im => im.CreateTime).ThenBy(im => im.Stamp)
                        .ToList();

                    if (inMsgs.Count > 0)
                    {
                        var res = inMsgProc.handleMessage(inMsgs[0], assetSyncProc, sasCtx, tam);
                        Assert.Equal(1, res.Status);
                    }
                }
                finally
                {
                    tam.RollBack();
                }
            }
        }
        
        [Fact]
        public void GetSnowSysChoices()
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                IConfiguration config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
                var snowInstanz = config.GetValue<string>("SnowInstance");

                var instanzSettings = ctx.InstanceSettings.FirstOrDefault(i => i.InstanzName == snowInstanz);

                SnowApiClient snowApiClient = new SnowApiClient(instanzSettings);
                var restQueries = new SnowRestQueries(instanzSettings, snowApiClient);
                TamMapper mapper = new TamMapper(instanzSettings, restQueries);

                var resu = mapper.GetInvStatusMapping(202, "de");
                var result = restQueries.GetSnowSysChoiceModel("alm_asset", "install_status", "de");
            }
        }

        [Fact]
        public void TestM2MCompanyLocationQuery()
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                IConfiguration config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
                var snowInstanz = config.GetValue<string>("SnowInstance");

                var instanzSettings = ctx.InstanceSettings.FirstOrDefault(i => i.InstanzName == snowInstanz);

                SnowApiClient snowApiClient = new SnowApiClient(instanzSettings);
                var restQueries = new SnowRestQueries(instanzSettings, snowApiClient);

                var m2mMapping = restQueries.GetSnowM2MCompanyLocationModel("df5d75f81b12774064f77449cd4bcb04", "82a6edc51b96b38064f77449cd4bcbbd");

                var result = m2mMapping;
            }

            
        }

        [Fact]
        public void GetInventarClassAndLastBookingTime()
        {
            using (var tam = new TamCtx("TAMAccessEntitiesPROD")) using (var sasCtx = new SnowAssetSyncContext())
            {
                try
                {

                    int inventarToTest = 4992842;
                    TamModel tamModel = new TamModel(inventarToTest, tam);

                    var result = tamModel.Tam.GetTamClassificationLastBookTime(inventarToTest);

                    var classificationId = result.ClassificationId;
                    var lastBookingDate = result.LastBookingDate;


                }
                catch(Exception ex)
                {
                    
                }
            }
        }

        [Fact]
        public void GetAssetClassification()
        {
            using (var tam = new TamCtx("TAMAccessEntitiesPROD")) using (var sasCtx = new SnowAssetSyncContext())
            {
                try
                {

                    int inventarToTest = 3983307;
                    TamModel tamModel = new TamModel(inventarToTest, tam);

                    var classification = tamModel.Tam.GetAssetClassification(inventarToTest);

                    Assert.Null(classification);
                    
                }
                catch (Exception ex)
                {

                }
            }
        }


    }

    class DummyAssetSyncProcessor : AssetSyncProcessor
    {
        public override void ExecuteTamAssetImport(int inventarId, IncomingMsg incomingMsg, TamCtx tamCtx = null)
        {

        }
    }
}
