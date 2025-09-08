using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Base
{
    public class genehmigungskette_ablauf
    {
        private int _id = int.MinValue;
        private string _list = string.Empty;
        private int _list_id = int.MinValue;
        private int _reihenfolge = int.MinValue;
        private string _inventar_art = string.Empty;
        private int _genehmigung_art = int.MinValue;
        private string _contact_type = string.Empty;
        private string _target = string.Empty;
        private string _inventar_id = string.Empty;
        private string _bedarfs_id = string.Empty;
        private bool _status = false;
        private int _userid = int.MinValue;
        private DateTime _changetime = DateTime.MinValue;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string List
        {
            get { return _list; }
            set { _list = value; }
        }

        public int List_id
        {
            get { return _list_id; }
            set { _list_id = value; }
        }

        public int Reihenfolge
        {
            get { return _reihenfolge; }
            set { _reihenfolge = value; }
        }

        public string Inventar_art
        {
            get { return _inventar_art; }
            set { _inventar_art = value; }
        }

        public int Genehmigung_art
        {
            get { return _genehmigung_art; }
            set { _genehmigung_art = value; }
        }

        public string Contact_type
        {
            get { return _contact_type; }
            set { _contact_type = value; }
        }

        public string Target
        {
            get { return _target; }
            set { _target = value; }
        }

        public string Inventar_id
        {
            get { return _inventar_id; }
            set { _inventar_id = value; }
        }

        public string Bedarfs_id
        {
            get { return _bedarfs_id; }
            set { _bedarfs_id = value; }
        }

        public bool Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public int Userid
        {
            get { return _userid; }
            set { _userid = value; }
        }

        public DateTime Changetime
        {
            get { return _changetime; }
            set { _changetime = value; }
        }

        public genehmigungskette_ablauf() { }

        public genehmigungskette_ablauf(int id)
        {
            this._id = id;
            Load();
        }

        public void Load()
        {
            if (int.MinValue == this._id) throw new InvalidIdException("ID was not set.");
            else
            {
                string sqlcommand = "SELECT [id], [list], [list_id], [reihenfolge], [inventar_art], [genehmigung_art], [contact_type], [target] ,[inventar_id] ,[bedarfs_id] ,[status] ,[userid] ,[changetime] from [TAM].[dbo].[genehmigungskette_ablauf] where [ID] = @id;";
                var tamAccessEnt = new TAMAccessEntities();
                System.Data.Entity.Infrastructure.DbRawSqlQuery rawQuery = tamAccessEnt.Database.SqlQuery(this.GetType(), sqlcommand, new SqlParameter("@id", this._id.ToString()));
                foreach (var item in rawQuery)
                {
                    genehmigungskette_ablauf db_value = item as genehmigungskette_ablauf;
                    if (db_value != null)
                    {
                        CopyProperties(db_value);
                        break;
                    }
                }
            }
        }

        public void CopyProperties(genehmigungskette_ablauf other)
        {
            var props = this.GetType().GetProperties().Where(p => p.CanRead && p.CanWrite);
            foreach (PropertyInfo pi in props)
            {
                pi.SetValue(this, pi.GetValue(other));
            }
        }
    }

    public class InvalidIdException : Exception
    {
        public InvalidIdException() { }
        public InvalidIdException(string message) : base(message) { }
        public InvalidIdException(string message, Exception inner) : base(message, inner) { }
    }
}
