using Newtonsoft.Json;
using System.ComponentModel;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("cmn_location")]
    public class Location
    {
        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("parent")]
        public string Parent { get; set; }

        [JsonProperty("u_country_code")]
        public string CountryCode { get; set; }

        [JsonProperty("u_valid_from")]
        public string ValidFrom { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("u_location_type")]
        public string LocationType { get; set; }

        [JsonProperty("latitude")]
        public string Latitude { get; set; }
        
        [JsonProperty("u_busiy_address_number")]
        public string BusiyAddressNumber { get; set; }

        [JsonProperty("stock_room")]
        public string StockRoom { get; set; }

        [JsonProperty("street")]
        public string Street { get; set; }

        [JsonProperty("u_valid_to")]
        public string ValidTo { get; set; }

        [JsonProperty("contact")]
        public string Contact { get; set; }

        [JsonProperty("phone_territory")]
        public string PhoneTerritory { get; set; }

        [JsonProperty("company")]
        public string Company { get; set; }

        [JsonProperty("lat_long_error")]
        public string LatLongError { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("u_status")]
        public string Status { get; set; }

        [JsonProperty("longitude")]
        public string Longitude { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("u_active")]
        public bool Active { get; set; }
        
        [JsonProperty("u_dq")]
        public string Dq { get; set; }

        [JsonProperty("u_village")]
        public string Village { get; set; }

        [JsonProperty("full_name")]
        public string FullName { get; set; }

        [JsonProperty("fax_phone")]
        public string FaxPhone { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("u_political_district")]
        public string PoliticalDistrict { get; set; }
        
    }
}
