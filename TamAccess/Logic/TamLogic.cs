using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TamAccess.TransferObjects;

namespace TamAccess.Logic
{
    public partial class TamLogic : TamAccess.Base.Tam
    {

        public List<Device> ToBenutzer(int benutzerId, List<Device> devices, bool inTransit)
        {
            foreach (var device in devices)
            {
                ToBenutzer(benutzerId, device, inTransit);
            }
            SaveChanges();
            return devices;
        }

        public Device ToBenutzer(int benutzerId, Device device, bool inTransit)
        {
            tamBenutzer benutzer = GetBenutzer(benutzerId);
            tamInventar inv;
            if (device.InventarId != 0 || !string.IsNullOrEmpty(device.InventarNr)) {
                inv = device.InventarId > 0 ? GetInventar(device.InventarId) : GetInventarByInventarNr(device.InventarNr, benutzer.bereich_id);
            } 
            else
            {
                inv = GetInventarByLager(device.LagerId, device.GeraetId);
            }

            inv = ChangeInventarBenutzer(inv.id, benutzerId, Base.TAMEnums.InvStatusID.in_Betrieb, device.ParentInventarId, device.ArsTicket, inTransit);
            device.Inventar = inv;

            return device;
        }

    }
}
