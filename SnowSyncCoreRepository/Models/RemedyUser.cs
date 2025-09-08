using System;

namespace SnowSyncCoreRepository.Models
{
    [Serializable]
    public class RemedyUser
    {
        public string Mandant { get; set; }

        public string KumsNr { get; set; }

        public string Company { get; set; }

        public string SubCompany { get; set; }

        public string LastName { get; set; }

        public string FirstName { get; set; }

        public string UserName { get; set; }

        public string Department { get; set; }

        public string SubDepartment { get; set; }

        public string DepartmentName { get; set; }

        public string CorporateAccount { get; set; }

        public string CountryCode { get; set; }

        public string Street { get; set; }

        public string City { get; set; }

        public string Zip { get; set; }

        public string Email { get; set; }

        public string Group { get; set; }

        public string Phone { get; set; }

        public string Mobile { get; set; }

        public string Role { get; set; }

        public string Language { get; set; }

        public string Status { get; set; }

        public string StatusMandant { get; set; }

        public string UserClassification { get; set; }
    }
}
