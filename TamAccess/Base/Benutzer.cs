#region Usings

using System;
using System.Collections.Generic;
using System.Linq;
//using log4net;

#endregion

namespace TamAccess.Base
{
    public partial class Tam
    {
        /// <summary>
        ///     Gets an user by ID
        /// </summary>
        /// <param name="id">ID of the user</param>
        /// <returns>User-Object</returns>
        public tamBenutzer GetBenutzer(int id)
        {
            tamBenutzer b = (from ben in _tamEntities.tamBenutzer
                             where ben.id == id && ben.endoflife_id == null
                             select ben).FirstOrDefault();

            return b;
        }

        public tamBenutzer GetBenutzerByUid(string userId, int bereichId)
        {
            tamBenutzer b = (from ben in _tamEntities.tamBenutzer
                             where ben.uid == userId && ben.endoflife_id == null
                             && ben.hauptuser && (bereichId < 0 || ben.bereich_id == bereichId)
                             select ben).FirstOrDefault();

            return b;
        }

        /// <summary>
        /// Check if inventar is assigned to user
        /// or to OrgEinheit
        /// </summary>
        /// <param name="benutzerId"></param>
        /// <returns></returns>
        public bool InventarAssignedToOrgUnit(int? benutzerId)
        {
            if (benutzerId == null)
            {
                return false;
            }

            var isOrgUnit = _tamEntities.tamBenutzer.FirstOrDefault(b => b.id == benutzerId && b.isOrgUnit == true && b.endoflife_id == null);

            return isOrgUnit != null;
        }

        /// <summary>
        /// BenutzerGruppen for Benutzer with InternalFlag == 103
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public List<tamBenutzer_benutzergruppe> GetBenutzerGruppen(int benutzerId)
        {
            return (from bgr in _tamEntities.tamBenutzer_benutzergruppe
                    where bgr.benutzer_id == benutzerId && bgr.endoflife_id == null && bgr.internalflag_id == 103 // for WebshopRestriction
                    select bgr).ToList();
        }

        /// <summary>
        /// find tamBenutzer by UID according filter criteria
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="bereichId"></param>
        /// <param name="ausExternal"></param>
        public tamBenutzer GetBenutzerBy(string userId, int bereichId, bool ausExternal)
        /// <returns></returns>
        {
            tamBenutzer b = (from ben in _tamEntities.tamBenutzer
                             where ben.uid == userId && ben.endoflife_id == null && ben.bereich_id == bereichId && ben.aus_ex == ausExternal
                             select ben).FirstOrDefault();
            return b;
        }

        /// <summary>
        /// find tamBenutzer by UID according filter criteria
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="bereichId">array of BereichIds</param>
        /// <param name="ausExternal"></param>
        public tamBenutzer GetBenutzerBy(string userId, int[] bereichId, bool ausExternal)
        {
            tamBenutzer b = (from ben in _tamEntities.tamBenutzer
                             where 
                            ben.uid == userId && 
                            ben.endoflife_id == null && 
                            bereichId.Contains(ben.bereich_id) && 
                            ben.aus_ex == ausExternal
                            select ben).FirstOrDefault();
            return b;
        }


        public IEnumerable<tamBenutzer> GetList(int bereichId, bool currentlyActiveOnly)
        {
            IEnumerable<tamBenutzer> b = from ben in _tamEntities.tamBenutzer
                                         where ben.bereich_id == bereichId
                                         select ben;

            if (currentlyActiveOnly)
            {
                b = b.Where(c => c.endoflife_id == null);
            }

            return b;
        }

        public IQueryable<tamBenutzer> GetList()
        {
            return _tamEntities.tamBenutzer.Where(b => b.endoflife_id == null && b.bereich_id == 47);
        }

        public IQueryable<tamBenutzer> GetList(string filter)
        {
            List<string> filterWords =
                filter.Split(' ').Where(f => !String.IsNullOrWhiteSpace(f)).Select(f => f.Trim().ToUpper()).ToList();

            if (!filterWords.Any())
            {
                return GetList().Take(20);
            }

            return (from ben in GetList()
                    let count = (from f in filterWords
                                 where ((ben.uid != null && ben.uid.Trim().ToUpper().Contains(f))
                                                                    ||
                                                                    (ben.nachname != null &&
                                                                     ben.nachname.Trim().ToUpper().Contains(f))
                                                                    ||
                                                                    (ben.vorname != null &&
                                                                     ben.vorname.Trim().ToUpper().Contains(f)))
                                 select f
                                ).Count()
                    where count > 0
                    orderby count descending
                    select ben);
        }

