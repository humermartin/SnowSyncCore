using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Reflection;
using System.Linq;
using System.Globalization;
using TamAccess.TransferObjects;
using TamLogging;
using TamDefinitions;
using System.Data.Entity.Infrastructure;

namespace TamAccess.Base
{
    public partial class Tam : IDisposable
    {
        public static int TamAccessDummyEndoflifeId = 123123;
        public static readonly TamLog log = new TamLog();
        private TAMAccessEntities _tamEntities;
        private string _applicationName;
        private DbContextTransaction tx;
        public static List<int> InvStatusInventarActive =
            new List<int> { (int)TAMEnums.InvStatusID.geliefert, (int)TAMEnums.InvStatusID.in_Betrieb };
        public int TamUpdateUserId { get; set; }
        public string ApplicationName
        {
            get
            {
                if (_applicationName == null) _applicationName = "WFE";
                return _applicationName;
            }
            set { _applicationName = value; log.ApplicationName = _applicationName; }
        }

        public Tam(string connStr = null)
        {
            Initialize(connStr);
        }

        public TAMAccessEntities Ctx { get { return _tamEntities; } }

        public Tam Initialize(string connStr = null)
        {
            _tamEntities = connStr != null ? new TAMAccessEntities(connStr) : new TAMAccessEntities();
            _tamEntities.Database.Log = log.LogVerbose;
            _tamEntities.Database.CommandTimeout = 1800;
            TamUpdateUserId = TamAccessDummyEndoflifeId;
            ApplicationName = "TAM";
            log.ApplicationName = ApplicationName;
            return this;
        }

        public Tam(int userId, string applicationName) : this()
        {
            TamUpdateUserId = userId;
            ApplicationName = applicationName;
        }

        public TAMAccessEntities Context { get { return _tamEntities; } }

        public void Dispose()
        {
            _tamEntities.Dispose();
        }

        public void BeginTransaction()
        {
            tx = _tamEntities.Database.BeginTransaction();
        }

        public void SaveChanges()
        {
            _tamEntities.SaveChanges();
        }

        public void Commit()
        {
            if (tx != null)
            {
                tx.Commit();
                tx = null;
            }
        }

        public void RollBack()
        {
            if (tx != null)
            {
                tx.Rollback();
                tx = null;
            }
        }

        public User CreateUser(User user)
        {
            if (user != null)
            {
                tamBenutzer userEntity = new tamBenutzer
                                      {
                                          id = NextBenutzerId(),
                                          startoflife = DateTime.Now,
                                          startoflife_id = TamUpdateUserId,
                                          endoflife = DateTime.Parse("3000-01-01 00:00"),

                                          bereich_id = user.BereichId,
                                          uid = !String.IsNullOrEmpty(user.Uid) ? user.Uid : String.Empty,
                                          personal_nr = user.PersonalNr,
                                          nachname = !String.IsNullOrEmpty(user.Nachname) ? user.Nachname : String.Empty,
                                          vorname = user.Vorname,
                                          titel = user.Titel,
                                          email = !String.IsNullOrEmpty(user.Email) ? user.Email : String.Empty,
                                          telefon_fest = user.TelefonFest,
                                          telefon_mobil = user.TelefonMobil,
                                          fax = user.Fax,
                                          sprache = user.Sprache,
                                          bemerkung = user.Bemerkung,
                                          firma_id = user.FirmaId,
                                          kostenstelle_id = user.KostenstelleId,
                                          standort_id = user.StandortId,
                                          region_id = user.RegionId,
                                          standort_stock = user.Stock,
                                          standort_zimmer = user.Zimmer,
                                          WebUser = user.WebUser,
                                          aus_ex = user.AusEx,
                                          aus_cd = user.AusCD,
                                          anzeigen = user.Anzeigen,
                                          hauptuser = user.Hauptuser,
                                          executiveCorporateAccount = user.ExecutiveCorporateAccount,
                                          internalflag = user.InternalFlag ? "1" : "0"
                                      };

                if (user.Zusatz != null && user.Zusatz.Value != null)
                {
                    user.Zusatz.Value.benutzer_id = userEntity.id;
                }
                _tamEntities.tamBenutzer.Add(userEntity);
                log.Info("CreateUser: id=" + userEntity.id + " uid=" + userEntity.uid + " bereichId=" + userEntity.bereich_id);
                user.Id = userEntity.id;
            }

            return user;
        }

        /// <summary>
        /// Update this Benutzer and write the History
        /// </summary>
        /// <param name="benutzer"></param>
        /// 
        public tamBenutzer UpdateUser(User user)
        {
            tamBenutzer oldEntity = _tamEntities.tamBenutzer.FirstOrDefault(ben => ben.id == user.Id && ben.endoflife_id == null);

            tamBenutzer benutzerEntity = new tamBenutzer();
            CopyObject(oldEntity, benutzerEntity);

            benutzerEntity.personal_nr = user.PersonalNr;
            benutzerEntity.nachname = user.Nachname;
            benutzerEntity.vorname = user.Vorname;
            benutzerEntity.titel = user.Titel;
            benutzerEntity.email = user.Email;
            benutzerEntity.telefon_fest = user.TelefonFest;
            benutzerEntity.telefon_mobil = user.TelefonMobil;
            benutzerEntity.fax = user.Fax;
            benutzerEntity.sprache = user.Sprache;
            benutzerEntity.bemerkung = user.Bemerkung;
            benutzerEntity.firma_id = user.FirmaId;
            benutzerEntity.kostenstelle_id = user.KostenstelleId;
            benutzerEntity.standort_id = user.StandortId;
            benutzerEntity.standort_stock = user.Stock;
            benutzerEntity.standort_zimmer = user.Zimmer;
            benutzerEntity.executiveCorporateAccount = user.ExecutiveCorporateAccount != null ? user.ExecutiveCorporateAccount : null;
            benutzerEntity.WebUser = user.WebUser;
            benutzerEntity.internalflag = user.InternalFlag ? "1" : "0";

            return UpdateBenutzer(benutzerEntity);
        }

        private tamBenutzer UpdateBenutzer(tamBenutzer benutzer)
        {
            if (benutzer != null)
            {
                MoveToHistory(benutzer.id, benutzer.startoflife);
                AddBenutzer(benutzer);
            }
            return benutzer;
        }

        private void AddBenutzer(tamBenutzer benutzer)
        {
            if (benutzer != null)
            {
                benutzer.startoflife = DateTime.Now;
                benutzer.startoflife_id = TamUpdateUserId;
                benutzer.endoflife = DateTime.Parse("3000-01-01 00:00");
                _tamEntities.tamBenutzer.Add(benutzer);
                log.Info("AddBenutzer: id=" + benutzer.id + " uid=" + benutzer.uid + " bereichId=" + benutzer.bereich_id);
            }
        }

        private void MoveToHistory(int benutzerId, DateTime endOfLife)
        {
            tamBenutzer entity = _tamEntities.tamBenutzer.FirstOrDefault(ben => ben.id == benutzerId && ben.endoflife_id == null);
            entity.endoflife = endOfLife;
            entity.endoflife_id = TamAccessDummyEndoflifeId;
            log.Info("MoveToHistory: id=" + benutzerId);
        }

