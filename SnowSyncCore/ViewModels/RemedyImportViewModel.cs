using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using SnowSyncCoreRepository.Data.Models;
using SnowSyncCoreRepository.Models;

namespace SnowSyncCore.ViewModels
{
    public class RemedyImportViewModel
    {
        public Guid StageId { get; set; }

        public List<SelectListItem> StageIdList { get; set; }

        public List<UserCoreStaging> RemedyUserList { get; set; }

        public int RemedyUserListTotalCount { get; set; }

        public List<UsedServiceNowInstances> UsedServiceNowInstances { get; set; }
    }
}
