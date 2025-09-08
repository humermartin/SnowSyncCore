using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Base
{
    public partial class Tam
    {

        public tamVertrag GetVertrag(int vertragId)
        {
            var query = (from ver in _tamEntities.tamVertrag
                         where ver.endoflife_id == null && ver.id == vertragId
                         select ver);
            return query.FirstOrDefault();
        }

        public Contract GetContract(int vertragPositionId)
        {
            var query = (from ver in _tamEntities.tamVertrag
                         join pos in _tamEntities.tamWartungspartner on ver.id equals pos.vertrag_id
                         where ver.endoflife_id == null && pos.id == vertragPositionId
                         select new Contract{ Vertrag = ver, Wartungspartner = pos });
            return query.FirstOrDefault();
        }

        public class Contract
        {
            public tamVertrag Vertrag { get; set; }
            public tamWartungspartner Wartungspartner { get; set; }
        }
    }
}
