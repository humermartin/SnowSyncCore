using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Base
{
    public partial class Tam
    {
        public List<tamFirma> GetList(int bereichId)
        {
            return _tamEntities.tamFirma.Where(g => g.endoflife_id == null && g.bereich_id == bereichId).ToList();
        }

        public tamFirma GetFirma(int id)
        {
            return _tamEntities.tamFirma.Where(g => g.endoflife_id == null && g.id == id).SingleOrDefault();
        }

        public tamFirma GetFirma(string bezeichnung, int bereichId)
        {
            return _tamEntities.tamFirma.Where(g => g.endoflife_id == null && g.bereich_id == bereichId && g.bezeichnung == bezeichnung).SingleOrDefault();
        }

        /// M-Firma
        public List<tamM_firma> GetMFirmaList(int bereichId)
        {
            return _tamEntities.tamM_firma.Where(g => g.endoflife_id == null && g.bereich_id == bereichId).ToList();
        }

        public tamM_firma GetMFirma(int id)
        {
            return _tamEntities.tamM_firma.Where(g => g.endoflife_id == null && g.id == id).SingleOrDefault();
        }

        public tamM_firma GetMFirma(string bezeichnung, int bereichId)
        {
            return _tamEntities.tamM_firma.Where(g => g.endoflife_id == null && g.bereich_id == bereichId && g.bezeichnung == bezeichnung).SingleOrDefault();
        }
    }
}