        public void CopyObject<T>(T oldObject, T newObject)
        {
            foreach (PropertyInfo prop in oldObject.GetType().GetProperties())
            {
                var value = prop.GetValue(oldObject);
                prop.SetValue(newObject, value);
            }
        }

        public User ReadUserById(int userId)
        {
            tamBenutzer entity = _tamEntities.tamBenutzer.FirstOrDefault(ben => ben.id == userId && ben.endoflife_id == null);
            if (entity == null)
            {
                return null;
            }
            var zusatz = GetBenutzerZusatz(entity.id);
            User manager = null;
            if (zusatz != null && zusatz.Value.vorgesetzter_id != null)
            {
                try
                {
                    tamBenutzer tamManager = _tamEntities.tamBenutzer.FirstOrDefault(
                        ben => ben.id == zusatz.Value.vorgesetzter_id && ben.endoflife_id == null);
                    if (tamManager != null)
                    {
                        manager = new User(tamManager);
                    }
                }
                catch { }
            } 
            return new User(entity) { Zusatz = zusatz, UserManager = manager};
        }

        public User ReadUserByUid(String uid, int bereichId)
        {
            tamBenutzer entity = _tamEntities.tamBenutzer.FirstOrDefault(
                ben => ben.bereich_id == bereichId && ben.endoflife_id == null &&
                       ben.uid.Equals(uid));
            if (entity == null)
            {
                return null;
            }
            var zusatz = GetBenutzerZusatz(entity.id);
            return new User(entity) { Zusatz = zusatz };
        }

        public User ReadUserByNachname(String nachname, int bereichId)
        {
            tamBenutzer entity = _tamEntities.tamBenutzer.FirstOrDefault(
                ben => ben.bereich_id == bereichId && ben.endoflife_id == null &&
                       ben.nachname.Equals(nachname));
            if (entity == null)
            {
                return null;
            }
            var zusatz = GetBenutzerZusatz(entity.id);
            return new User(entity) { Zusatz = zusatz };
        }

        public Demand ReadDemandById(int demandId)
        {
            tamBedarf entity = _tamEntities.tamBedarf.FirstOrDefault(b => b.id == demandId);
            if (entity == null)
            {
                return null;
            }
            var zusatz = GetBenutzerZusatz(entity.id);
            return new Demand(entity);
        }

        public int? ReadDemandIdByInventarId(int inventarId)
        {
            tamBEDARF_INVENTAR b = ReadBedarfInventarByInventarId(inventarId);
            return b != null ? b.bedarf_id : (int?)null;
        }

        public List<tamInventar> ReadInventarByDemand(int demandId)
        {
            return ReadInventarByBedarfId(demandId).ToList();
        }

        public List<Inventory> ReadInventoryByDemand(int demandId)
        {
            return ReadInventoryByBedarfId(demandId).ToList();
        }

        /// <summary>
        /// get items of demand in active status:
        ///     inv_status_id != TAMEnums.InvStatusID.Bedarfsmeldung_abgelehnt
        ///     (inv_status_id <= (int)TAMEnums.InvStatusID.geliefert || inv_status_id == Poolzuordnung)
        /// </summary>
        /// <param name="demandId"></param>
        /// <returns></returns>
        public List<Inventory> ReadInventoryByDemandActive(int demandId)
        {
            return ReadInventoryByBedarfIdActive(demandId).ToList();
        }

        public tamInventar ReadInventar(int inventarId)
        {
            tamInventar inventarEntity = _tamEntities.tamInventar.FirstOrDefault(inv => inv.id == inventarId);
            return inventarEntity;
        }

        /// <summary>
        /// read inventar of user in status:
        ///     TAMEnums.InvStatusID.geliefert, 
        ///     TAMEnums.InvStatusID.in_Betrieb
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<Inventory> ReadActiveInventarByUserId(int userId)
        {
            List<Inventory> invs = ReadInventarByBenutzerId(userId).ToList();
            return invs;
        }

        /// <summary>
        /// change InvStatus of all associated items of this demand
        /// </summary>
        /// <param name="demand"></param>
        /// <param name="status"></param>
        public void ChangeInventarStatus(Demand demand, TAMEnums.InvStatusID status, string arsTicket = "")
        {
            tamBedarf bedarfEntity = _tamEntities.tamBedarf.FirstOrDefault(bed => bed.id == demand.Id);
            if (bedarfEntity != null)
            {
                ChangeInventarStatusForDemand(bedarfEntity, status, arsTicket);
            }
        }

        /// <summary>
        /// Change Inventar Inv_Status_id and remove subordination of subordinate assets on "Verschrottung"/"Rückgabe" - InvStatusId > 200
        /// </summary>
        /// <param name="inventarId"></param>
        /// <param name="status"></param>
        /// <param name="parentInvId"></param>
        /// <param name="arsTicket"></param>
        /// <returns></returns>
        public tamInventar ChangeInventarStatus(int inventarId, TAMEnums.InvStatusID status, int? parentInvId, string arsTicket = "")
        {
            tamInventar inventarEntity = _tamEntities.tamInventar.FirstOrDefault(inv => inv.id == inventarId);
            if (inventarEntity != null)
            {
                ChangeInventarStatus(inventarEntity, status, parentInvId, arsTicket, new List<int>(), new List<int>());
            }
            return inventarEntity;
        }

        /// <summary>
        /// Verschrottung des Inventars und aller untergeordneten Inventare, wenn Geraet_id in liste GerateIdsVerschrottungAllowed
        /// </summary>
        /// <param name="inventarId"></param>
        /// <param name="geraetIdsVerschrottungAllowed"></param>
        /// <returns></returns>
        public tamInventar VerschrottungRecursive(int inventarId, List<int> geraetIdsVerschrottungAllowed, string arsTicket)
        {
            tamInventar inventarEntity = _tamEntities.tamInventar.FirstOrDefault(inv => inv.id == inventarId);
            if (inventarEntity != null)
            {
                ChangeInventarStatus(inventarEntity, TAMEnums.InvStatusID.Verschrottung, 0, arsTicket, geraetIdsVerschrottungAllowed, new List<int>());
            }
            return inventarEntity;
        }

        public tamInventar CopyInventarContracts(int inventarId, tamGeraet geraet, string arsTicket = "")
        {
            tamInventar inventarEntity = _tamEntities.tamInventar.FirstOrDefault(inv => inv.id == inventarId);
            if (inventarEntity != null)
            {
                CopyInventarContracts(inventarEntity, geraet, arsTicket);
            }
            return inventarEntity;
        }

        /// <summary>
        /// generate InvHistory entry for Bundle resolution
        /// </summary>
        /// <param name="inventarId"></param>
        /// <param name="bundleGeraet"></param>
        /// <returns></returns>
        public tamInventar AddBundleResolution(int inventarId, tamGeraet bundleGeraet, string arsTicket = "")
        {
            tamInventar inventarEntity = _tamEntities.tamInventar.FirstOrDefault(inv => inv.id == inventarId);
            if (inventarEntity != null)
            {
                AddBundleResolution(inventarEntity, bundleGeraet, arsTicket);
            }
            return inventarEntity;
        }

