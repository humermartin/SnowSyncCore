using System.Linq;

namespace TamAccess.Base
{
    public partial class Tam
    {
        public tamLager GetLager(int id)
        {
            return _tamEntities.tamLager.FirstOrDefault(l => l.endoflife_id == null && l.id == id);
        }
    }
}
