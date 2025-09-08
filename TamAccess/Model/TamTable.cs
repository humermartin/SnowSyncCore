using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Model
{
    public class TamTable
    {
        public string Name { get; set; }

        public List<TamColumn> Columns { get; set; }
    }
}