        /// <summary>
        /// update Seriennummer only, add history entry
        /// </summary>
        /// <param name="inventarId"></param>
        /// <returns></returns>
        public tamInventar UpdateInventarSeriennummer(int inventarId, String seriennummer, string arsTicket = "")
        {
            tamInventar inventarEntity = _tamEntities.tamInventar.FirstOrDefault(inv => inv.id == inventarId);
            if (inventarEntity != null)
            {
                UpdateInventarSeriennummer(inventarEntity, seriennummer, arsTicket);
            }
            return inventarEntity;
        }

        /// <summary>
        /// update InBetriebnamhme_Datum only, add history entry
        /// </summary>
        /// <param name="inventarId"></param>
        /// <returns></returns>
        public tamInventar UpdateInventarInBetriebnahme(int inventarId, string arsTicket = "")
        {
            tamInventar inventarEntity = _tamEntities.tamInventar.FirstOrDefault(inv => inv.id == inventarId);
            if (inventarEntity != null)
            {
                UpdateInventarInBetriebnahme(inventarEntity, arsTicket);
            }
            return inventarEntity;
        }


        /// <summary>
        /// change the assigned user of this demand, recurse to all associated items
        /// </summary>
        /// <param name="demand"></param>
        /// <param name="user"></param>
        public void ChangeDemandUser(Demand demand, User user)
        {
            ChangeDemandUser(demand, user, null, true);
        }
        /// <summary>
        /// change the user of this bedarf, if recurse, update the associated items too
        /// </summary>
        /// <param name="demand"></param>
        /// <param name="user"></param>
        /// <param name="recurse"></param>
        public void ChangeDemandUser(Demand demand, User user, bool recurse)
        {
            ChangeDemandUser(demand, user, null, recurse);
        }

        /// <summary>
        /// change the assigned user of this demand, if recurse, modify all associated items
        /// </summary>
        /// <param name="demand"></param>
        /// <param name="user"></param>
        /// <param name="status"></param>
        /// <param name="recurse">update all associated items</param>
        public void ChangeDemandUser(Demand demand, User user, TAMEnums.InvStatusID? status, bool recurse, string arsTicket = "")
        {
            tamBedarf bedarfEntity = _tamEntities.tamBedarf.FirstOrDefault(bed => bed.id == demand.Id);
            if (bedarfEntity != null)
            {
                bedarfEntity.person_id = user.Id;
                bedarfEntity.standort_id = user.StandortId; // set Standort of new User

                demand.PersonId = user.Id;
                if (recurse)
                {
                    ChangeInventarBenutzerForDemand(bedarfEntity, user, status, arsTicket);
                }
            }
        }

        /// <summary>
        /// change user for all associated items of this demand
        /// </summary>
        /// <param name="demand"></param>
        /// <param name="user"></param>
        public void ChangeInventarBenutzerForDemand(Demand demand, User user, string arsTicket = "")
        {
            ChangeInventarBenutzerForDemand(demand, user, (TAMEnums.InvStatusID?)null, arsTicket);
        }

        /// <summary>
        /// change user and InvStatus for all associated items of this bedarf
        /// </summary>
        /// <param name="demand"></param>
        /// <param name="user"></param>
        /// <param name="status">new InvStatus for all assigned items, may be null</param>
        public void ChangeInventarBenutzerForDemand(Demand demand, User user, TAMEnums.InvStatusID? status, string arsTicket = "")
        {
            tamBedarf bedarfEntity = _tamEntities.tamBedarf.FirstOrDefault(bed => bed.id == demand.Id);
            if (bedarfEntity != null)
            {
                ChangeInventarBenutzerForDemand(bedarfEntity, user, status, arsTicket);
            }
        }

        /// <summary>
        /// change user for all associated items of this bedarf
        /// </summary>
        /// <param name="tamBedarf"></param>
        /// <param name="user"></param>
        /// <param name="status">new InvStatus for all assigned items, may be null</param>
        private void ChangeInventarBenutzerForDemand(tamBedarf bedarfEntity, User user, TAMEnums.InvStatusID? status, string arsTicket)
        {
            foreach (tamInventar inventarEntity in ReadInventarByBedarfId(bedarfEntity.id).ToList())
            {
                ChangeInventarBenutzer(inventarEntity, user.Id, status, arsTicket);
            }
        }

        /// <summary>
        /// change InvStatus of associated items of this bedarf
        /// do NOT use for Verschrottung/Rückgabe!!
        /// </summary>
        /// <param name="bedarfEntity"></param>
        /// <param name="status"></param>
        private void ChangeInventarStatusForDemand(tamBedarf bedarfEntity, TAMEnums.InvStatusID status, string arsTicket)
        {
            foreach (tamInventar inventarEntity in ReadInventarByBedarfId(bedarfEntity.id).ToList())
            {
                ChangeInventarStatus(inventarEntity, status, null, arsTicket, new List<int>(), new List<int>());
            }
        }

        private IEnumerable<tamInventar> ReadInventarByBedarfId(int bedarfId)
        {
            return
               (from bedInv in _tamEntities.tamBEDARF_INVENTAR
                join inv in _tamEntities.tamInventar on bedInv.inventar_id equals inv.id
                where bedInv.bedarf_id == bedarfId
                orderby inv.id
                select inv);

        }

        private IEnumerable<Inventory> ReadInventoryByBedarfId(int bedarfId)
        {
            var vertragSub = from v in _tamEntities.tamVertrag where v.endoflife_id == null select v;
            var geraetSub = from g in _tamEntities.tamGeraet where g.endoflife_id == null select g;
            var typSub = from t in _tamEntities.tamGeraet_typ where t.endoflife_id == null select t;

            return (from bedInv in _tamEntities.tamBEDARF_INVENTAR
                    join inv in _tamEntities.tamInventar on bedInv.inventar_id equals inv.id
                    join ger in geraetSub on inv.geraet_id equals ger.id
                    join typ in typSub on ger.typ_id equals typ.id
                    join wfStatus in _tamEntities.tamWF_Instance_Status on inv.id equals wfStatus.id_inventar into wfState
                    from wfs in wfState.DefaultIfEmpty()
                    join verXXX in vertragSub on inv.bestellvertrag_id equals verXXX.id into verYYY
                    from ver in verYYY.DefaultIfEmpty()
                    where bedInv.bedarf_id == bedarfId
                          && (ger.bereich_id == inv.bereich_id)
                          && (typ.bereich_id == inv.bereich_id)
                          && (ver == null || ver.bereich_id == inv.bereich_id)
                    orderby inv.id
                    select new Inventory { inventar = inv, geraet = ger, geraetTyp = typ, wfStatus = wfs, Contract = ver });
        }

