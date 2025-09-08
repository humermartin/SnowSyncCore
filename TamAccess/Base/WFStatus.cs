using System.Linq;
using System.Data.Entity;

namespace TamAccess.Base
{
    public partial class Tam
    {

        public tamWF_Instance_Status GetWfStatus(int id_inventar)
        {
            return _tamEntities.tamWF_Instance_Status.FirstOrDefault(s => s.id_inventar == id_inventar);
        }

        public tamWF_Instance_Status UpdateWfStatus(tamWF_Instance_Status wis)
        {
            _tamEntities.Entry(wis).State = EntityState.Modified;
            _tamEntities.SaveChanges();
            return wis;
        }
    }
}
