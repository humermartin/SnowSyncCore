using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SnowSyncCoreRepository.Data.Models
{
    [Table("Principals")]
    public partial class Principal
    {
        [Key]
        public Guid Id { get; set; }

        public string UserName { get; set; }

        public Guid RoleId { get; set; }

        public bool Active { get; set; }

        public DateTime CreateTime { get; set; }

        [ForeignKey("RoleId")]
        public virtual ManagementRole ManagementRole { get; set; }
    }
}
