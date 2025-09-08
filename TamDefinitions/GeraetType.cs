using System;
using System.Collections.Generic;

namespace TamDefinitions
{
    /// <summary>
    /// Constants for Geraet in TAM for specific usage
    /// e.g. firma = 'A1TA' and familie = 'TAM' and type = 'Benutzerkonto anlegen'
    /// </summary>
    public enum FIRMA { A1TA }
    public enum TYPE { BenutzerkontoAnlegen, BenutzerkontoLoeschen, BenutzerkontoAendern, Berechtigung,
        MitarbeiterAnlegen, MitarbeiterAendern, MitarbeiterBearbeiten, MitarbeiterLoeschen, Mitarbeiter, Benutzerkonto, 
        Ordneranlage_und_Berechtigungen, Arbeitsplatz, Arbeitsplatz_bearbeiten, Arbeitsplatz_loeschen, PC, Notebook, Abfuhr, AbfuhrSoftware, AbfuhrBerechtigung,
        SIM
    }
    public enum FAMILIE { TAM, Berechtigung }

    /// <summary>
    /// Geraet.type enumerations and transations 
    /// </summary>
    public class GeraetType
    {
        static Dictionary<FIRMA, string> FirmaNames = new Dictionary<FIRMA, string>();
        static Dictionary<FAMILIE, string> FamilieNames = new Dictionary<FAMILIE, string>();
        static Dictionary<TYPE, string> TypeNames = new Dictionary<TYPE, string>()
        {
            {TYPE.BenutzerkontoAnlegen, "Benutzerkonto anlegen"},
            {TYPE.BenutzerkontoAendern, "Benutzerkonto ändern"},
            {TYPE.BenutzerkontoLoeschen, "Benutzerkonto löschen"},
            {TYPE.MitarbeiterAnlegen, "Mitarbeiter anlegen"},
            {TYPE.MitarbeiterAendern, "Mitarbeiter ändern"},
            {TYPE.MitarbeiterBearbeiten, "Mitarbeiter bearbeiten"},
            {TYPE.MitarbeiterLoeschen, "Mitarbeiter löschen"},
            {TYPE.Ordneranlage_und_Berechtigungen, "Ordneranlage und Berechtigungen"},
            {TYPE.Arbeitsplatz, "Arbeitsplatz"},
            {TYPE.Arbeitsplatz_bearbeiten, "Arbeitsplatz bearbeiten"},
            {TYPE.Arbeitsplatz_loeschen, "Arbeitsplatz löschen"},
            {TYPE.AbfuhrSoftware, "Abfuhr Software"},
            {TYPE.AbfuhrBerechtigung, "Abfuhr Berechtigung"}
        };

        public static string getName(FIRMA type)
        {
            string value;
            return FirmaNames.TryGetValue(type, out value) ? value : type.ToString();
        }

        public static string getName(FAMILIE type)
        {
            string value;
            return FamilieNames.TryGetValue(type, out value) ? value : type.ToString();
        }

        public static string getName(TYPE type)
        {
            string value;
            return TypeNames.TryGetValue(type, out value) ? value : type.ToString();
        }

        public static bool matches(TYPE type, String value)
        {
            if (value == null)
                return false;
            return type.ToString().Equals(replace(value), StringComparison.InvariantCultureIgnoreCase);
        }

        public static bool matches(GeraetTypKategorie kategorie, String value)
        {
            if (value == null)
                return false;
            return kategorie.ToString().Equals(replace(value), StringComparison.InvariantCultureIgnoreCase);
        }

        private static string replace(String value)
        {
            return value.Replace('-', '_').Replace(' ', '_');
        }
    }

    public enum GeraetTypKategorie { Berechtigungen, Software, Zubehör, Barcodescanner,
        Bildschirm, Handy, IP_Telefon, Fax, Notebook, Scanner, Tarife, Abfuhr }

    public enum GeraetTypGruppe { Hardware, Software, Dienstleistung, Sonstiges } 

}