        private IEnumerable<Inventory> ReadInventoryByBedarfIdActive(int bedarfId)
        {
            return
               (from bedInv in _tamEntities.tamBEDARF_INVENTAR
                join inv in _tamEntities.tamInventar on bedInv.inventar_id equals inv.id
                join ger in _tamEntities.tamGeraet on inv.geraet_id equals ger.id
                join typ in _tamEntities.tamGeraet_typ on ger.typ_id equals typ.id
                join wfStatus in _tamEntities.tamWF_Instance_Status on inv.id equals wfStatus.id_inventar into wfState
                from wfs in wfState.DefaultIfEmpty()
                where bedInv.bedarf_id == bedarfId
                && ger.bereich_id == inv.bereich_id && ger.endoflife_id == null
                && typ.bereich_id == inv.bereich_id && typ.endoflife_id == null
                && inv.inv_status_id != (int)TAMEnums.InvStatusID.Bedarfsmeldung_abgelehnt
                && (inv.inv_status_id <= (int)TAMEnums.InvStatusID.in_Betrieb || inv.inv_status_id == (int)TAMEnums.InvStatusID.Poolgerät)
                orderby inv.id
                select new Inventory { inventar = inv, geraet = ger, geraetTyp = typ, wfStatus = wfs });
        }

        public Inventory ReadInventoryById(int inventarId)
        {
            return
               (from inv in _tamEntities.tamInventar
                join ger in _tamEntities.tamGeraet on inv.geraet_id equals ger.id
                join typ in _tamEntities.tamGeraet_typ on ger.typ_id equals typ.id
                join wfStatus in _tamEntities.tamWF_Instance_Status on inv.id equals wfStatus.id_inventar into wfState
                from wfs in wfState.DefaultIfEmpty()
                where
                inv.id == inventarId
                && ger.bereich_id == inv.bereich_id && ger.endoflife_id == null
                && typ.bereich_id == inv.bereich_id && typ.endoflife_id == null
                orderby inv.id
                select new Inventory { inventar = inv, geraet = ger, geraetTyp = typ, wfStatus = wfs }).SingleOrDefault();
        }

        private IEnumerable<Inventory> ReadInventarByBenutzerId(int benutzerId)
        {
            return
               (from inv in _tamEntities.tamInventar
                join ger in _tamEntities.tamGeraet on inv.geraet_id equals ger.id
                join typ in _tamEntities.tamGeraet_typ on ger.typ_id equals typ.id
                where
                inv.benutzer_id == benutzerId
                && ger.bereich_id == inv.bereich_id && ger.endoflife_id == null
                && typ.bereich_id == inv.bereich_id && typ.endoflife_id == null
                && InvStatusInventarActive.Contains(inv.inv_status_id)
                orderby inv.id
                select new Inventory { inventar = inv, geraet = ger, geraetTyp = typ });

        }

        private tamBEDARF_INVENTAR ReadBedarfInventarByInventarId(int inventarId)
        {
            var query = from bedInv in _tamEntities.tamBEDARF_INVENTAR
                        where bedInv.bedarf_id != null && bedInv.inventar_id == inventarId
                        select bedInv;
            String s = ((System.Data.Entity.Infrastructure.DbQuery<tamBEDARF_INVENTAR>)query).ToString();
            return (query).FirstOrDefault();
        }

        /// <summary>
        /// update Seriennummer, create history entry - only if !null and change
        /// </summary>
        /// <param name="inventarEntity"></param>
        /// <param name="seriennummer">Seriennumer des Inventars</param>
        /// <param name="arsTicket">ARS-Ticketnummer, optional</param>
        public tamInventar UpdateInventarSeriennummer(tamInventar inventarEntity, String seriennummer, string arsTicket = "")
        {
            if ((String.IsNullOrEmpty(inventarEntity.serien_nr) && String.IsNullOrEmpty(seriennummer)) ||
                (!String.IsNullOrEmpty(seriennummer) && seriennummer.Equals(inventarEntity.serien_nr)))
            {
                log.Debug("unchanged Inventar[" + inventarEntity.id + "]: Seriennummer=" + inventarEntity.serien_nr);
                return inventarEntity;
            }
            inventarEntity.serien_nr = seriennummer;
            inventarEntity.datum = DateTime.Now;
            // history entry == current state !!!! last entry in history reflects the current state of inventar
            _tamEntities.tamInv_history.Add(CreateInvHistoryEntity(inventarEntity, TAMEnums.InvStatusID.Änderung_der_Inventardaten, inventarEntity.datum,
                "Änderung Seriennummer: " + seriennummer + " " + ars(arsTicket)));
            log.Info("changed Inventar[" + inventarEntity.id + "]: Seriennummer=" + inventarEntity.serien_nr);
            return inventarEntity;
        }

        /// <summary>
        /// update InBetriebnahmeDatum, create history entry
        /// </summary>
        /// <param name="inventarEntity"></param>
        /// <param name="arsTicket">ARS-Ticketnummer, optional</param>
        private tamInventar UpdateInventarInBetriebnahme(tamInventar inventarEntity, string arsTicket)
        {
            inventarEntity.inbetrieb_datum = DateTime.Now;
            inventarEntity.datum = DateTime.Now;
            // history entry == current state !!!! last entry in history reflects the current state of inventar
            _tamEntities.tamInv_history.Add(CreateInvHistoryEntity(inventarEntity, TAMEnums.InvStatusID.Änderung_der_Inventardaten,
                inventarEntity.datum, "InBetriebnahme" + ars(arsTicket)));
            log.Info("changed Inventar[" + inventarEntity.id + "]: InBetriebname=" + inventarEntity.inbetrieb_datum);
            return inventarEntity;
        }

        /// <summary>
        /// change benutzer and InvStatus, if values really are to be changed or InTransit, write history entry
        /// </summary>
        /// <param name="inventarId"></param>
        /// <param name="benutzerId"></param>
        /// 
        /// <param name="status">may be null</param>
        /// <param name="arsTicket">ARS-Ticketnummer, optional</param>
        /// <param name="inTransit">InTransit Verschiebung, optional</param>
        public tamInventar ChangeInventarBenutzer(int inventarId, int benutzerId, TAMEnums.InvStatusID? status, int? parentInventarId, string arsTicket, bool inTransit = false)
        {
            var inventarEntity = GetInventar(inventarId);
            inventarEntity.parent_id = parentInventarId;
            return ChangeInventarBenutzer(inventarEntity, benutzerId, status, arsTicket, inTransit);
        }

        /// <summary>
        /// change benutzer and InvStatus, if values really are to be changed or InTransit, write history entry
        /// </summary>
        /// <param name="inventarId"></param>
        /// <param name="benutzerId"></param>
        /// <param name="status">may be null</param>
        /// <param name="arsTicket">ARS-Ticketnummer, optional</param>
        /// <param name="inTransit">InTransit Verschiebung, optional</param>
        public tamInventar ChangeInventarBenutzer(int inventarId, int benutzerId, TAMEnums.InvStatusID? status, string arsTicket, bool inTransit = false)
        {
            var inventarEntity = GetInventar(inventarId);
            return ChangeInventarBenutzer(inventarEntity, benutzerId, status, arsTicket, inTransit);
        }

