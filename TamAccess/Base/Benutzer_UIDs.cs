#region Usings

using System;
using System.Linq;

//using log4net;

#endregion

namespace TamAccess.Base
{
    public partial class Tam
    {
        #region Fields

        #endregion

        public tamM_047_benutzer_UIDs Get047BenutzerUidBy(string krzl)
        {
            return _tamEntities.tamM_047_benutzer_UIDs.Where(ben => ben.Pre_W2K_Name == krzl)
                            .OrderByDescending(ben => ben.ID_Benutzer_UIDs)
                            .FirstOrDefault();
        }

        public tamM_047_benutzer_UIDs Save047BenutzerUid(string krzl)
        {
            tamM_047_benutzer_UIDs ben = new tamM_047_benutzer_UIDs
                                      {
                                          Pre_W2K_Name = krzl,
                                          startoflife = DateTime.Now
                                      };
            _tamEntities.tamM_047_benutzer_UIDs.Add(ben);
            //_tamEntities.SaveChanges();
            //_tamEntities.Database.ExecuteSqlCommand(
            //                                     "insert into m_047_benutzer_UIDs (Pre_W2K_Name, startoflife) values ({0}, getdate())",
            //                                     krzl);
            //ben = Get047BenutzerUidBy(ben.Pre_W2K_Name);
            //log.Info("Neues Userkürzel gespeichert: "+krzl);
            return ben;
        }

        public tamM_047_benutzer_UIDs Delete(tamM_047_benutzer_UIDs benutzerUid)
        {
            return _tamEntities.tamM_047_benutzer_UIDs.Remove(benutzerUid);
        }
    }
}