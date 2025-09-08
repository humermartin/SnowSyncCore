using System;
using System.Collections.Generic;

namespace TamDefinitions
{
    /// <summary>
    /// Enum for Webshop DynProps - must exist in Database in exact match or in translation table below
    /// </summary>
    public enum DynProp
    {
        Aktion,
        Anrede,
        Emailadresse,
        Emailadresse_1,
        Emailadresse_2,
        Emailadresse_3,
        Emailadresse_4,
        Erledigungsdatum,
        Firma,
        Region,
        Funktion,
        Heimarbeitsplatz,
        Kostenstelle,
        Nachname,
        Neuanlage,
        Referenzuser,
        Rufnummer_Fax,
        Rufnummer_Festnetz,
        Rufnummer_Handy,
        Standort,
        UserId,
        Vorgesetzter,
        Vorgesetzter_ID,
        Vorname,
        /// <summary>
        /// TBD: definition in Database!!
        /// </summary>
        Email_an_Benutzer,
        Mailbox_an_Benutzer,
        Homelaufwerk_an_Benutzer,
        Anmerkungen,
        Benutzerfoto,
        Filename,

        // Ordner Berechtigung
        Ordner_Name,
        Ordner_Berechtigung,
        Ebene_1,
        Ebene_2,
        Ebene_3,
        Übergeben_an,
        Übernehmen_von,
        Titel,
        Arbeitsplatz_Bezeichnung,
        InternalPath,
        UploadContainer,
        inventar_id,
        Freitext,
        Inventar_No,
        Inventarnummer, // e.g. used for SIS - TAM own SelfInstallationService trigger value
        Serien_Nr,
        Flag // TGÖ Statusflag (aktiv, inaktiv, karenz, ausgetreten..)
    }

    public class WebshopDynProps
    {
        static Dictionary<DynProp, string> dynPropNames = new Dictionary<DynProp, string>()
        {
            {DynProp.Emailadresse_1, "Emailadresse 1"},
            {DynProp.Emailadresse_2, "Emailadresse 2"},
            {DynProp.Emailadresse_3, "Emailadresse 3"},
            {DynProp.Emailadresse_4, "Emailadresse 4"},
            {DynProp.Rufnummer_Fax,"Rufnummer Fax"},
            {DynProp.Rufnummer_Festnetz,"Rufnummer Festnetz"},
            {DynProp.Rufnummer_Handy,"Rufnummer Handy"},
            {DynProp.Email_an_Benutzer,"Email an Benutzer"},
            {DynProp.Mailbox_an_Benutzer,"Mailbox an Benutzer"},
            {DynProp.Homelaufwerk_an_Benutzer,"Homelaufwerk an Benutzer"},
            {DynProp.Ordner_Name, "Ordner Name"},
            {DynProp.Ordner_Berechtigung, "Ordner Berechtigung"},
            {DynProp.Ebene_1, "Ebene 1"},
            {DynProp.Ebene_2, "Ebene 2"},
            {DynProp.Ebene_3, "Ebene 3"},
            {DynProp.Übernehmen_von, "Übernehmen von"},
            {DynProp.Übergeben_an, "Übergeben an"},
            {DynProp.Arbeitsplatz_Bezeichnung, "Arbeitsplatz-Bezeichnung"},
            {DynProp.Inventar_No, "Inventar No."},
            {DynProp.Flag, "Flag"},
        };

        public static string getName(DynProp dynProp)
        {
            string value = String.Empty;
            return dynPropNames.TryGetValue(dynProp, out value) ? value : dynProp.ToString();
        }
    }
}