        /// <summary>
        /// change benutzer and InvStatus, if values really are to be changed or InTransit, write history entry
        /// </summary>
        /// <param name="inventarEntity"></param>
        /// <param name="benutzerId"></param>
        /// <param name="status">may be null</param>
        /// <param name="arsTicket">ARS-Ticketnummer, optional</param>
        /// <param name="inTransit">InTransit Verschiebung, optional</param>
        public tamInventar ChangeInventarBenutzer(tamInventar inventarEntity, int benutzerId, TAMEnums.InvStatusID? status, string arsTicket, bool inTransit = false)
        {
            inventarEntity.lager_id = null;

            TAMEnums.InvStatusID historyStatus;
            if (inventarEntity.benutzer_id == null || inventarEntity.benutzer_id != benutzerId)
            {
                historyStatus = TAMEnums.InvStatusID.Verschiebung_zu_Benutzer; // TAM Anzeige: VerschiebungZuBenutzer ist immer auch eine "InBetrieb"-nahme
            } 
            else
            {
                historyStatus = GetHistoryInvStatus(status, inventarEntity.inv_status_id);
            }

            if (inventarEntity.benutzer_id == null || inventarEntity.benutzer_id != benutzerId || (status != null && inventarEntity.inv_status_id != (int)status))
            {
                // Achtung: Hot-Spare - Client auf Lager, Software inBetrieb untergeordnet
                ResetParentIdInvetarAufLagerForParent(inventarEntity.id);

                inventarEntity.benutzer_id = benutzerId;

                tamBenutzer benutzer = GetBenutzer(benutzerId);
                inventarEntity.standort_id = benutzer.standort_id;
                inventarEntity.kostenstelle_id = benutzer.kostenstelle_id;
                inventarEntity.betreuer_id = benutzer.betreuungsgruppe_id;

                if (status != null)
                {
                    inventarEntity.inv_status_id = (int)status;
                }
                inventarEntity.datum = DateTime.Now;
                // history entry == current state !!!! last entry in history reflects the current state of inventar
                _tamEntities.tamInv_history.Add(CreateInvHistoryEntity(inventarEntity, historyStatus, inventarEntity.datum,
                    "Verschiebung Benutzer und InventarStatus" + ars(arsTicket), inTransit));
                log.Info("changed Inventar[" + inventarEntity.id + "]: benutzer=" + inventarEntity.benutzer_id + ", InvStatus=" + status);
            }
            else
            {
                if (inTransit)
                {
                    var lastInvHistory = GetHistoryForInventarInTransit(inventarEntity.id);
                    if (lastInvHistory == null) {
                        var invHist = CreateInvHistoryEntity(inventarEntity, historyStatus, DateTime.Now, "Inventar InTransit" + ars(arsTicket), inTransit);
                        invHist.inv_status_id = (int)TAMEnums.InvStatusID.Verschiebung_zu_Benutzer;
                        _tamEntities.tamInv_history.Add(invHist);
                        log.Info("changed Inventar[" + inventarEntity.id + "]: benutzer=" + inventarEntity.benutzer_id + ", InvStatus=" + status + ", InTransit("+invHist.status+")");
                    }

                    //create inv_info entity on transit - delivered by ROM
                    tamInv_info info = GenerateInfoForTransit(inventarEntity);

                }
            }

            return inventarEntity;
        }

        /// <summary>
        /// change benutzerId for inventar if value is different only, create history entry
        /// </summary>
        /// <param name="inventarEntity"></param>
        /// <param name="benutzerId"></param>
        private tamInventar ChangeInventarBenutzer(tamInventar inventarEntity, int benutzerId, string arsTicket)
        {
            if (inventarEntity.benutzer_id != benutzerId)
            {
                inventarEntity.benutzer_id = benutzerId;
                inventarEntity.datum = DateTime.Now;
                // history entry == current state !!!! last entry in history reflects the current state of inventar
                _tamEntities.tamInv_history.Add(CreateInvHistoryEntity(inventarEntity, TAMEnums.InvStatusID.Verschiebung_zu_Benutzer,
                    inventarEntity.datum, "Verschiebung Benutzer" + ars(arsTicket)));
                log.Info("changed Inventar[" + inventarEntity.id + "]: benutzer=" + inventarEntity.benutzer_id);
            }
            return inventarEntity;
        }

        /// <summary>
        /// change InvStatus for inventar if value is different only, create history entry
        /// No change, if InvStatus not changed!
        /// if status "InBetrieb", set Inbetrieb_datum 
        /// remove subordination if invStatusId > 200
        /// recurse the subordination tree
        /// </summary>
        /// <param name="inventarEntity"></param>
        /// <param name="status"></param>
        /// <param name="parentInvId">new parentId, optional, wont set if null</param>
        /// <param name="arsTicket">ARS-Ticketnummer</param>
        /// <param name="geraetIdsVerschrottungAllowed">List of geraetIds for Verschrottung allowed</param>
        private tamInventar ChangeInventarStatus(tamInventar inventarEntity, TAMEnums.InvStatusID status, int? parentInvId, string arsTicket, 
            List<int> geraetIdsVerschrottungAllowed, List<int> visitedIds)
        {
            // recursion check:
            visitedIds.Add(inventarEntity.id);
            if (visitedIds.Count(i => i == inventarEntity.id) != 1)
            {
                log.Warn("ChangeInventarStatus RECURSION: Inventar[" + inventarEntity.id + "]: InvStatus=" + inventarEntity.inv_status_id + " parent=" + inventarEntity.parent_id);
                return inventarEntity;
            }

            if (inventarEntity.inv_status_id != (int)status)
            {
                // Security Check: 
                if ((int)status > (int)TAMEnums.InvStatusID.auf_Lager && !isVerschrottbar(inventarEntity, geraetIdsVerschrottungAllowed))
                {
                    log.Info("ChangeInventarStatus NotAllowed: Inventar[" + inventarEntity.id + "]: InvStatus=" + inventarEntity.inv_status_id + " parent=" + inventarEntity.parent_id);
                    return inventarEntity;
                }

                int oldInvStatus = inventarEntity.inv_status_id;
                TAMEnums.InvStatusID historyStatus = TAMEnums.InvStatusID.Änderung_der_Inventardaten;
                inventarEntity.inv_status_id = (int)status;

                // change ParentId if not null:
                if (parentInvId != null)
                {
                    inventarEntity.parent_id = parentInvId.Value;
                }
                inventarEntity.datum = DateTime.Now;
                historyStatus = GetHistoryInvStatus(status, oldInvStatus);

                if (status.Equals(TAMEnums.InvStatusID.in_Betrieb))
                {
                    inventarEntity.inbetrieb_datum = DateTime.Now;
                    historyStatus = TAMEnums.InvStatusID.in_Betrieb;
                }
                else if ((int)status > (int)TAMEnums.InvStatusID.auf_Lager)
                {
                    var subInvs = _tamEntities.tamInventar.Where(i => i.parent_id == inventarEntity.id);
                    foreach (var subInv in subInvs)
                    {
                        if (!isVerschrottbar(subInv, geraetIdsVerschrottungAllowed))
                        {
                            ChangeInventarParentId(subInv, 0, arsTicket);
                        }
                        else
                        {
                            ChangeInventarStatus(subInv, status, 0, arsTicket, geraetIdsVerschrottungAllowed, visitedIds);
                        }
                    }
                }

                // history entry == current state !!!! last entry in history reflects the current state of inventar
                _tamEntities.tamInv_history.Add(CreateInvHistoryEntity(inventarEntity, historyStatus, inventarEntity.datum,
                    "InventarStatus: " + oldInvStatus + " auf " + status + "(" + inventarEntity.inv_status_id + ")" + ars(arsTicket)));
                log.Info("changed Inventar[" + inventarEntity.id + "]: InvStatus=" + inventarEntity.inv_status_id + " parent=" + inventarEntity.parent_id);

            }
            return inventarEntity;
        }

