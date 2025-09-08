using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.TransferObjects
{
    [Serializable]
    public class Device
    {
        public Device() { }
        public Device(int inventarId, string inventarNr, int changedByBenutzerId, string ArsTicket)
        {
            this.InventarId = inventarId;
            this.InventarNr = inventarNr;
            this.ArsTicket = ArsTicket;
        }

        public Device(int geraetId, int lagerId, string ArsTicket)
        {
            this.GeraetId = geraetId;
            this.LagerId = lagerId;
            this.ArsTicket = ArsTicket;
        }

        public int InventarId;
        public string InventarNr;
        public int GeraetId;
        public int LagerId;
        public string ArsTicket;
        public int? ParentInventarId;

        public tamInventar Inventar;
    }
}
