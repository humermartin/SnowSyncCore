using System.Collections.Generic;
using Newtonsoft.Json;

namespace SnowSyncCoreRepository.Models
{
    public class MappedObject
    {
        public string Customer { get; set; }

        public string SnowTable { get; set; }

        public string CustomerTable { get; set; }

        public List<MappedColumn> MappedColumns { get; set; }
    }
}
