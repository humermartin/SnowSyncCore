using SnowSyncCoreRepository.Data;
using SnowSyncCoreRepository.Data.Models;
using SnowSyncCoreRepository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SnowSyncCoreRepository.Access
{
    public class Customers
    {

        public Customer ByName(string name)
        {
            using(var ctx = new SnowAssetSyncContext())
            {
                return ctx.Customers.Where(c => c.Name == name).FirstOrDefault();
            }
        }


    }
}
