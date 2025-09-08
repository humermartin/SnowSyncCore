using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SnowSyncCoreRepository.Data.Models
{
    [Table("UserCoreStaging")]
    public partial class UserCoreStaging
    {
        [Key]
        public Guid Id { get; set; }

        public Guid StageId { get; set; }

        public string Source { get; set; }

        public string UserName { get; set; }
        
        public string Mandant { get; set; }
        
        public string KumsNr { get; set; }
        
        public string Company { get; set; }
        
        public string SubCompany { get; set; }
        
        public string LastName { get; set; }
        
        public string FirstName { get; set; }
        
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
        
        public bool Status { get; set; }
        
        public bool StatusMandant { get; set; }

        public string UserClassification { get; set; }

        public bool ImportedA1Kit { get; set; }

        public DateTime? ImportStartTimeA1Kit { get; set; }

        public DateTime? ImportEndTimeA1Kit { get; set; }

        public string ImportErrorMessageA1Kit { get; set; }

        public bool ImportedA1Int { get; set; }

        public DateTime? ImportStartTimeA1Int { get; set; }

        public DateTime? ImportEndTimeA1Int { get; set; }

        public string ImportErrorMessageA1Int { get; set; }

        public bool ImportedA1Prod { get; set; }

        public DateTime? ImportStartTimeA1Prod { get; set; }

        public DateTime? ImportEndTimeA1Prod { get; set; }

        public string ImportErrorMessageA1Prod { get; set; }

        public DateTime Updated { get; set; }
        
        public DateTime Created { get; set; }
        
        [NotMapped]
        public bool Selected { get; set; }

	}
}
