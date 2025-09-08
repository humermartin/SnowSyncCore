using System;
using System.Collections.Generic;
using System.Linq;
using TamAccess.Model;

namespace TamAccess.Base
{
    public partial class Tam
    {
        public enum Berechtigung
        {
            WS_Stammdaten, WS_Berechtigungen, WS_Zubehör, WS_Arbeitsplätze, WS_Arbeitsplatz, WS_ShopPage,
            // additional SpecialGeraete
            MitarbeiterAnlegen, MitarbeiterBearbeiten, MitarbeiterLoeschen,
            Webshop
        }

        public List<tamUmberechtigung> GetBerechtigungen(int benutzerId)
        {
            var bers = GetPersonal(benutzerId).ToList();
            bers.Add(new tamUmberechtigung { Bezeichnung = Berechtigung.WS_ShopPage.ToString() });
            bers.AddRange(GetByGroup(benutzerId));
            bers.AddRange(GetByTeamGruppe(benutzerId));
            bers.AddRange(GetByTeam(benutzerId));
            return bers.ToList();
        }

        public bool HasWebshopAllowed(List<tamUmberechtigung> umBenList)
        {
            return umBenList != null && umBenList.Any(b => Berechtigung.Webshop.ToString().Equals(b.Bezeichnung));
        }

        public IEnumerable<tamUmbenutzerberechtigung> Table
        {
            get
            {
                return _tamEntities.tamUmbenutzerberechtigung;
            }
        }

	    public string GetUid(int userId)
	    {
		    return (from ben in _tamEntities.tamBenutzer
			    where ben.id == userId && ben.endoflife_id == null && ben.anzeigen == true
					select ben.uid).FirstOrDefault();
		}

        public IEnumerable<tamUmbenutzerberechtigung> Get(Guid BenutzerUID)
        {
            return from ubb in _tamEntities.tamUmbenutzerberechtigung
                   where ubb.BenutzerUID == BenutzerUID
                   select ubb;
        }

        public IEnumerable<int> GetBereich_Ids(Guid BenutzerUID)
        {
            return from ubb in Get(BenutzerUID)
                   select ubb.bereich_id;
        }

	    public List<AuthorizationModel> GetBenutzerBerechtigungen(int userId)
	    {
		    var benUid = GetUid(userId);

		    return (from benutzer in _tamEntities.tamUmbenutzer
			    join benutzerberechtigung in _tamEntities.tamUmbenutzerberechtigung
				    on benutzer.UID equals benutzerberechtigung.BenutzerUID
				join berechtigung in _tamEntities.tamUmberechtigung
					on benutzerberechtigung.BerechtigungID equals berechtigung.ID
			    where benutzer.Login == benUid &&
					  benutzer.gesperrt == false
				   select new AuthorizationModel
				   {
					   BereichId = benutzerberechtigung.bereich_id,
					   AuthorizationId = benutzerberechtigung.BerechtigungID,
					   UserUID = benutzer.UID,
					   Bezeichnung = berechtigung.Bezeichnung,
					   Read = benutzerberechtigung.rRead,
					   Write = benutzerberechtigung.rWrite,
					   Create = benutzerberechtigung.rCreate,
					   Delete = benutzerberechtigung.rDelete,
					   List = benutzerberechtigung.rList
				   }).ToList();
	    }

        //select * from umbenutzerberechtigung bb 
        //	inner join umberechtigung b on bb.BerechtigungID = b.id
        //	inner join tamUmbenutzer uben on uben.UID = bb.BenutzerUID
        //	inner join benutzer ben on ben.uid = uben.Login and ben.endoflife_id is null
        //	where ben.nachname = 'frühbeck' and bb.read = 1; 
        public IQueryable<tamUmberechtigung> GetPersonal(int benutzerId)
        {
            return from ber in _tamEntities.tamUmberechtigung
                   join bb in _tamEntities.tamUmbenutzerberechtigung on ber.ID equals bb.BerechtigungID
                   join ub in _tamEntities.tamUmbenutzer on bb.BenutzerUID equals ub.UID
                   join ben in _tamEntities.tamBenutzer on ub.Login equals ben.uid
                   where ben.endoflife_id == null && ben.id == benutzerId && bb.rRead == 1
                   select ber;
        }

