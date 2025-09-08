using Newtonsoft.Json;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class LocationResponse
    {
        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("company")]
        public SnowReference Company { get; set; }

        [JsonProperty("contact")]
        public SnowReference Contact { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("fax_phone")]
        public string FaxPhone { get; set; }

        [JsonProperty("parent")]
        public SnowReference Parent { get; set; }

        [JsonProperty("u_country_code")]
        public SnowReference CountryCode { get; set; }

        [JsonProperty("u_valid_from")]
        public string ValidFrom { get; set; }

        
        [JsonProperty("u_location_type")]
        public string LocationType { get; set; }

        [JsonProperty("latitude")]
        public string Latitude { get; set; }

        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }

        [JsonProperty("u_busiy_address_number")]
        public string BusiyAddressNumber { get; set; }

        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }

        [JsonProperty("stock_room")]
        public string StockRoom { get; set; }

        [JsonProperty("street")]
        public string Street { get; set; }

        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }

        [JsonProperty("u_valid_to")]
        public string ValidTo { get; set; }

       

        [JsonProperty("phone_territory")]
        public string PhoneTerritory { get; set; }

        [JsonProperty("u_active")]
        public string Active { get; set; }

       

        [JsonProperty("lat_long_error")]
        public string LatLongError { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("u_status")]
        public string Status { get; set; }

        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }

        [JsonProperty("longitude")]
        public string Longitude { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("u_dq")]
        public string Dq { get; set; }

        [JsonProperty("u_village")]
        public string Village { get; set; }

        [JsonProperty("sys_mod_count")]
        public string SysModCount { get; set; }

        [JsonProperty("sys_tags")]
        public string SysTags { get; set; }

        [JsonProperty("time_zone")]
        public string TimeZone { get; set; }

        [JsonProperty("full_name")]
        public string FullName { get; set; }

       

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("u_political_district")]
        public string PoliticalDistrict { get; set; }

    }
}
