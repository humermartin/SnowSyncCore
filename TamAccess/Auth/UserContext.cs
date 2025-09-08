using System;
using System.Collections.Generic;
using System.Linq;
using TamAccess.Base;
using TamAccess.Model;

namespace TamAccess.Auth
{
    [Serializable()]
    public class UserContext
    {
        public static readonly UserContext Empty = new UserContext();

        public tamBenutzer Benutzer { get; set; }
        private tamM_xxx_benutzer_zusatz _zusatz = new tamM_xxx_benutzer_zusatz();
        private List<tamUmberechtigung> _berechtigungen = new List<tamUmberechtigung>();
        private List<tamBenutzer_benutzergruppe> _benutzerGruppen = new List<tamBenutzer_benutzergruppe>();
        private List<int> _forbiddenDeviceIds = new List<int>();

        private bool initialized = false;

        public bool Initialized
        {
            get { return initialized; }
            set { initialized = value; }
        }

        public tamM_xxx_benutzer_zusatz Zusatz
        {
            get { return _zusatz; }
            set { _zusatz = value; }
        }

        public String Firma { get; set; }
        public String Standort { get; set; }
        public String Kostenstelle { get; set; }

        public List<tamUmberechtigung> Berechtigungen { get { return _berechtigungen; } set { _berechtigungen = value; } }

        public List<tamBenutzer_benutzergruppe> BenutzerGruppen { get { return _benutzerGruppen; } set { _benutzerGruppen = value; } }

        public List<int> ForbiddenDeviceIds { get { return _forbiddenDeviceIds; } set { _forbiddenDeviceIds = value; } }

		public List<AuthorizationModel> BenutzerBerechtigungen { get; set; }

        public UserContext(bool initialized = false)
        {
            Benutzer = new tamBenutzer();
            this.initialized = initialized;
        }

        /// <summary>
        /// Load and Initialize a User by benutzer.id
        /// </summary>
        /// <param name="user_id"></param>
        public UserContext(int user_id)
        {
            Initialize(new Tam().GetBenutzer(user_id));
        }

        public UserContext(tamBenutzer benutzer)
        {
            Initialize(benutzer);
        }

        /// <summary>
        /// Load and Initialize a User by benutzer.uid
        /// </summary>
        /// <param name="uid"></param>
        public UserContext(string uid, int bereichId)
        {
            Initialize(new Tam().GetBenutzerByUid(uid, bereichId));
        }

        /// <summary>
        /// check UmBerechtigung for this User
        /// </summary>
        /// <param name="berechtigung"></param>
        /// <returns></returns>
        public bool May(Tam.Berechtigung berechtigung)
        {
            return _berechtigungen.Any(b => berechtigung.ToString().Equals(b.Bezeichnung));
        }

        /// <summary>
        /// Initialize a User for Benutzer
        /// </summary>
        /// <param name="b"></param>
        /// <param name="mainUser"></param>
        /// <returns></returns>
        public UserContext Initialize(tamBenutzer b, tamBenutzer mainUser = null)
        {
            Benutzer = b;
            if (b != null)
            {
                initializeZusatz(Benutzer.id);
                initialized = true;
            }
            if (mainUser != null)
            {
                Benutzer.VerantwortlicherBenutzer = mainUser;
            }
            return this;
        }

        /// <summary>
        /// Initialize UmBerechtigungen for Benutzer
        /// </summary>
        /// <returns></returns>
        public UserContext InitializeUserContext()
        {
            var tam = new Tam();
            Berechtigungen = tam.GetBerechtigungen(Benutzer.id);
            BenutzerGruppen = tam.GetBenutzerGruppen(Benutzer.id);
            ForbiddenDeviceIds = tam.GetForbidden(Benutzer);
	        BenutzerBerechtigungen = tam.GetBenutzerBerechtigungen(Benutzer.id);
            return this;
        }

        private void initializeZusatz(int benutzerId)
        {
            Zusatz = new Tam().GetZusatzByBenutzerId(benutzerId);
        }
    }

}
