using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using SnowSyncCoreRepository.Data.Models;

namespace SnowSyncCoreRepository.Data
{
    public partial class SnowAssetSyncContext
    {
        public enum CustomerName { Tam }

        public Customer CustomerBy(CustomerName name)
        {
            return Customers.Where(c => c.Name == name.ToString()).FirstOrDefault();
        }
    }
}
