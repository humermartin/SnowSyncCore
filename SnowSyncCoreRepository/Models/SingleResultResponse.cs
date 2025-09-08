using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace SnowSyncCoreRepository.Models
{
    public class SingleResultResponse
    {
        [JsonProperty("results")]
        public List<string> Results { get; set; }
    }
}