        public bool isVerschrottbar(tamInventar inv, List<int> geraetIdsVerschrottungAllowed)
        {
            if (geraetIdsVerschrottungAllowed != null && geraetIdsVerschrottungAllowed.Contains(inv.geraet_id))
            {
                return true;
            }
            var geraet = GetGeraet(inv.geraet_id);
            tamGeraet_typ typ = GetGeraetTyp(geraet.typ_id);
            bool isma = GeraetTypGruppe.Software.ToString().Equals(typ.gruppe, StringComparison.InvariantCultureIgnoreCase) || GeraetTypGruppe.Dienstleistung.ToString().Equals(typ.gruppe, StringComparison.InvariantCultureIgnoreCase);
            return isma;
        }

        public string ars(string arsTicket)
        {
            return (!string.IsNullOrEmpty(arsTicket) ? " : " + arsTicket : "");
        }

        private TAMEnums.InvStatusID GetHistoryInvStatus(TAMEnums.InvStatusID? status, int oldInvStatus)
        {
            var historyStatus = TAMEnums.InvStatusID.Änderung_der_Inventardaten;
            if (status == null)
            {
                return historyStatus;
            }
            if ((status.Equals(TAMEnums.InvStatusID.in_Betrieb) || ((int)status) >= (int)TAMEnums.InvStatusID.auf_Lager)
                && oldInvStatus != (int)status)
            {
                historyStatus = status.Value;
            }
            return historyStatus;
        }

        /// <summary>
        /// copy contract ids from geraet to inventar
        /// </summary>
        /// <param name="inventarEntity"></param>
        /// <param name="geraet"></param>
        /// <returns></returns>
        public tamInventar CopyInventarContracts(tamInventar inventarEntity, tamGeraet geraet, string arsTicket)
        {
            CopyContractData(inventarEntity, geraet);
            inventarEntity.datum = DateTime.Now;
            // history entry == current state !!!! last entry in history reflects the current state of inventar
            _tamEntities.tamInv_history.Add(CreateInvHistoryEntity(inventarEntity, TAMEnums.InvStatusID.Änderung_der_Inventardaten, inventarEntity.datum,
                "Übertrag Vertragsverhältnisse geraetId=" + geraet.id + ars(arsTicket)));
            log.Info("changed Inventar[" + inventarEntity.id + "]: Contracts of geraet=" + geraet.id);
            return inventarEntity;
        }

        public tamInventar CopyContractData(tamInventar inv, tamGeraet geraet)
        {
            if (geraet.rv_bestellung_position_id != null)
            {
                var bestellWp = _tamEntities.tamWartungspartner
                    .Where(wp => wp.id == geraet.rv_bestellung_position_id && wp.endoflife_id == null).FirstOrDefault();
                if (bestellWp != null)
                {
                    inv.bestellvertrag_id = bestellWp.vertrag_id;
                }
            }
            if (geraet.rv_wartung_position_id != null)
            {
                var wartungsWp = _tamEntities.tamWartungspartner
                    .Where(wp => wp.id == geraet.rv_wartung_position_id && wp.endoflife_id == null).FirstOrDefault();
                if (wartungsWp != null)
                {
                    inv.wartungsvertrag_id = wartungsWp.vertrag_id;
                }
            }
            if (geraet.rv_stoerung_position_id != null)
            {
                var stoerungsWp = _tamEntities.tamWartungspartner
                    .Where(wp => wp.id == geraet.rv_stoerung_position_id && wp.endoflife_id == null).FirstOrDefault();
                if (stoerungsWp != null)
                {
                    inv.stoerungsvertrag_id = stoerungsWp.vertrag_id;
                }
            }
            return inv;
        }

        /// <summary>
        /// generate InvHistory entry for Bundle resolution
        /// </summary>
        /// <param name="inventarEntity"></param>
        /// <param name="bundleGeraet"></param>
        /// <returns></returns>
        private tamInventar AddBundleResolution(tamInventar inventarEntity, tamGeraet bundleGeraet, string arsTicket)
        {
            inventarEntity.datum = DateTime.Now;
            // history entry == current state !!!! last entry in history reflects the current state of inventar
            var invHistory = CreateInvHistoryEntity(inventarEntity, TAMEnums.InvStatusID.Bundle, inventarEntity.datum, "BundleAuflösung BundleGeraetId=" + bundleGeraet.id);
            invHistory.tabelle = "geraet";
            invHistory.tabelle_id = bundleGeraet.id;
            invHistory.inv_status_id = (int)TAMEnums.InvStatusID.Bundle;
            invHistory.bemerkung = ApplicationName + ": " + bundleGeraet.kurzbezeichnung + ars(arsTicket);

            _tamEntities.tamInv_history.Add(invHistory);
            log.Info("changed Inventar[" + inventarEntity.id + "]: BundleResolution for geraet=" + bundleGeraet.id);
            return inventarEntity;
        }

        /// <summary>
        /// change ParentId for inventar if value is different only, do NOT create history entry
        /// </summary>
        /// <param name="inventarEntity"></param>
        /// <param name="status"></param>
        public tamInventar ChangeInventarParentId(int inventarId, int parentInvId, string arsTicket = "")
        {
            return ChangeInventarParentId(ReadInventar(inventarId), parentInvId, arsTicket);
        }

        /// <summary>
        /// change ParentId for inventar if value is different only, do NOT create history entry
        /// </summary>
        /// <param name="inventarEntity"></param>
        /// <param name="status"></param>
        private tamInventar ChangeInventarParentId(tamInventar inventarEntity, int parentInvId, string arsTicket)
        {
            if (parentInvId == (inventarEntity.parent_id ?? 0))
                return inventarEntity; // no change, nothing to update

            if (inventarEntity.id == parentInvId)
            {
                throw new Exception("ILLEGAL Subordination: invId=" + inventarEntity.id + " parentId=" + parentInvId);
            }
            int? origParentId = inventarEntity.parent_id;
            inventarEntity.parent_id = parentInvId;
            inventarEntity.datum = DateTime.Now;
            log.Info("changed Inventar[" + inventarEntity.id + "]: ParentId=" + parentInvId);
            _tamEntities.tamInv_history.Add(CreateInvHistoryEntity(inventarEntity, TAMEnums.InvStatusID.Änderung_der_Inventardaten, inventarEntity.datum,
                "Änderung Unterordnung: ParentId: " + origParentId + " auf "+inventarEntity.parent_id + ars(arsTicket)));
            return inventarEntity;
        }

