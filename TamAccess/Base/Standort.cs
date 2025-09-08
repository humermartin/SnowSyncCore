using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TamAccess.Base;

namespace TamAccess.Base
{
    public partial class Tam
    {
        public List<tamStandort> GetStandortList(int bereichId)
        {
            return _tamEntities.tamStandort.Where(g => g.endoflife_id == null && g.bereich_id == bereichId).ToList();
        }

        public tamStandort GetStandort(int id)
        {
            return _tamEntities.tamStandort.SingleOrDefault(g => g.endoflife_id == null && g.id == id);
        }

        public tamStandort GetStandort(string bezeichnung, int bereichId)
        {
            return _tamEntities.tamStandort.SingleOrDefault(g => g.endoflife_id == null && g.bereich_id == bereichId &&
                                                          (g.bezeichnung == bezeichnung || (g.anschrift + " " + g.plz + " " + g.ort) == bezeichnung));
        }
    }
}
