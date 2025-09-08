using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SnowSyncCoreRepository.Data;

namespace SnowSyncCoreRepository.Models.Base
{
    public class BaseModel
    {
        public List<TEntity> All<TEntity>() where TEntity : class
        {
            using (SnowAssetSyncContext ctx = new SnowAssetSyncContext())
            {
                return ctx.Set<TEntity>().ToList();
            }
        }

    }
}
