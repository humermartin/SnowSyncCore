using System.Collections.Generic;
using Newtonsoft.Json;

namespace SnowSyncCoreRepository.Models
{
    public class SnowInstances
    {
        [JsonProperty("a1prod")]
        public bool SnowInstanceA1Prod { get; set; }

        [JsonProperty("a1int")]
        public bool SnowInstanceA1Int { get; set; }

        [JsonProperty("a1kit")]
        public bool SnowInstanceA1Kit { get; set; }

        /// <summary>
        /// get active snow instances
        /// </summary>
        public List<string> GetActiveInstances
        {
            get
            {
                List<string> activeSnowInstances = new List<string>();
                if(SnowInstanceA1Kit)
                {
                    activeSnowInstances.Add("a1kit");
                }
                if (SnowInstanceA1Int)
                {
                    activeSnowInstances.Add("a1int");
                }
                if (SnowInstanceA1Prod)
                {
                    activeSnowInstances.Add("a1prod");
                }

                return activeSnowInstances;
            }
        }

    }
}
