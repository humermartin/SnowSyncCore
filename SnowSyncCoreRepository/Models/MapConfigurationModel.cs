using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices.ComTypes;
using log4net;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Data.Models;

namespace SnowSyncCoreRepository.Models
{

    public class MapConfigurationModel
    {

        /// <summary>
        /// Member which holds the log4net logger
        /// </summary>
        protected static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType);

        /// <summary>
        /// load map configuration by customerId, snowtable, customertable
        /// </summary>
        /// <param name="customerId"></param>
        /// <param name="servicenowTable"></param>
        /// <param name="customerTable"></param>
        /// <returns></returns>
        public MappingConfigurations LoadMappingConfiguration(Guid customerId, string servicenowTable, string customerTable)
        {
            if (customerId != Guid.Empty && !string.IsNullOrWhiteSpace(servicenowTable) && !string.IsNullOrWhiteSpace(customerTable))
            {
                using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                {
                    MappingConfigurations mappingConfigurations = ctx.MappingConfigurations.FirstOrDefault(m => m.CustomerId == customerId && m.ServiceNowTable == servicenowTable && m.CustomerTable == customerTable);

                    return mappingConfigurations;

                }
            }
            
            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: Failed to load configuration because of missing parameters");
            return null;
        }

        /// <summary>
        /// load map configuration by customerName, snowtable, customertable
        /// </summary>
        /// <param name="customerName"></param>
        /// <param name="servicenowTable"></param>
        /// <param name="customerTable"></param>
        /// <returns></returns>
        public MappingConfigurations LoadMappingConfiguration(string customerName, string servicenowTable, string customerTable)
        {
            
            if (!string.IsNullOrWhiteSpace(customerName) && !string.IsNullOrWhiteSpace(servicenowTable) && !string.IsNullOrWhiteSpace(customerTable))
            {
                using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                {
                    var customer = ctx.Customers.FirstOrDefault(c => c.Name.ToLower().Equals(customerName.ToLower()));
                    if (customer != null)
                    {
                        MappingConfigurations mappingConfigurations = ctx.MappingConfigurations.FirstOrDefault(m => m.CustomerId == customer.Id && m.ServiceNowTable == servicenowTable && m.CustomerTable == customerTable);
                        return mappingConfigurations;
                    }
                }
            }

            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: Failed to load configuration because of missing parameters");
            return null;
        }

        /// <summary>
        /// load map configuration by name
        /// </summary>
        /// <param name="configurationName"></param>
        /// <returns></returns>
        public MappingConfigurations LoadMappingConfiguration(string configurationName)
        {
            if (!string.IsNullOrWhiteSpace(configurationName))
            {
                using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                {
                    MappingConfigurations mappingConfigurations = ctx.MappingConfigurations.FirstOrDefault(m => m.Name == configurationName);

                    return mappingConfigurations;

                }
            }

            Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: Failed to load configuration because of missing configuration name");
            return null;
        }

        /// <summary>
        /// add mapping configuration
        /// </summary>
        /// <param name="mappedObject"></param>
        public void AddMappingConfiguration(MappedObject mappedObject)
        {
            try
            {
                using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
                {
                    MappingConfigurations mappingConfigurations = new MappingConfigurations();

                    mappingConfigurations.Id = Guid.NewGuid();
                    mappingConfigurations.Name = $"{mappedObject.Customer.ToLower()}_{mappedObject.SnowTable.ToLower()}_{mappedObject.CustomerTable.ToLower()}";
                    mappingConfigurations.ServiceNowTable = mappedObject.SnowTable;
                    mappingConfigurations.CustomerTable = mappedObject.CustomerTable;
                    mappingConfigurations.Configuration = JsonConvert.SerializeObject(mappedObject);
                    mappingConfigurations.CustomerId = ctx.Customers.FirstOrDefault(c => c.Name == mappedObject.Customer).Id;
                    mappingConfigurations.Created = DateTime.Now;
                    mappingConfigurations.LastChanged = DateTime.Now;

                    ctx.MappingConfigurations.Add(mappingConfigurations);
                    ctx.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Log.Error($"{MethodBase.GetCurrentMethod()?.Name}. Error: {ex.Message}. {ex.InnerException}");
            }
            
        }

        /// <summary>
        /// validate configuration parameters
        /// </summary>
        /// <param name="mappedObject"></param>
        /// <returns></returns>
        public List<MessageModel> ValidateMappedObject(MappedObject mappedObject)
        {
            List<MessageModel> messageList = new List<MessageModel>();

            if (mappedObject == null)
            {
                messageList.Add(new MessageModel { Message = "Mapped Object is null." });
                return messageList;
            }

            if (string.IsNullOrWhiteSpace(mappedObject.Customer))
            {
                messageList.Add(new MessageModel { Message = "No Customer selected." });
            }

            if (string.IsNullOrWhiteSpace(mappedObject.SnowTable))
            {
                messageList.Add(new MessageModel { Message = "No ServiceNow table selected." });
            }

            if (string.IsNullOrWhiteSpace(mappedObject.CustomerTable))
            {
                messageList.Add(new MessageModel { Message = "No customer table selected." });
            }

            if (mappedObject.MappedColumns == null || !mappedObject.MappedColumns.Any())
            {
                messageList.Add(new MessageModel { Message = "No columns are mapped or mapping failed." });
            }

            return messageList;
        }
    }
}
