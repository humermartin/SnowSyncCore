using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Base
{
    public partial class Tam
    {
        public List<tamKostenstelle> GetKostenstellen(int bereichId)
        {
            return _tamEntities.tamKostenstelle.Where(g => g.endoflife_id == null && g.bereich_id == bereichId).ToList();
        }

        public tamKostenstelle GetKostenstelle(int id)
        {
            return _tamEntities.tamKostenstelle.SingleOrDefault(g => g.endoflife_id == null && g.id == id);
        }

        public tamKostenstelle GetKostenstelle(string bezeichnung, int bereichId)
        {
            return _tamEntities.tamKostenstelle.SingleOrDefault(g => g.endoflife_id == null && g.bereich_id == bereichId &&
                                                              (g.bezeichnung == bezeichnung 
                                                              || g.bezeichnung + " " + g.nummer == bezeichnung 
                                                              || g.nummer + " " + g.bezeichnung == bezeichnung) );
        }

    }
}
