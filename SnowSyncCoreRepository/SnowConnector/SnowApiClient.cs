using log4net;
using Newtonsoft.Json;
using SnowSyncCoreRepository.Data.Models;
using SnowSyncCoreRepository.Enums;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.SnowKeyModels.ResponseModels;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using Newtonsoft.Json.Linq;
using SnowSyncCoreRepository.Data;

namespace SnowSyncCoreRepository.SnowConnector
{
    /// <summary>
    /// Client for the ServiceNow REST TableAPI.
    /// </summary>
    /// Property names in the supplied type must match ServiceNow field names to be retrieved in a record from the specified table.</typeparam>
    public class SnowApiClient : SnowClient
    {
        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);

        /// <summary>
        /// Member which hold the single root element result
        /// </summary>
        protected const string SingelResultRoot = "{\"result\":{";

        /// <summary>
        /// Gets the Service Now InstanceTableApiUrl
        /// </summary>
        protected string InstanceTableApiUrl => "https://" + InstanceName + ".service-now.com/api/now/table/" + TableName;

        /// <summary>
        /// Gets or sets the InstanceUrl
        /// </summary>
        protected string InstanceUrl => "https://" + InstanceName + ".service-now.com/";

        public SnowApiClient(InstanceSettings settings) : base(settings)
        {
        }

        /// <summary>
        /// Respone parse exception
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        private string ParseWebException(WebException ex)
        {
            string message = ex.Message + "\n\n";

            if (ex.Response != null)
            {
                var resp = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                dynamic obj = JsonConvert.DeserializeObject(resp);

                message = "status: " + obj.status + "\n";
                message += ex.Message + "\n\n";
                message += "message: " + obj.error.message + "\n";
                message += "detail: " + obj.error.detail + "\n";
            }

            return message;
        }

        /// <summary>
        /// Retrieves a record set in the response (as a list) based on the query result.
        /// </summary>
        /// <returns>A RestResponse containing a result list of T (if successful) along with any error messages (if any).</returns>
        public TableSchema GetSchema(string table)
        {
            try
            {
                var jResult = ServiceNowClient.DownloadString(InstanceUrl +"api/now/table/sys_dictionary?sysparm_query=name%3D" + table);
                return JsonConvert.DeserializeObject<TableSchema>(jResult);
            }
            catch (WebException ex)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: {ex.Message}, {ex.InnerException}");
            }
            catch (Exception ex)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: {"An error occured retrieving the REST response: " + ex.Message}, {ex.InnerException}");
            }

            return null;
        }

        /// <summary>
        /// Retrieves a record set in the response (as a list) based on the query result.
        /// </summary>
        /// <returns>A RestResponse containing a result list of T (if successful) along with any error messages (if any).</returns>
        public TableList GetAllTables()
        {
            try
            {
                var jResult = ServiceNowClient.DownloadString(InstanceUrl + "api/now/table/sys_db_object");
                var tableList = JsonConvert.DeserializeObject<TableList>(jResult);
                tableList.SnowTables.OrderBy(t => t.Name);
                return tableList;
            }
            catch (WebException ex)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: {ex.Message}, {ex.InnerException}");
            }
            catch (Exception ex)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: {ex.Message}, {ex.InnerException}");
            }

            return null;
        }

        /// <summary>
        /// Retrieves a record set in the response (as a list) based on the query result.
        /// </summary>
        /// <returns>A RestResponse containing a result list of T (if successful) along with any error messages (if any).</returns>
        public RestQueryResponse GetByQuery(string query, string snowInstance)
        {
            try
            {
                var response = new RestQueryResponse();

                try
                {
                    using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                    {
                        var instanzSettings = ctx.InstanceSettings.FirstOrDefault(i => i.InstanzName == snowInstance);
                        if (instanzSettings != null)
                        {
                            var snowApiClient = new SnowApiClient(instanzSettings);
                            response.RawJson = snowApiClient.ServiceNowClient.DownloadString(query);
                        }
                        else
                        {
                            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: Cannot execute Query: {query} because of null instance parameter");
                        }
                    }
                }
                catch (WebException ex)
                {
                    var msg = ParseWebException(ex);
                    Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: {msg}, Query: {query}");
                }
                catch (Exception ex)
                {
                    Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: {ex.Message}, Query: {query}");
                }

                if (response.RawJson.StartsWith(SingelResultRoot))
                {
                    JObject parsedJObject = JObject.Parse(response.RawJson);
                    response.RawJson = parsedJObject.SelectToken("result", false).ToString();
                }
                
                RestQueryResponse tmp = JsonConvert.DeserializeObject<RestQueryResponse>(response.RawJson);
                if (tmp != null)
                {
                    response.Result = tmp.Result;
                }
                
                return response;
            }
            catch (Exception e)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name} Query: {query}, Error: {e.Message}");
                throw;
            }
            
        }

        /// <summary>
        /// Creates a service now glide record 
        /// </summary>
        /// <returns>A RestResponse containing the result of created service now glide record.</returns>
        public SnowRootObject<T> CreateOrUpdateGlideRecord<T>(string query, PostMethodEnum method, string jsonObject, string snowInstance)
        {
            var response = new RestQueryResponse();

            try
            {
                using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                {
                    var instanzSettings = ctx.InstanceSettings.FirstOrDefault(i => i.InstanzName == snowInstance);
                    if (instanzSettings != null)
                    {
                        var snowApiClient = new SnowApiClient(instanzSettings);
                        response.RawJson = snowApiClient.ServiceNowClient.UploadString(query, method.ToString(), jsonObject);
                    }
                    else
                    {
                        Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: Cannot execute Query: {query} because of null instance parameter");
                    }
                }
                
                //response.RawJson = ServiceNowClient.UploadString(query, method.ToString(), jsonObject);

            }
            catch (WebException ex)
            {
                var msg = ParseWebException(ex);
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: {msg}, Query: {query}, Json: {jsonObject}");
            }
            catch (Exception ex)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: {ex.Message}, Query: {query}, Json: {jsonObject}");
            }

            SnowRootObject<T> tmp = JsonConvert.DeserializeObject<SnowRootObject<T>>(response.RawJson);
            return tmp;
        }

    }
}
