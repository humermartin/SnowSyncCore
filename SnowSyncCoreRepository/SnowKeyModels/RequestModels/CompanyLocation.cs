using Newtonsoft.Json;
using System.ComponentModel;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("u_m2m_company_location")]
    public class CompanyLocation
    {
        [JsonProperty("u_company")]
        public string CompanySysId { get; set; }

        [JsonProperty("u_location")]
        public string LocationSysId { get; set; }
    }
}