        private tamInv_history CreateInvHistoryEntity(tamInventar inventarEntity, TAMEnums.InvStatusID historyStatus, DateTime datum, String bemerkung, bool inTransit = false)
        {
            tamInv_history invHistoryEntity = new tamInv_history
                                           {
                                               inventar_id = inventarEntity.id,
                                               geraet_id = inventarEntity.geraet_id,
                                               inv_status_id = (historyStatus > 0 ? (int)historyStatus : inventarEntity.inv_status_id),
                                               bemerkung = ApplicationName + ": " + (bemerkung ?? inventarEntity.bemerkung),
                                               datum = datum,
                                               benutzer_id = inventarEntity.benutzer_id,
                                               ersteller_id = TamUpdateUserId,
                                               lager_id = inventarEntity.lager_id,
                                               kostenstelle_id = inventarEntity.kostenstelle_id,
                                               betreuer_id = inventarEntity.betreuer_id,
                                               standort_id = inventarEntity.standort_id,
                                               standort_stock = inventarEntity.standort_stock,
                                               standort_zimmer = inventarEntity.standort_zimmer,
                                               inventar_nr = inventarEntity.inventar_nr,
                                               serien_nr = inventarEntity.serien_nr,
                                               bereich_id = inventarEntity.bereich_id,
                                               status = inTransit ? (int)TAMEnums.TamStatus.InTransit : inventarEntity.status,
                                               verwendungszweck_id = inventarEntity.verwendungszweck_id,
                                               region_id = inventarEntity.region_id,
                                               bestellvertrag_id = inventarEntity.bestellvertrag_id,
                                               bestellvertrag_datum = inventarEntity.bestellvertrag_datum,
                                               garantievertrag_id = inventarEntity.garantievertrag_id,
                                               garantievertrag_datum = inventarEntity.garantievertrag_datum,
                                               wartungsvertrag_id = inventarEntity.wartungsvertrag_id,
                                               wartungsvertrag_datum = inventarEntity.wartungsvertrag_datum,
                                               stoerungsvertrag_id = inventarEntity.stoerungsvertrag_id,
                                               stoerungsvertrag_datum = inventarEntity.stoerungsvertrag_datum,
                                               lz = inventarEntity.lz,
                                               rz = inventarEntity.rz,
                                               lzr = inventarEntity.lzr,
                                               garantie_wartungspartner = inventarEntity.garantie_wartungspartner,
                                               wartung_wartungspartner = inventarEntity.wartung_wartungspartner,
                                               bestellung_wartungspartner = inventarEntity.bestellung_wartungspartner,
                                               garantiestart = inventarEntity.garantiestart,
                                               arsticket = inventarEntity.arsticket,
                                               liefer_datum = inventarEntity.liefer_datum,
                                               inbetrieb_datum = inventarEntity.inbetrieb_datum,
                                               lieferschein_datum = inventarEntity.lieferschein_datum,
                                               lieferschein_nr = inventarEntity.lieferschein_nr,
                                               serien_nr_lieferschein = inventarEntity.serien_nr_lieferschein,
                                               anlagen_nr = inventarEntity.anlagen_nr,
                                               erstausgabe = inventarEntity.erstausgabe
                                           };
            return invHistoryEntity;
        }

        public int CreateWorkplaceForInventory(int inventoryId, string workplaceDescription, string hostName, string macAddress)
        {
            tamM_xxx_InventoryExtension x = CreateWorkplaceForInventoryNoTx(inventoryId, workplaceDescription, hostName, macAddress);

            _tamEntities.SaveChanges();
            return x.ID_m_xxx_InventoryExtension;
        }

        /// <summary>
        /// does not execute transaction
        /// </summary>
        /// <param name="inventoryId"></param>
        /// <param name="workplaceDescription"></param>
        /// <param name="hostName"></param>
        /// <param name="macAddress"></param>
        /// <returns></returns>
        public tamM_xxx_InventoryExtension CreateWorkplaceForInventoryNoTx(int inventoryId, string workplaceDescription, string hostName, string macAddress)
        {
            tamM_xxx_InventoryExtension x = ExtensionForInventory(inventoryId);

            if (x == null)
            {
                x = new tamM_xxx_InventoryExtension { id_Inventar = inventoryId };
                _tamEntities.tamM_xxx_InventoryExtension.Add(x);
            }
            x.WorkplaceDescription = workplaceDescription;
            x.HostName = hostName;
            x.PrimaryMacAdress = macAddress;
            return x;
        }

        /// <summary>
        /// update inventar_id of Workplace, removes old extention if exists
        /// </summary>
        /// <param name="workplaceId"></param>
        /// <param name="inventoryId"></param>
        /// <returns></returns>
        public tamM_xxx_InventoryExtension UpdateWorkplace(int workplaceId, int inventoryId)
        {
            // old Workplace has to be removed first:
            using (TAMAccessEntities tmp = new TAMAccessEntities())
            {
                tamM_xxx_InventoryExtension oldExt = tmp.tamM_xxx_InventoryExtension.FirstOrDefault(e => e.id_Inventar == inventoryId);
                if (oldExt != null)
                {
                    tmp.tamM_xxx_InventoryExtension.Remove(oldExt);
                    tmp.SaveChanges();
                }
            }
            tamM_xxx_InventoryExtension ext = _tamEntities.tamM_xxx_InventoryExtension
                .Where(e => e.ID_m_xxx_InventoryExtension == workplaceId).FirstOrDefault();
            ext.id_Inventar = inventoryId;
            return ext;
        }

        public tamM_xxx_InventoryExtension ExtensionForInventory(int inventoryId)
        {
            var x = (from inventoryExt in _tamEntities.tamM_xxx_InventoryExtension
                     where inventoryExt.id_Inventar == inventoryId
                     select inventoryExt).FirstOrDefault();
            return x;
        }

        /// <summary>
        /// return the e.g. "Workplace" inventory (recurse by parent_id)
        /// </summary>
        /// <param name="inventoryId"></param>
        /// <returns></returns>
        public Inventory GeraetTypeParentForInventory(int inventoryId, String geraetType)
        {
            if (string.IsNullOrEmpty(geraetType))
            {
                log.Info("GerateTypeParentForInventory: geraetType == NULL for inventoryId="+inventoryId);
                return null;
            }
            Inventory inv = ReadInventoryById(inventoryId);
            if (inv == null)
            {
                log.Info("GerateTypeParentForInventory: Inventory == null for inventoryId=" + inventoryId);
                return null;
            }
            if (geraetType.Equals(inv.geraet.type))
            {
                return inv;
            }
            if (inv.inventar.parent_id != null && inv.inventar.parent_id > 0)
                return GeraetTypeParentForInventory(inv.inventar.parent_id.Value, geraetType);
            return null;
        }

        /// <summary>
        /// InvInfo.inventar_id - Inventar aus Bundle-Auflösung entstanden - bei Webshop-Auflösung: == aktuelle Bestellposition
        /// InvInfo.bundle_inventar_id - Bundle-Inventar == Bestellposition bei Genkette-Bundleaware - bei Webshop-Auflösung: muss das simuliert werden
        /// InvInfo.inv_history_id - Buchung InvHistory auf inventar_id des Bundle-Inventars, in Status Bundleauflösung (211)
        /// </summary>
        /// <param name="inv"></param>
        /// <returns></returns>
        public tamInv_info GetInvInfoForInventory(int inventoryId)
        {
            return (from info in _tamEntities.tamInv_info where info.inventar_id == inventoryId select info).FirstOrDefault();
        }

