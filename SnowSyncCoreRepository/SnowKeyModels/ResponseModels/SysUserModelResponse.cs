using Newtonsoft.Json;
using SnowSyncCoreRepository.SnowConnector;

namespace SnowSyncCoreRepository.SnowKeyModels.ResponseModels
{
    public class SysUserModelResponse
    {
        [JsonProperty("calendar_integration")]
        public string CalendarIntegration { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("user_password")]
        public string UserPassword { get; set; }

        [JsonProperty("last_login_time")]
        public string LastLoginTime { get; set; }

        [JsonProperty("u_task_time_worked_default_service_description")]
        public string TaskTimeWorkedDefaultServiceDescription { get; set; }

        [JsonProperty("u_academic_title")]
        public string AcademicTitle { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("sys_updated_on")]
        public string SysUpdatedOn { get; set; }

        [JsonProperty("u_visible_companies")]
        public string VisibleCompanies { get; set; }

        [JsonProperty("building")]
        public SnowReference Building { get; set; }

        [JsonProperty("web_service_access_only")]
        public string WebServiceAccessOnly { get; set; }

        [JsonProperty("u_lockedflag")]
        public string LockedFlag { get; set; }

        [JsonProperty("notification")]
        public string Notification { get; set; }

        [JsonProperty("u_central_person")]
        public string CentralPerson { get; set; }

        [JsonProperty("enable_multifactor_authn")]
        public string EnableMultifactorAuthn { get; set; }

        [JsonProperty("sys_updated_by")]
        public string SysUpdatedBy { get; set; }

        [JsonProperty("sso_source")]
        public string SsoSource { get; set; }

        [JsonProperty("u_name_suffix")]
        public string NameSuffix { get; set; }

        [JsonProperty("sys_created_on")]
        public string SysCreatedOn { get; set; }

        [JsonProperty("u_password_last_reset")]
        public string PasswordLastReset { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("u_a1_overall_department")]
        public SnowReference A1OverallDepartment { get; set; }

        [JsonProperty("vip")]
        public string Vip { get; set; }

        [JsonProperty("sys_created_by")]
        public string SysCreatedBy { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("home_phone")]
        public string HomePhone { get; set; }

        [JsonProperty("time_format")]
        public string TimeFormat { get; set; }

        [JsonProperty("last_login")]
        public string LastLogin { get; set; }

        [JsonProperty("default_perspective")]
        public string DefaultPerspective { get; set; }

        [JsonProperty("active")]
        public string Active { get; set; }

        [JsonProperty("sys_domain_path")]
        public string SysDomainPath { get; set; }

        [JsonProperty("u_room_number")]
        public string RoomNumber { get; set; }

        [JsonProperty("cost_center")]
        public SnowReference CostCenter { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("employee_number")]
        public string EmployeeNumber { get; set; }

        [JsonProperty("u_corporate_number")]
        public string CorporateNumber { get; set; }

        [JsonProperty("u_fax_phone")]
        public string FaxPhone { get; set; }

        [JsonProperty("gender")]
        public string Gender { get; set; }

        [JsonProperty("u_sso_userid_a1")]
        public string SsoUseridA1 { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("failed_attempts")]
        public string FailedAttempts { get; set; }

        [JsonProperty("user_name")]
        public string UserName { get; set; }

        [JsonProperty("roles")]
        public string Roles { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("sys_class_name")]
        public string SysClassName { get; set; }

        [JsonProperty("sys_id")]
        public string SysId { get; set; }

        [JsonProperty("internal_integration_user")]
        public string InternalIntegrationUser { get; set; }

        [JsonProperty("ldap_server")]
        public SnowReference LdapServer { get; set; }

        [JsonProperty("mobile_phone")]
        public string MobilePhone { get; set; }

        [JsonProperty("street")]
        public string Street { get; set; }

        [JsonProperty("company")]
        public SnowReference Company { get; set; }

        [JsonProperty("u_company_visibility_type")]
        public string CompanyVisibilityType { get; set; }

        [JsonProperty("u_sso_userid_softpoint")]
        public string SsoUseridSoftpoint { get; set; }

        [JsonProperty("department")]
        public SnowReference Department { get; set; }

        [JsonProperty("u_type")]
        public string Type { get; set; }

        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("introduction")]
        public string Introduction { get; set; }

        [JsonProperty("preferred_language")]
        public string PreferredLanguage { get; set; }

        [JsonProperty("u_sso_userid_a1_asmp")]
        public string SsoUseridA1Asmp { get; set; }

        [JsonProperty("manager")]
        public SnowReference Manager { get; set; }

        [JsonProperty("u_name_reverse")]
        public string NameReverse { get; set; }

        [JsonProperty("locked_out")]
        public string LockedOut { get; set; }

        [JsonProperty("sys_mod_count")]
        public string SysModCount { get; set; }
        
        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("u_task_time_worked_default_type_of_service")]
        public string TaskTimeWorkedDefaultTypeOfService { get; set; }

        [JsonProperty("middle_name")]
        public string MiddleName { get; set; }

        [JsonProperty("sys_tags")]
        public string SysTags { get; set; }

        [JsonProperty("time_zone")]
        public string TimeZone { get; set; }

        [JsonProperty("schedule")]
        public string Schedule { get; set; }

        [JsonProperty("u_a1_cd_company")]
        public string A1CdCompany { get; set; }

        [JsonProperty("u_absentflag")]
        public string AbsentFlag { get; set; }

        [JsonProperty("date_format")]
        public string DateFormat { get; set; }

        [JsonProperty("location")]
        public SnowReference Location { get; set; }

        
    }
}
