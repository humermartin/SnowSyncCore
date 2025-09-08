using System.Collections.Generic;
using System.Linq;

namespace TamAccess.Base
{
    public partial class Tam
    {

        /// <summary>
        /// select the inventarIds of tamTriggerevents, that have been touched and not yet handled
        /// </summary>
        /// <param name="status"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<int?> GetNewestTriggeredInventarIds(int? status = null, int limit = 1000) //1000
        {
            return _tamEntities.tamInventarTriggerevents
                .Where(e => (status == null && e.status == null) || (status != null && status == e.status))
                .OrderBy(e => e.timestamp).ThenBy(e => e.id)
                .GroupBy(e => e.inventarId)
                .Select(e => e.Key)
                .Take(limit)
                .ToList();
        }

        public List<tamInventarTriggerevent> GetNewestInventarTriggerevents(int inventarId, int? status = null, int limit = 1000)
        {
            return _tamEntities.tamInventarTriggerevents
                .Where(e => e.inventarId == inventarId && (status == null && e.status == null) || (status != null && status == e.status))
                .OrderBy(e => e.timestamp).ThenBy(e => e.id)
                .Take(limit)
                .ToList();
        }

    }
}