        /// <summary>
        /// InvInfo.inventar_id - Inventar aus Bundle-Auflösung entstanden - bei Webshop-Auflösung: == aktuelle Bestellposition
        /// InvInfo.bundle_inventar_id - Bundle-Inventar == Bestellposition bei Genkette-Bundleaware - bei Webshop-Auflösung: muss das simuliert werden
        /// InvInfo.inv_history_id - Buchung InvHistory auf inventar_id des Bundle-Inventars, in Status Bundleauflösung (211)
        /// </summary>
        /// <param name="inv"></param>
        /// <returns></returns>
        public tamInv_info GenerateInfoForInventory(tamInventar inv, tamGeraet bundle, string arsTicket = "")
        {
            tamInv_info info = GetInvInfoForInventory(inv.id);
            tamInv_history invHistory = null;

            if (info == null)
            {
                info = GenerateInvInfo();
                info.inventar_id = inv.id;
                //info.

                
                invHistory = GetHistoryForInventar(inv.id, TAMEnums.InvStatusID.Bedarfsmeldung_erstellt);
                
                tamInv_history bundleHistory = GetBundleHistoryForInventar(inv.id, bundle.id);
                if (bundleHistory == null)
                {
                    tamInventar bundleInv = CreateCopyForBundle(inv, bundle);
                    info.bundleInventar = bundleInv;
                    bundleHistory = CreateInvHistoryCopyForBundle(bundle, invHistory, arsTicket);
                    bundleHistory.inventar_id = bundleInv.id;
                }
                else
                {
                    info.bundle_inventar_id = bundleHistory.inventar_id;
                    info.bundleInventar = GetInventar(bundleHistory.inventar_id);
                }
                info.bundleInvHistory = bundleHistory;

                info = _tamEntities.tamInv_info.Add(info);
                log.Info("created inv_info[" + info.id + "] for bundle: id=" + bundle.id + ", inventar.id=" + inv.id);
            }
            return info;
        }

        /// <summary>
        /// Create inv_info for transit inventar
        /// </summary>
        /// <param name="inv"></param>
        /// <returns></returns>
        public tamInv_info GenerateInfoForTransit(tamInventar inv)
        {
            tamInv_info info = GetInvInfoForInventory(inv.id);
            tamInv_history invHistory = null;

            if (info == null)
            {
                info = GenerateInvInfo();
                invHistory = GetHistoryForInventarInTransit(inv.id);
                info.inv_history_id = invHistory.id;
                info.ack = true;
                info.info_typ = byte.Parse("4", NumberStyles.AllowHexSpecifier);
                
                info.bundle_inventar_id = null;
                info.info = "Transit by ROM";
                
                info = _tamEntities.tamInv_info.Add(info);

                //update inv_history status to 3
                invHistory.status = byte.Parse("3", NumberStyles.AllowHexSpecifier);

                log.Info($"{MethodBase.GetCurrentMethod()?.Name}.Created transit inv_info[{info.id} for inventar.id={inv.id}. Update inv_history status={invHistory.status}");
            }
            return info;
        }

        private tamInv_info GenerateInvInfo()
        {
            tamInv_info info = new tamInv_info { erzeuger_datum = DateTime.Now, erzeuger_id = TamUpdateUserId };
            info.id = NextInvInfoId();
            return info;
        }

        private tamInventar CreateCopyForBundle(tamInventar inv, tamGeraet bundle)
        {
            tamInventar bundleInv = CopyProperties(inv);
            bundleInv.id = NextInventarId();
            bundleInv.geraet_id = bundle.id;
            bundleInv.inv_status_id = (int)TAMEnums.InvStatusID.Bundleauflösung;
            CopyContractData(bundleInv, bundle);
            bundleInv = _tamEntities.tamInventar.Add(bundleInv);
            log.Info("created inventar[" + bundleInv.id + "] for bundle: id=" + bundle.id + ", inventar.id=" + inv.id);
            return bundleInv;
        }

        private tamInv_history CreateInvHistoryForBundle(tamInventar bundleInv, string arsTicket)
        {
            tamInv_history bundleHistory = CreateInvHistoryEntity(bundleInv, TAMEnums.InvStatusID.Bundleauflösung, bundleInv.datum, "BundleAuflösung BundleInvId=" + bundleInv.id);
            bundleHistory.bemerkung = ApplicationName + ": " + "Bundleauflösung Rekonstruktion" + ars(arsTicket);
            bundleHistory = _tamEntities.tamInv_history.Add(bundleHistory);
            log.Info("created invHistory[" + bundleHistory.id + "] for bundleInv: id=" + bundleInv.id);
            return bundleHistory;
        }

        private tamInv_history CreateInvHistoryCopyForBundle(tamGeraet bundle, tamInv_history invHistCopyFrom, string arsTicket)
        {
            tamInv_history bundleHistory = CopyProperties(invHistCopyFrom);
            bundleHistory.geraet_id = bundle.id;
            bundleHistory.inv_status_id = (int)TAMEnums.InvStatusID.Bundleauflösung;
            bundleHistory.bemerkung = "Bundleauflösung Rekonstruktion" + ars(arsTicket);
            bundleHistory = _tamEntities.tamInv_history.Add(bundleHistory);
            log.Info("created invHistory[" + bundleHistory.id + "] for invHistCopyFrom: id=" + invHistCopyFrom.id);
            return bundleHistory;
        }

        public tamInventar CopyProperties(tamInventar inv)
        {
            tamInventar copy = new tamInventar();
            foreach (PropertyInfo prop in inv.GetType().GetProperties())
            {
                if (prop.CanRead && prop.CanWrite && prop.PropertyType.IsPublic &&
                    (!prop.PropertyType.IsGenericType || !typeof(ICollection<>).IsAssignableFrom(prop.PropertyType.GetGenericTypeDefinition())))
                {
                    //Console.WriteLine("insert " + prop.GetValue(inv) + " into prop: " + prop);
                    prop.SetValue(copy, prop.GetValue(inv));
                }
            }
            copy.id = 0;
            copy.check_date = DateTime.Now;
            copy.datum = DateTime.Now;
            return copy;
        }

        public tamInv_history CopyProperties(tamInv_history invHist)
        {
            tamInv_history copy = new tamInv_history();
            CopyProperties(invHist, copy);
            copy.id = 0;
            copy.datum = DateTime.Now;
            copy.ersteller_id = TamUpdateUserId;
            return copy;
        }

        public void CopyProperties(object from, object to) 
        {
            foreach (PropertyInfo prop in from.GetType().GetProperties())
            {
                if (prop.CanRead && prop.CanWrite && prop.PropertyType.IsPublic &&
                    (!prop.PropertyType.IsGenericType || !typeof(ICollection<>).IsAssignableFrom(prop.PropertyType.GetGenericTypeDefinition())) &&
                    !prop.GetGetMethod().IsVirtual && !prop.GetSetMethod().IsVirtual)
                {
                    //Console.WriteLine("insert " + prop.GetValue(invHist) + " into prop: " + prop);
                    prop.SetValue(to, prop.GetValue(from));
                }
            }
        }

        public bool Added(Object entity)
        {
            return _tamEntities.Entry(entity).State == EntityState.Added;
        }

        public bool Modified(Object entity)
        {
            return _tamEntities.Entry(entity).State == EntityState.Modified;
        }
    }
}
