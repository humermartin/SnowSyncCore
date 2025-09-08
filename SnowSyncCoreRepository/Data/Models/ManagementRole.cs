using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SnowSyncCoreRepository.Data.Models
{
    [Table("ManagementRole")]
    public partial class ManagementRole
    {
        [Key]
        public Guid Id { get; set; }

        public string RoleName { get; set; }

        public DateTime? CreateTime { get; set; }
    }
}
