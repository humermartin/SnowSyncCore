using Newtonsoft.Json;
using System.ComponentModel;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("u_m2m_company_location")]
    public class M2MCompanyLocation
    {
        [JsonProperty("u_location ")]
        public string Location { get; set; }

        [JsonProperty("u_company ")]
        public string Company { get; set; }

    }
}
