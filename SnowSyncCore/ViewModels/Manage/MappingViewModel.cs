using System;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Data.Models;
using SnowSyncCoreRepository.SnowConnector;
using TamAccess.Model;

namespace SnowSyncCore.ViewModels.Manage
{
    public class MappingViewModel
    {
        public TableSchema TableSchema { get; set; }
        
        public TableList TableList { get; set; }

        public IEnumerable<SelectListItem> CompanyList { get; set; }

        public Guid CompanyId { get; set; }

        public string SelectedServiceNowTable { get; set; }

        public bool ShowObjectSection { get; set; }

        public string SelectedCustomerTable { get; set; }
        
        public List<TamTable> TamTableList { get; set; }
        
        public IEnumerable<SelectListItem> TamTableColumns { get; set; }
        
        public string SelectedTamColumnId { get; set; }

        public Guid SelectedCompanyId { get; set; }
        

        /// <summary>
        /// check if config with same tables for same customer exists
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public MappingConfigurations CheckConfigurations(MappingViewModel model)
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                var mappingConfiguration = ctx.MappingConfigurations.FirstOrDefault(c =>
                    c.CustomerId == CompanyId &&
                    c.ServiceNowTable.ToLower().Equals(model.SelectedServiceNowTable.ToLower()) &&
                    c.CustomerTable.ToLower().Equals(model.SelectedCustomerTable));

                return mappingConfiguration;
            }
        }
    }
}
