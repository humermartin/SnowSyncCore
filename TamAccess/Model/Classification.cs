using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Model
{
    public class Classification
    {
        public int Id { get; set; }

        public string SerienNr { get; set; }

        public string InventarNr { get; set; }

        public string Type { get; set; }

        public string AssetFunction { get; set; }

        public DateTime? KlassifizierungsDatum { get; set; }

        public string Reason { get; set; }
    }
}
