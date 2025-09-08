using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Base
{
    partial class Tam
    {

        public tamInv_history GetInvHistory(int invHistoryId)
        {
            return (from h in _tamEntities.tamInv_history where h.id == invHistoryId select h).FirstOrDefault();
        }

        /// <summary>
        /// Get booking date
        /// </summary>
        /// <param name="inventarId"></param>
        /// <returns></returns>
        public DateTime? GetInvBookingDate(int inventarId)
        {
            return _tamEntities.tamInv_history.OrderByDescending(d => d.id).FirstOrDefault(h => h.inventar_id == inventarId && h.inv_status_id == 101)?.datum;
        }

        /// <summary>
        /// get the InvHistory entry for Poolgerät Zuordnung
        /// PoolGeraet-Inventar_id = select tabelle_id from inv_history where inventar_id=%inventar_id% and inv_status_id=250 
        /// </summary>
        /// <param name="bereichId"></param>
        /// <returns></returns>
        public tamInv_history GetPoolGeraet(int inventarId)
        {
            return _tamEntities.tamInv_history
                .Where(h => h.inventar_id == inventarId && h.tabelle == "inventar" 
                    && h.inv_status_id == (int)TAMEnums.InvStatusID.Poolgerät)
                    .OrderByDescending(h=>h.id).FirstOrDefault();
        }

        /// <summary>
        /// Bundle Resolution entry for inventar
        /// </summary>
        /// <param name="inventarId"></param>
        /// <returns></returns>
        public tamInv_history GetBundleResolution(int inventarId)
        {
            return _tamEntities.tamInv_history
                .Where(h => h.inventar_id == inventarId && h.tabelle == "geraet"
                    && h.inv_status_id == (int)TAMEnums.InvStatusID.Bundle)
                    .OrderByDescending(h => h.id).FirstOrDefault();
        }

        /// <summary>
        /// youngest InvHistory entry in status VerschiebungZuBenutzer and InTransit:
        /// </summary>
        /// <param name="inventarId"></param>
        /// <returns></returns>
        public tamInv_history GetHistoryForInventarInTransit(int inventarId)
        {
            var invHist = (from h in _tamEntities.tamInv_history
                   where h.inventar_id == inventarId 
                   && h.inv_status_id == (int)TAMEnums.InvStatusID.Verschiebung_zu_Benutzer
                   orderby h.id descending
                           select h).FirstOrDefault();

            if (invHist != null && invHist.status == (int)TAMEnums.TamStatus.InTransit) {
                return invHist;
            }
            return null;
        }

        public IQueryable<tamInv_history> GetHistoryForInventar(int inventarId)
        {
            return from h in _tamEntities.tamInv_history
                   where h.inventar_id == inventarId
                   orderby h.id descending
                   select h;
        }

        public tamInv_history GetHistoryForInventar(int inventoryId, TAMEnums.InvStatusID status, int? geraetId = null)
        {
            return (from h in _tamEntities.tamInv_history
                    where h.inventar_id == inventoryId 
                        && h.inv_status_id == (int)status
                        && (geraetId == null || h.geraet_id == geraetId)
                    orderby h.id descending
                    select h).FirstOrDefault();
        }

        /// <summary>
        /// gibt es in dieser Bestellung bereits eine Buchung für dieses Bundle-Gerät
        /// irgend ein Inventar muss:
        /// - einen Inv_Info Eintrag mit 
        ///    - inv_history_id -> inv_history.geraet_id == Bundle.GeraetId
        /// </summary>
        /// <param name="inventoryId"></param>
        /// <param name="geraetId"></param>
        /// <returns></returns>
        public tamInv_history GetBundleHistoryForInventar(int inventoryId, int geraetId)
        {
            tamInventar inv = GetInventar(inventoryId);
            List<tamInventar> bedInvs = GetInvsForBedarfInv(inv).OrderBy(i => i.id).ToList();
            tamInventar firstWithInvInfo = bedInvs.FirstOrDefault(i =>
            {
                if (i.invInfo.Count > 0)
                {
                    tamInv_info info = i.invInfo.First();
                    if (info.bundleInvHistory != null && info.bundleInvHistory.geraet_id == geraetId)
                    {
                        return true;
                    }
                }
                return false;
            });
            if (firstWithInvInfo != null)
            {
                return firstWithInvInfo.invInfo.First().bundleInvHistory;
            }
            return null;
        }

    }
}
