using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TamAccess.Base;

namespace TamAccess
{
    public partial class tamInventar
    {
        public override string ToString()
        {
            return $"TamInventar[{id},{inv_status_id},{bereich_id}]";
        }
        public bool InBetrieb { 
            get { return 
                    inv_status_id >= (int)TAMEnums.InvStatusID.in_Betrieb && 
                    inv_status_id < (int)TAMEnums.InvStatusID.auf_Lager; 
            } 
        }

        public bool AufLager {
            get { return inv_status_id == (int)TAMEnums.InvStatusID.auf_Lager; }
        }

        public bool AusserBetrieb
        {
            get { return inv_status_id > (int)TAMEnums.InvStatusID.auf_Lager; }
        }
    }
}
