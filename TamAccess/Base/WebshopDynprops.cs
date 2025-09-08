#region Usings

using System.Collections.Generic;
using System.Linq;

#endregion

namespace TamAccess.Base
{
    public partial class Tam
    {
        /// <summary>
        /// get a list of DPHolders containing the WebshopDynprops and the associated values for this OrderItem
        /// ordered by TAM Core logic - implicit - deterministic??
        /// </summary>
        /// <param name="inventarId"></param>
        /// <returns></returns>
        public List<DPHolder> GetDynProps(int inventarId)
        {
            return (from    wds in _tamEntities.tamWebshop_dynprops_saved
                    where   wds.inventar_id == inventarId
                    join    wd in _tamEntities.tamWebshop_dynprops on wds.webshop_dynprops_id equals wd.id
                    select new DPHolder { saved = wds, dynprops = wd }).ToList();
        }

        /// <summary>
        /// get a list of DPHolders containing the WebshopDynprops and the associated values for this OrderItem 
        /// ordered by webshop_dynprops_saved.id
        /// </summary>
        /// <param name="inventarId"></param>
        /// <returns></returns>
        public List<DPHolder> GetDynPropsOrderByWdsId(int inventarId)
        {
            return (from wds in _tamEntities.tamWebshop_dynprops_saved
                    where wds.inventar_id == inventarId
                    join wd in _tamEntities.tamWebshop_dynprops on wds.webshop_dynprops_id equals wd.id
                    orderby wds.id
                    select new DPHolder { saved = wds, dynprops = wd }).ToList();
        }

        /// <summary>
        /// get the TAM1.0 WebshopDynprops defined for the Geraet with ID
        /// </summary>
        /// <param name="geraetId"></param>
        /// <returns></returns>
        public List<tamWebshop_dynprops> GetWebshopDynprops(int geraetId)
        {
            return _tamEntities.tamWebshop_dynprops.Where(wd => wd.list == "geraete" && wd.list_id == geraetId)
                .OrderBy(wd => wd.id).ToList();
        }

    }

    public class DPHolder
    {
        public tamWebshop_dynprops dynprops { get; set; }
        public tamWebshop_dynprops_saved saved { get; set; }

        public override bool Equals(object obj)
        {
            var o = obj as DPHolder;
            if (o != null)
            {
                return dynprops.id == o.dynprops.id && saved.id == o.saved.id;
            }
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return dynprops.id + saved.id;
        }
    }
}