using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Base
{
    public partial class Tam
    {

        public enum TABLE_NAME { benutzer, inv_info } // inventar deprecated!!

        /// <summary>
        /// ATTENTION: this is the LAST used ID, only use for testing
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public int GetLastId(TABLE_NAME name)
        {
            int nextId = new TAMAccessEntities().tam_dok_table.First(dt => dt.name.Equals(name.ToString())).nextid;
            return nextId;
        }

        /// <summary>
        /// implements INCREMENT -> GET (first update, then read new NextID)
        /// </summary>
        /// <returns></returns>
        public int NextBenutzerId()
        {
            int nextUserId = DokTableNextId(TABLE_NAME.benutzer);
            return nextUserId;
        }

        public int NextInvInfoId()
        {
            int nextId = DokTableNextId(TABLE_NAME.inv_info);
            return nextId;
        }


        /// <summary>
        /// implements INCREMENT -> GET (first update, then read new NextID), use with CARE!!
        /// </summary>
        /// <returns></returns>
        public int DokTableNextId(TABLE_NAME name)
        {
            _tamEntities.Database.ExecuteSqlCommand("UPDATE dok_table SET nextid = nextid + 1 WHERE name = {0}", name.ToString());
            return GetLastId(name);
        }


    }
}
