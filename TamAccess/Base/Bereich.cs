using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Base
{
    public partial class Tam
    {
        public List<tamBereich> GetBereiche(string bezeichnung)
        {
            return _tamEntities.tamBereich.Where(g => g.endoflife_id == null && g.bezeichnung == bezeichnung).ToList();
        }

        public tamBereich GetBereich(int id)
        {
            return _tamEntities.tamBereich.Where(g => g.endoflife_id == null && g.id == id).SingleOrDefault();
        }

        public tamBereich GetBereich(string bezeichnung, int bereichId)
        {
            return _tamEntities.tamBereich.Where(g => g.endoflife_id == null && g.bereich_id == bereichId && g.bezeichnung == bezeichnung).SingleOrDefault();
        }
    }
}
