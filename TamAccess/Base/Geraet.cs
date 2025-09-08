#region Usings

using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

#endregion

namespace TamAccess.Base
{
    public partial class Tam
    {

        public IQueryable<tamGeraet> GetListByTyp(int bereichId, bool webshoponly)
        {
            IQueryable<tamGeraet> ger = from tamGeraet in _tamEntities.tamGeraet
                                     where
                                         tamGeraet.bereich_id == bereichId &&
                                         tamGeraet.endoflife_id == null
                                     select tamGeraet;

            if (webshoponly)
            {
                return ger.Where(c => c.webshopjn == true);
            }
            return ger;
        }

        public IQueryable<tamGeraet> GetGeraetList(int bereichId)
        {
            return _tamEntities.tamGeraet.Where(g => g.endoflife_id == null && g.bereich_id == bereichId);
        }


        public tamGeraet GetGeraet(int id)
        {
            return _tamEntities.tamGeraet.FirstOrDefault(g => g.id == id && g.endoflife_id == null);
        }

        /// <summary>
        /// get gerät with verstecken true
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public tamGeraet GetGeraetAndVersteckenTrue(int id)
        {
            return _tamEntities.tamGeraet.FirstOrDefault(g => g.id == id && g.endoflife_id == null && g.geraet_verstecken == true);
        }

        public tamStandortland GetLocationCountry(int standortId)
        {
            var result = (from standort in _tamEntities.tamStandort
                join tamStandortland in _tamEntities.tamStandortland on standort.land_id equals tamStandortland.id
                where standort.endoflife_id == null && tamStandortland.endoflife_id == null && standort.id == standortId
                select tamStandortland);
            return result.FirstOrDefault();
        }

        public IQueryable<tamGeraet> GetUserDevices(int userId)
        {
            return from tamGeraet in _tamEntities.tamGeraet.Where(g => g.endoflife_id == null)
                   join inventar in _tamEntities.tamInventar on tamGeraet.id equals inventar.geraet_id
                   where inventar.benutzer_id == userId && inventar.inv_status_id == 100
                   select tamGeraet;
        }

        public IQueryable<tamGeraet> GetChildDevices(int inventoryId)
        {
            return from tamGeraet in _tamEntities.tamGeraet.Where(g => g.endoflife_id == null)
                   join inventar in _tamEntities.tamInventar on tamGeraet.id equals inventar.geraet_id
                   where inventar.parent_id == inventoryId && inventar.inv_status_id == 100
                   select tamGeraet;
        }

        public List<int> GetForbidden(tamBenutzer benutzer)
        {
            return GetForbidden(benutzer.id, benutzer.bereich_id);
        }

        //select g.id, ggr.id, bgr.benutzer_id, bgr.internalflag_id, bif.bezeichnung, ggr.benutzergruppe_id, g.* from geraet g
        //    left join geraet_benutzergruppe ggr on g.id = ggr.geraete_id and ggr.endoflife_id is null and ggr.bereich_id = g.bereich_id
        //    left join benutzer_internalflag bif on bif.id = ggr.benutzergruppe_id and bif.endoflife_id is null and bif.bereich_id = g.bereich_id
        //    left join benutzer_benutzergruppe bgr on bgr.internalflag_id = ggr.benutzergruppe_id and bgr.endoflife_id is null
        //    where g.endoflife_id is null and g.bereich_id = 47
        //        and (ggr.id is null or exists (
        //          select id from benutzer b where b.uid = 'tes4' and b.bereich_id = g.bereich_id and endoflife_id is null and bgr.benutzer_id = id)
        //        )
        //order by g.id;

        public IQueryable<int> GetAllowed(int benutzerId, int bereichId)
        {
            return from ger in _tamEntities.tamGeraet
                   from gerBen in _tamEntities.tamGeraet_benutzergruppe.Where(gg => gg.geraete_id == ger.id && gg.bereich_id == ger.bereich_id && gg.endoflife_id == null).DefaultIfEmpty()
                   from grp in _tamEntities.tamBenutzer_internalflag.Where(g => g.id == gerBen.benutzergruppe_id && g.bereich_id == ger.bereich_id && g.endoflife_id == null).DefaultIfEmpty()
                   from benGrp in _tamEntities.tamBenutzer_benutzergruppe.Where(bg => bg.internalflag_id == grp.id && bg.endoflife_id == null).DefaultIfEmpty()
                   where ger.endoflife_id == null && ger.bereich_id == bereichId
                   && (gerBen == null || benGrp.benutzer_id == benutzerId)
                   select ger.id ;
        }


        public List<int> GetForbidden(int benutzerId, int bereichId)
        {
            var allowed = GetAllowed(benutzerId, bereichId);
            var ids = (from ger in _tamEntities.tamGeraet
                          .Where(g => g.bereich_id == bereichId && g.endoflife_id == null && !allowed.Contains(g.id))
                       select ger.id).Distinct().ToList();
            return ids;
        }

        public IQueryable<GeraetBenutzergruppe> GetRestricted(int[] ids)
        {
            return from dev in _tamEntities.tamGeraet
                   join devBen in _tamEntities.tamGeraet_benutzergruppe on dev.id equals devBen.geraete_id
                   where dev.endoflife_id == null && ids.Contains(dev.id)
                   select new GeraetBenutzergruppe { geraet = dev, gruppe = devBen };
        }

        public class GeraetBenutzergruppe
        {
            public tamGeraet geraet { get; set; }
            public tamGeraet_benutzergruppe gruppe { get; set; }

        }

        public IEnumerable<tamGeraet> GetGeraeteOfUserGroup(int benutzer_id, int bereich_id)
        {
            string query_string = "select * from geraet g " +
                           "inner join WS_WebShopTreeNodeMapping m47 on m47.id_Geraet = g.id " +
                           "left join geraet_benutzergruppe gb on gb.geraete_id = g.id and gb.endoflife_id is null " +
                           "where g.endoflife_id is null and g.bereich_id = @bereich_id and g.webshopjn = 1 " +
                           "and m47.ID_WebShopTreeNodeMapping is not null and (gb.benutzergruppe_id is null " +
                           "or " +
                           "gb.benutzergruppe_id in ( " +
                           "select bg.internalflag_id from benutzer_benutzergruppe bg " +
                           "where bg.endoflife_id is null and bg.benutzer_id = '@benutzer_id' ))";
            //"and g.id = '@geraet_id'";
            SqlParameter[] arr = new[]
            {
                new SqlParameter("benutzer_id", benutzer_id.ToString()),
                new SqlParameter("bereich_id", bereich_id.ToString())
            };
            return this._tamEntities.Database.SqlQuery<tamGeraet>(query_string, arr);
        }

        public IEnumerable<tamGeraet> GetGeraetByUsergroup(int benutzer_id, int geraet_id, int bereich_id)
        {
            return GetGeraeteOfUserGroup(benutzer_id, bereich_id).Where(g => g.id == geraet_id);
        }
    }
}