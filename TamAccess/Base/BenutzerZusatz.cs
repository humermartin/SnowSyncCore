using System;
using System.Linq;
using TamAccess.TransferObjects;

namespace TamAccess.Base 
{
    public partial class Tam
    {

        public tamM_xxx_benutzer_zusatz GetZusatzByBenutzerId(int benutzerId)
        {
            return _tamEntities.tamM_xxx_benutzer_zusatz.FirstOrDefault(bz => bz.endoflife_id == null && bz.benutzer_id == benutzerId);
        }

        public BenutzerZusatz GetBenutzerZusatz(int benutzerId)
        {
            var zusatz = GetZusatzByBenutzerId(benutzerId);
            if (zusatz != null)
            {
                return new BenutzerZusatz(zusatz);
            }
            return new BenutzerZusatz(benutzerId);
        }

        /// <summary>
        /// supports CREATE and UPDATE:
        /// Create: UpdateZusatz(new BenutzerZusatz { prop = val })
        /// Update: UpdateZusatz(GetBenutzerZusatz(someId))
        /// </summary>
        /// <param name="zusatz"></param>
        /// <returns></returns>
        public BenutzerZusatz UpdateZusatz(BenutzerZusatz zusatz)
        {
            MoveToHistory(zusatz);
            return CreateZusatz(zusatz);
        }

        private void MoveToHistory(BenutzerZusatz zusatz)
        {
            _tamEntities.Entry(zusatz.Value).State = System.Data.Entity.EntityState.Detached;
            var bz = new TAMAccessEntities().tamM_xxx_benutzer_zusatz.FirstOrDefault(z => z.endoflife_id == null && z.benutzer_id == zusatz.Value.benutzer_id);
            if (bz != null)
            {
                bz.endoflife = DateTime.Now;
                bz.endoflife_id = TamAccessDummyEndoflifeId;
                _tamEntities.tamM_xxx_benutzer_zusatz.Attach(bz);
                _tamEntities.Entry(bz).State = System.Data.Entity.EntityState.Modified;
                log.Info("MoveToHistory: id=" + bz.id + ", benutzerId=" + bz.benutzer_id);
            }
        }


        public BenutzerZusatz CreateZusatz(BenutzerZusatz zusatz)
        {
            var bz = zusatz.AsEntity();
            _tamEntities.Entry(bz).State = System.Data.Entity.EntityState.Added;
            bz.endoflife = DateTime.Parse("3000-01-01 00:00");
            bz.endoflife_id = null;
            bz.startoflife = DateTime.Now;
            bz.startoflife_id = TamAccessDummyEndoflifeId;
            var added = _tamEntities.tamM_xxx_benutzer_zusatz.Add(bz);
            log.Info("created benutzer_zusatz[" + added.id + "] for benutzerId=" + added.benutzer_id + ", user=" + added.startoflife_id);
            return new BenutzerZusatz(added);
        }

    }
}
