using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TamAccess.Model;

namespace TamAccess.Base
{

    public partial class Tam
    {
        
        public tamInventar GetInventar(int inventarId)
        {
            tamInventar inventarEntity = _tamEntities.tamInventar.FirstOrDefault(inv => inv.id == inventarId);
            return inventarEntity;
        }

        public inventar_av GetInventarAv(int inventarId)
        {
            inventar_av inventarAvEntity = _tamEntities.tamInventarAv.FirstOrDefault(invAv => invAv.id == inventarId);
            return inventarAvEntity;
        }

        /// <summary>
        /// get inventar last booking time and device classification values
        /// </summary>
        /// <param name="inventarId"></param>
        public InvBookingClass GetTamClassificationLastBookTime(int inventarId)
        {
            InvBookingClass invBookingClass = new InvBookingClass();

            try
            {
               var query = (from i in _tamEntities.tamInventar
                    where i.id == inventarId
                    join ih in _tamEntities.tamInv_history
                            .Where(ihi => ihi.inventar_id == inventarId && ihi.inv_status_id == 101)
                            .OrderByDescending(ihi => ihi.id)
                            .Take(1) on i.id equals ih.inventar_id 
                    select new
                    {
                        ih.datum,
                        i.klassifizierung_id
                    }).FirstOrDefault();
                
                if (query != null)
                {

                    invBookingClass.ClassificationId = query.klassifizierung_id;
                    invBookingClass.LastBookingDate = query.datum;
                }

                return invBookingClass;
            }
            catch (Exception e)
            {
                log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {e.Message}");
                return invBookingClass;
            }
        }

        public Classification GetAssetClassification(int inventarId)
        {
            try
            {
                var query = (from i in _tamEntities.tamInventar
                    join k in _tamEntities.klassifizierung on i.id equals k.inventar_id
                    where k.endoflife_id == null && k.status_id == 2 
                          && i.id == inventarId
                    select new Classification()
                    {
                        Id = i.id,
                        SerienNr = i.serien_nr,
                        InventarNr = i.inventar_nr,
                        AssetFunction = k.verwendungszweck,
                        KlassifizierungsDatum = k.startoflife,
                        Reason = k.reason
                    }).FirstOrDefault();

                if (query != null)
                {
                    var vwList = new List<string>
                    {
                        "A1 Shop", "Bereitschaft", "Call Center Computer",
                        "Entwicklung/Systemmanagementkonsole", "Externer Leistungspartner",
                        "Leihgerät", "Referenzgerät", "Jumpserver",
                        "Labor/Testumgebung", "Lehrlingsausbildung",
                        "Messestand/Demo Geräte", "Schulungsrechner",
                        "Shared Arbeitsplatz", "Werkzeug/Messgeräte", ""
                    };

                    if (vwList.Contains(query.AssetFunction))
                    {
                        query.AssetFunction = GetAssetFunction(query.AssetFunction);
                        return query;
                    }
                    
                }
                return null;

            }
            catch (Exception e)
            {
                log.Error($"{MethodBase.GetCurrentMethod()?.Name}: {e.Message}");
                return null;
            }
            
        }

        private string GetAssetFunction(string verwendungszweck)
        {
            switch (verwendungszweck)
            {
                case "A1 Shop":
                    return "a1shop";
                case "Bereitschaft":
                    return "standby";
                case "Call Center Computer":
                    return "callcentercomputer";
                case "Entwicklung/Systemmanagementkonsole":
                    return "development";
                case "Externer Leistungspartner":
                    return "external";
                case "Leihgerät":
                    return "loaner";
                case "Referenzgerät":
                    return "reference";
                case "Jumpserver":
                    return "jumpserver";
                case "Labor/Testumgebung":
                    return "testenvironment";
                case "Lehrlingsausbildung":
                    return "apprentice";
                case "Messestand/Demo Geräte":
                    return "demo";
                case "Schulungsrechner":
                    return "training";
                case "Shared Arbeitsplatz":
                    return "shareddesk";
                case "Werkzeug/Messgeräte":
                    return "measuring";
                case "":
                    return "primary";
                default:
                    return "xxx";
            }
        }

        public int CurrentMaxInventarId()
        {
            return _tamEntities.tamInventar.Max(i => i.id);
        }

        public int NextInventarId()
        {
            return new Tam()._tamEntities.tamInventar.Max(i => i.id) + 1;
        }

        public tamInventar GetInventarByInventarNr(string inventarNr, int bereichId)
        {
            tamInventar inventarEntity = _tamEntities.tamInventar.FirstOrDefault(inv => inv.inventar_nr == inventarNr && inv.bereich_id == bereichId);
            return inventarEntity;
        }

        public tamInventar GetInventarByLager(int lagerId, int geraetId)
        {
            tamInventar inventarEntity = _tamEntities.tamInventar
                .Where(inv => inv.geraet_id == geraetId && inv.lager_id == lagerId && inv.inv_status_id == (int)TAMEnums.InvStatusID.auf_Lager)
                .OrderBy(inv => inv.id).FirstOrDefault();
            return inventarEntity;
        }

        public IQueryable<tamInventar> GetInventarByParentId(int parentId)
        {
            return _tamEntities.tamInventar.Where(i => i.parent_id == parentId);
        }

        /// <summary>
        /// Achtung: Hot-Spare - Client auf Lager, Software inBetrieb untergeordnet
        /// </summary>
        /// <param name="parentId"></param>
        public void ResetParentIdInvetarAufLagerForParent(int parentId)
        {
            foreach (var inv in _tamEntities.tamInventar.Where(i => i.parent_id == parentId && i.inv_status_id == (int)TAMEnums.InvStatusID.auf_Lager))
            {
                inv.parent_id = null;
            }
        }

        
    }
}
