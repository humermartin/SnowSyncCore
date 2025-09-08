using System.ComponentModel;
using Newtonsoft.Json;

namespace SnowSyncCoreRepository.SnowKeyModels.RequestModels
{
    [DisplayName("sys_user")]
    public class SysUser
    {
        [JsonProperty("active")]
        public bool Active { get; set; }

        [JsonProperty("building")]
        public string Building { get; set; }
        
        [JsonProperty("calendar_integration")]
        public string CalendarIntegration { get; set; }

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("company")]
        public string CompanySysId { get; set; }

        [JsonProperty("cost_center")]
        public string CostCenterSysId { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("user_password")]
        public string UserPassword { get; set; }

        [JsonProperty("location")]
        public string LocationSysId { get; set; }

        [JsonProperty("u_task_time_worked_default_service_description")]
        public string TaskTimeWorkedDefaultServiceDescription { get; set; }

        [JsonProperty("u_academic_title")]
        public string AcademicTitle { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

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
        
        [JsonProperty("u_name_suffix")]
        public string NameSuffix { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("department")]
        public string DepartmentSysId { get; set; }

        [JsonProperty("u_a1_overall_department")]
        public string A1OverallDepartmentSysId { get; set; }

        [JsonProperty("vip")]
        public string Vip { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("home_phone")]
        public string HomePhone { get; set; }

        [JsonProperty("time_format")]
        public string TimeFormat { get; set; }

        [JsonProperty("default_perspective")]
        public string DefaultPerspective { get; set; }
        
        [JsonProperty("u_room_number")]
        public string RoomNumber { get; set; }
        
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
        
        [JsonProperty("user_name")]
        public string UserName { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("sys_class_name")]
        public string SysClassName { get; set; }

        [JsonProperty("internal_integration_user")]
        public string InternalIntegrationUser { get; set; }

        [JsonProperty("mobile_phone")]
        public string MobilePhone { get; set; }

        [JsonProperty("street")]
        public string Street { get; set; }
        
        [JsonProperty("u_company_visibility_type")]
        public string CompanyVisibilityType { get; set; }

        [JsonProperty("u_sso_userid_softpoint")]
        public string SsoUseridSoftpoint { get; set; }
        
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
        public string ManagerSysId { get; set; }

        [JsonProperty("u_name_reverse")]
        public string NameReverse { get; set; }

        [JsonProperty("last_name")]
        public string LastName { get; set; }

        [JsonProperty("middle_name")]
        public string MiddleName { get; set; }

        [JsonProperty("schedule")]
        public string Schedule { get; set; }

        [JsonProperty("u_a1_cd_company")]
        public string A1CdCompany { get; set; }

        [JsonProperty("u_absentflag")]
        public string AbsentFlag { get; set; }

        [JsonProperty("date_format")]
        public string DateFormat { get; set; }

        [JsonProperty("ldap_server")]
        public string LdapServerSysId { get; set; }
    }
}
