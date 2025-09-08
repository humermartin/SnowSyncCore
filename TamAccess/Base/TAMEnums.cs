using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Base
{
    public class TAMEnums
    {
        public enum InvStatusID
        {
            Bedarfsmeldung_erstellt = 10,
            Bedarfsmeldung_genehmigt = 20,
            Bedarfsmeldung_abgelehnt = 21,
            Fachbereich_zugeordnet = 22,
            Geräte__Typ_geändert = 23,
            Wiederverwendung_für_neue_Bedarfsmeldung = 24,
            Bestellung = 40,
            Bestellung_SAP = 41,
            geliefert = 50,
            in_Betrieb = 100,
            Verschiebung_zu_Benutzer = 101,
            Verschiebung_nach_Lager = 102,
            Änderung_der_Inventardaten = 110,
            Inventur = 150,
            auf_Lager = 200,
            Abgang_mit_Erlös_Verkauf = 201,
            Verschrottung = 202,
            Diebstahl = 203,
            Verlust = 204,
            Rückgabe_Leasing = 205,
            Garantieaustausch = 206,
            Abgang_ohne_Erlös = 207,
            Rückgabe_an_Firma = 208,
            Doppelbuchung = 209,
            Inventurabgang = 210,
            Bundleauflösung = 211,
            Poolgerät = 250,
            Bundle = 260,
            Gelöscht = 300
        }

        public static InvStatusID ToInvStatusID(int value) {
            try {
                return (InvStatusID)Enum.ToObject(typeof(InvStatusID), value);
            } catch  
            {
                throw new Exception("invalid InvStatusId: " + value);
            }
        }

        public enum TamStatus
        {
            InTransit = 2,
            InTransitOff = 3,
        }
    }
}
