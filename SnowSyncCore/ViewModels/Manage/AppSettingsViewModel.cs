using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using SnowSyncCoreRepository.Models;
using SnowSyncCoreRepository.NotificationHelper;

namespace SnowSyncCore.ViewModels.Manage
{
    public class AppSettingsViewModel
    {
        public NotificationSettings NotificationSettings { get; set; }

        public NotificationByType NotificationByType { get; set; }

        public SnowInstances SnowInstances { get; set; }
        
        public int TamCustomer { get; set; }

        public List<SelectListItem> TamCustomers { get; set; }

        public string TamCustomerIds { get; set; }

        public CustomerMasterDataUpdate CustomerMasterDataUpdate { get; set; }

        public int TamExcludedModelCategory { get; set; }

        public string TamExcludedModelCategories { get; set; }

        public int TamExcludedSoftwareModel { get; set; }

        public int TamExcludedHardwareModel { get; set; }

        public string TamExcludedSoftwareModels { get; set; }

        public string TamExcludedHardwareModels { get; set; }

        public bool InterfaceMonitoring { get; set; }
        

        
    }
}
