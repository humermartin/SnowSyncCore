using System;

namespace TamAccess.TransferObjects
{
    [Serializable]
    public class User : ITamTransfer
    {
        BenutzerZusatz _Zusatz;

        public int Id { get; set; }
        public int BereichId { get; set; }
        public String Uid { get; set; }
        public String PersonalNr { get; set; }
        public String Nachname { get; set; }
        public String Vorname { get; set; }
        public String Titel { get; set; }
        public String Email { get; set; }
        public String TelefonFest { get; set; }
        public String TelefonMobil { get; set; }
        public String Fax { get; set; }
        public String Sprache { get; set; }
        public String Bemerkung { get; set; }
        public int? FirmaId { get; set; }
        public int KostenstelleId { get; set; }
        public int StandortId { get; set; }
        public String Stock { get; set; }
        public String Zimmer { get; set; }
        public Boolean WebUser { get; set; }
        public bool? AusEx { get; set; }
        public bool? Anzeigen { get; set; }
        public bool? AusCD { get; set; }
        public bool Hauptuser { get; set; }
        public int ErzeugerId { get; set; }
        public int RegionId { get; set; }
        public String ExecutiveCorporateAccount { get; set; }
        public bool InternalFlag { get; set; }
        public BenutzerZusatz Zusatz {
            get { return _Zusatz; }
            set { _Zusatz = value; }
        }
        public User UserManager { get; set; }

        public User()
        {
        }

        public User(tamBenutzer entity)
        {
            Id = entity.id;
            BereichId = entity.bereich_id;
            Uid = entity.uid;
            PersonalNr = entity.personal_nr;
            Nachname = entity.nachname;
            Vorname = entity.vorname;
            Titel = entity.titel;
            Email = entity.email;
            TelefonFest = entity.telefon_fest;
            TelefonMobil = entity.telefon_mobil;
            Fax = entity.fax;
            Sprache = entity.sprache;
            Bemerkung = entity.bemerkung;
            FirmaId = entity.firma_id;
            KostenstelleId = entity.kostenstelle_id;
            StandortId = entity.standort_id;
            RegionId = entity.region_id;
            Stock = entity.standort_stock;
            Zimmer = entity.standort_zimmer;
            WebUser = entity.WebUser.HasValue && entity.WebUser.Value;
            AusEx = entity.aus_ex;
            AusCD = entity.aus_cd;
            Anzeigen = entity.anzeigen;
            Hauptuser = entity.hauptuser;
            ErzeugerId = entity.startoflife_id;
            ExecutiveCorporateAccount = entity.executiveCorporateAccount;
            InternalFlag = "1".Equals(entity.internalflag);
        }

        public override string ToString()
        {
            return "User["+Id+"] uid="+Uid+", nn="+Nachname+", vn="+Vorname+", faId="+FirmaId+"rgId="+RegionId+", stId="+StandortId+", ksId="+KostenstelleId;
        }
    }

    [Serializable]
    public class BenutzerZusatz : ITamTransfer
    {
        public BenutzerZusatz(int benutzerId) 
        {
            Value = new tamM_xxx_benutzer_zusatz { benutzer_id = benutzerId };
        }
        public BenutzerZusatz(tamM_xxx_benutzer_zusatz bz)
        {
            Value = bz;
        }

        public tamM_xxx_benutzer_zusatz AsEntity(tamM_xxx_benutzer_zusatz value = null)
        {
            if (value != null) {
                Value = value;
            }
            return Value;
        }

        public tamM_xxx_benutzer_zusatz Value { get; private set;}
    }
}
