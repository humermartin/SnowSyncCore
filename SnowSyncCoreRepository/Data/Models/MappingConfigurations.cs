using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SnowSyncCoreRepository.Data.Models
{
    [Table("MappingConfigurations")]
    public partial class MappingConfigurations
    {
        [Key]
        public Guid Id { get; set; }

        public string Name { get; set; }

        public Guid CustomerId { get; set; }

        public string ServiceNowTable { get; set; }

        public string CustomerTable { get; set; }

        public string Configuration { get; set; }

        public DateTime? LastChanged { get; set; }

        public DateTime? Created { get; set; }

        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }
    }
}
