using System;

namespace TamAccess.TransferObjects
{
    [Serializable]
    public class Demand
    {
        public int Id { get; set; }
        public String Bemerkung { get; set; }
        public int ErzeugerId { get; set; }
        public int PersonId { get; set; }
        public int AuftraggeberId { get; set; }

        public tamBedarf TamBedarf { get; private set; }

        public Demand(tamBedarf entity)
        {
            Id = entity.id;
            Bemerkung = entity.bemerkung;
            ErzeugerId = entity.erzeuger_id;
            PersonId = entity.person_id;
            AuftraggeberId = entity.auftraggeber_id;
            TamBedarf = entity;
        }
    }
}
