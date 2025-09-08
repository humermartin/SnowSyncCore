using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.TransferObjects
{
    [Serializable]
    public class Inventory
    {
        public tamInventar inventar { get; set; }
        public tamGeraet geraet { get; set; }
        public tamGeraet_typ geraetTyp { get; set; }
        public tamWF_Instance_Status wfStatus { get; set; }

        public bool Deletion { get; set; }
        /// <summary>
        /// the order item, that tiggered the deletion
        /// </summary>
        public Inventory triggerInventory { get; set; }
        public tamVertrag Contract { get; set; }
    }
}