        //select * from umgruppebenutzer grben 
        //	inner join umgruppe gr on gr.UID = grben.GruppeUID
        //	inner join umgruppeberechtigung grber on grber.GruppeUID = gr.UID 
        //	inner join tamUmberechtigung uber on uber.ID = grber.BerechtigungID
        //	inner join tamUmbenutzer uben on uben.UID = grben.BenutzerUID
        //	inner join benutzer ben on ben.uid = uben.Login and ben.endoflife_id is null
        //	where ben.nachname = 'frühbeck'; 
        public IQueryable<tamUmberechtigung> GetByGroup(int benutzerId)
        {
            return from ber in _tamEntities.tamUmberechtigung
                   join gb in _tamEntities.tamUmgruppeberechtigung on ber.ID equals gb.BerechtigungID
                   join gr in _tamEntities.tamUmgruppe on gb.GruppeUID equals gr.UID
                   join grben in _tamEntities.tamUmgruppebenutzer on gr.UID equals grben.GruppeUID
                   join ub in _tamEntities.tamUmbenutzer on grben.BenutzerUID equals ub.UID
                   join ben in _tamEntities.tamBenutzer on ub.Login equals ben.uid
                   where ben.endoflife_id == null && ben.id == benutzerId && gb.rRead == 1
                   select ber;
        }

        //select * from umgruppebenutzer grben 
        //	inner join umgruppe gr on gr.UID = grben.GruppeUID
        //	inner join umteamgruppe tgr on tgr.GruppeUID = gr.UID
        //	inner join umteam t on t.UID = tgr.TeamUID
        //	inner join umteamberechtigung tber on tber.TeamUID = t.UID 
        //	inner join tamUmberechtigung uber on uber.ID = tber.BerechtigungID
        //	inner join tamUmbenutzer uben on uben.UID = grben.BenutzerUID
        //	inner join benutzer ben on ben.uid = uben.Login and ben.endoflife_id is null
        //	where ben.nachname = 'frühbeck'; 
        public IQueryable<tamUmberechtigung> GetByTeamGruppe(int benutzerId)
        {
            return from ber in _tamEntities.tamUmberechtigung
                   join tb in _tamEntities.tamUmteamberechtigung on ber.ID equals tb.BerechtigungID
                   join t in _tamEntities.tamUmteam on tb.TeamUID equals t.UID
                   join tgr in _tamEntities.tamUmteamgruppe on t.UID equals tgr.TeamUID
                   join gr in _tamEntities.tamUmgruppe on tgr.GruppeUID equals gr.UID
                   join grben in _tamEntities.tamUmgruppebenutzer on gr.UID equals grben.GruppeUID
                   join ub in _tamEntities.tamUmbenutzer on grben.BenutzerUID equals ub.UID
                   join ben in _tamEntities.tamBenutzer on ub.Login equals ben.uid
                   where ben.endoflife_id == null && ben.id == benutzerId && tb.rRead == 1
                   select ber;
        }

        //select * from umteambenutzer tben 
        //	inner join umteam t on t.UID = tben.TeamUID
        //	inner join umteamberechtigung tber on tber.TeamUID = t.UID 
        //	inner join tamUmberechtigung uber on uber.ID = tber.BerechtigungID
        //	inner join tamUmbenutzer uben on uben.UID = tben.BenutzerUID
        //	inner join benutzer ben on ben.uid = uben.Login and ben.endoflife_id is null
        //	where ben.nachname = 'frühbeck'; 
        public IQueryable<tamUmberechtigung> GetByTeam(int benutzerId)
        {
            return from ber in _tamEntities.tamUmberechtigung
                   join tb in _tamEntities.tamUmteamberechtigung on ber.ID equals tb.BerechtigungID
                   join t in _tamEntities.tamUmteam on tb.TeamUID equals t.UID
                   join tben in _tamEntities.tamUmteambenutzer on t.UID equals tben.TeamUID
                   join ub in _tamEntities.tamUmbenutzer on tben.BenutzerUID equals ub.UID
                   join ben in _tamEntities.tamBenutzer on ub.Login equals ben.uid
                   where ben.endoflife_id == null && ben.id == benutzerId && tb.rRead == 1
                   select ber;
        }


    }
}
