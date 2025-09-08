using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Base
{
    public partial class Tam
    {

        public IQueryable<tamBEDARF_INVENTAR> GetBedarfForInventar(int inventarId)
        {
            return from bedInv in _tamEntities.tamBEDARF_INVENTAR
                where bedInv.inventar_id == inventarId
                       select bedInv;
        }

        public IQueryable<tamBEDARF_INVENTAR> GetBedarfInventars(tamBEDARF_INVENTAR bedInv)
        {
            return from bi in _tamEntities.tamBEDARF_INVENTAR
                   where bi.bedarf_id == bedInv.bedarf_id
                       select bi;
        }

        public IQueryable<tamInventar> GetInvsForBedarfInv(tamInventar inventar)
        {
            return from inv in _tamEntities.tamInventar
                       join bi in 
                            from bb in _tamEntities.tamBEDARF_INVENTAR
                            where (from b in _tamEntities.tamBEDARF_INVENTAR where b.inventar_id == inventar.id select b.bedarf_id).Contains(bb.bedarf_id.Value)
                            select bb
                       on inv.id equals bi.inventar_id
                   select inv;
        }
    }
}