        /// <summary>
        /// add a tamBenutzer only if this UserId is not active
        /// </summary>
        /// <param name="tamBenutzer"></param>
        /// <param name="creatingUserId"></param>
        /// <returns>the new created tamBenutzer or the current existing</returns>
        public tamBenutzer AddBenutzer(tamBenutzer benutzer, int creatingUserId)
        {
            tamBenutzer exists = GetBenutzerByUid(benutzer.uid, benutzer.bereich_id);
            if (exists != null)
            {
                return exists;
            } else
            {
                benutzer.startoflife = DateTime.Now;
                benutzer.startoflife_id = creatingUserId;
                benutzer.endoflife = DateTime.Parse("3000-01-01 00:00");
                _tamEntities.tamBenutzer.Add(benutzer);
                return benutzer;
            }
        }

        public String GetUserKuerzl(int bereichId, string nname, string vname)
        {
            return GetUserKuerzl(new int[] { bereichId }, nname, vname);
        }

        public String GetUserKuerzl(int[] bereichIds, string nname, string vname)
        {

            if (String.IsNullOrEmpty(nname))
                nname = "xxxx";
            if (String.IsNullOrEmpty(vname))
                vname = "yyyy";

            nname = clean(nname);
            vname = clean(vname);
            if (nname.Length < 4)
                nname += vname + "xyzxyz";
            if (vname.Length < 4)
                vname += nname;

            string prefix = nname.Substring(0, 4);
            //'Algo: NN .. Nachname, VN .. Vorname
            //'4 x NN
            //'3 x NN + 1 VN
            //'2 x NN + 2 VN
            //'1 x NN + 3 VN
            //'0 x NN + 4 VN

            int count = 4;
            string userkuerzl = prefix;
            while (!CheckKurzl(bereichIds, userkuerzl) && count >= 0)
            {
                userkuerzl = userkuerzl.Substring(0, count) + vname;
                userkuerzl = userkuerzl.Substring(0, 4);
                count--;
            }
            if (CheckKurzl(bereichIds, userkuerzl) || count != -1)
            {
                return userkuerzl.ToLower();
            }
            for (int i = 0; i < 10; i++)
            {
                userkuerzl = GetRndKrzl(4);
                if (CheckKurzl(bereichIds, userkuerzl))
                {
                    return userkuerzl.ToLower();
                }
            }
            return userkuerzl.ToLower();
        }

        public String clean(String val)
        {
            return val
                .Replace("ß", "ss")
                .Replace("ä", "ae")
                .Replace("ö", "oe")
                .Replace("ü", "ue")
                .Replace("Ü", "UE")
                .Replace("Ä", "AE")
                .Replace("Ö", "OE");
        }

        public tamM_047_benutzer_UIDs SaveKuerzl(string krzl)
        {
            var benUid = Save047BenutzerUid(krzl);
            log.Info("saved new Benutzer_UID: " + krzl + " in BenutzerUID[" + benUid.Pre_W2K_Name + "]");
            return benUid;
        }

        public static string GetRndKrzl(int length)
        {
            Random rnd = new Random();
            string krzl = "";
            for (int i = 0; i < length; i++)
            {
                int num = rnd.Next(0, 26);
                krzl = krzl + (char)('a' + num);
            }
            return krzl;

        }

        //private bool CheckKurzl(string krzl)
        //{
        //    DAL.Access.Benutzer ben = new DAL.Access.Benutzer();
        //    string uid = "AUSTRIA\\" + krzl;
        //    uid = @"austria\koes";
        //    benutzer b = ben.GetBy(uid);
        //    if (b == null)
        //    {
        //        return true;
        //    }
        //    return false;
        //}

        private bool CheckKurzl(int[] bereichIds, string krzl)
        {
            // old logic: Austria + krzl
            string uid = "AUSTRIA\\" + krzl;
            tamBenutzer b = GetBenutzerBy(uid, bereichIds, true);
            if (b != null)
            {
                log.Debug("found benutzer: id=" + b.id + ", uid=" + b.uid + " for bereichIds=" + string.Join(",", bereichIds));
                return false;
            }

            // new logic: simple kurzl
            b = GetBenutzerBy(krzl, bereichIds, true);
            if (b != null)
            {
                log.Debug("found benutzer: id=" + b.id + ", uid=" + b.uid + " for bereichIds="+string.Join(",",bereichIds));
                return false;
            }

            var bUid = Get047BenutzerUidBy(krzl);
            if (bUid != null)
            {
                log.Debug("found 047BenutzerUid: ID_Benutzer_UIDs=" + bUid.ID_Benutzer_UIDs + ", Pre_W2K_Name=" + bUid.Pre_W2K_Name);
                return false;
            }
            return true;
        }
    }
}