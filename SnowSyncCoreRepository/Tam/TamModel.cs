using System.Collections.Generic;
using SnowSyncCoreRepository.Models;

namespace SnowSyncCoreRepository.Tam
{
    public class TamModel
    {
        public int? Id
        {
            get { return Inventar?.id; }
        }

        /// <summary>
        /// Member which holds the _tam object value
        /// </summary>
        public TamAccess.Base.Tam Tam;

        /// <summary>
        /// Member which holds the Inventar object
        /// </summary>
        public TamAccess.tamInventar Inventar;

        /// <summary>
        /// Gets the Tam Inventar user
        /// </summary>
        public TamAccess.tamBenutzer GetBenutzer
        {
            get
            {
                if (Inventar.benutzer_id != null)
                {
                    return Tam.GetBenutzer((int)Inventar.benutzer_id);
                }

                return null;
            }
        }
    
        /// <summary>
        /// Gets the Tam device
        /// </summary>
        public TamAccess.tamGeraet GetGeraet => Tam.GetGeraet(Inventar.geraet_id);

        /// <summary>
        /// Gets the Tam deviceType
        /// </summary>
        public TamAccess.tamGeraet_typ GetGeraetTyp => Tam.GetGeraetTyp((int)GetGeraet.typ_id);

        /// <summary>
        /// Gets the Tam user costcenter
        /// </summary>
        public TamAccess.tamKostenstelle GetBenutzerKostenstelle
        {
            get
            {
                if (GetBenutzer != null)
                {
                    return Tam.GetKostenstelle(GetBenutzer.kostenstelle_id);
                }

                return null;
            }
        }

        /// <summary>
        /// Gets the Tam Inventar costcenter
        /// </summary>
        public TamAccess.tamKostenstelle GetInventarKostenstelle
        {
            get
            {
                if (Inventar.kostenstelle_id != null) return Tam.GetKostenstelle((int) Inventar.kostenstelle_id);
                return null;
            }
        }

        /// <summary>
        /// Gets the user costcenter responsible
        /// </summary>
        public TamAccess.tamBenutzer GetKostenstelleVerantwortlicher
        {
            get
            {
                if (GetBenutzerKostenstelle.verantwortlich_id != null)
                {
                    return Tam.GetBenutzer((int)GetBenutzerKostenstelle.verantwortlich_id);
                }
                    
                return null;
            }
        }

        /// <summary>
        /// Gets the inventar costcenter responsible
        /// </summary>
        public TamAccess.tamBenutzer GetInventarKostenstelleVerantwortlicher
        {
            get
            {
                if (GetInventarKostenstelle.verantwortlich_id != null)
                {
                    return Tam.GetBenutzer((int)GetInventarKostenstelle.verantwortlich_id);
                }
                    
                return null;
            }
        }

        /// <summary>
        /// Gets the user location
        /// </summary>
        public TamAccess.tamStandort GetBenutzerStandort
        {
            get
            {
                if (GetBenutzer != null)
                {
                    return Tam.GetStandort((int) GetBenutzer.standort_id);
                }

                return null;
            }
        }

        /// <summary>
        /// Gets the inventar location
        /// </summary>
        public TamAccess.tamStandort GetInventarStandort
        {
            get
            {
                if (Inventar.standort_id != null) return Tam.GetStandort((int) Inventar.standort_id);
                return null;
            }
        }

        /// <summary>
        /// Gets the inventar location
        /// </summary>
        public TamAccess.tamLager GetLager
        {
            get
            {
                if (Inventar?.lager_id != null) return Tam.GetLager((int) Inventar?.lager_id);
                return null;
            }
            
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="inventarId"></param>
        public TamModel(int inventarId, TamCtx tamCtx = null)
        {
            //IConfiguration config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            //var connStr = config.GetConnectionString("TAMAccessEntities");
            Tam = tamCtx ?? new TamCtx(); // new TamAccess.Base.Tam(connStr);
            Inventar = Tam.GetInventar(inventarId);
        }

        public override string ToString()
        {
            return $"TamModel[{Id}]";
        }

        /// <summary>
        /// Gets a tam bereich object list
        /// </summary>
        /// <param name="tamCustomerIds"></param>
        /// <returns></returns>
        public List<TamCustomer> GetTamCustomerByIds(List<int> tamCustomerIds)
        {
            List<TamCustomer> tamCustomerList = new List<TamCustomer>();
            foreach (var tamCustomerId in tamCustomerIds)
            {
                var tamBereich = Tam.GetBereich(tamCustomerId);
                TamCustomer tamCustomer = new TamCustomer
                {
                    Id = tamBereich.id, 
                    Name = tamBereich.bezeichnung
                };
                tamCustomerList.Add(tamCustomer);
            }

            return tamCustomerList;
        }

    }
}
