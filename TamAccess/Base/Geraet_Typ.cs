#region Usings

using System.Collections.Generic;
using System.Linq;

#endregion

namespace TamAccess.Base
{
    public partial class Tam
    {

        public tamGeraet_typ GetGeraetTyp(int geraetTypId)
        {
            tamGeraet_typ ger = (from geraetTyp in _tamEntities.tamGeraet_typ
                                           where geraetTyp.endoflife_id == null &&
                                                 geraetTyp.id == geraetTypId
                                           select geraetTyp).SingleOrDefault();
            return ger;
        }
        
        public IEnumerable<tamGeraet_typ> GetDistinctList(int bereichId, IEnumerable<int> geratetypid)
        {
            IEnumerable<tamGeraet_typ> ger = (from geraetTyp in _tamEntities.tamGeraet_typ
                                           where geraetTyp.endoflife_id == null &&
                                                 geraetTyp.bereich_id == bereichId &&
                                                 geratetypid.Contains(geraetTyp.id)
                                           select geraetTyp);

            return ger.ToList();
        }
    }
}