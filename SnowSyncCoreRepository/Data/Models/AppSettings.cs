using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SnowSyncCoreRepository.Data.Models
{
    [Table("AppSettings")]
    public partial class AppSettings
    {
        [Key]
        public Guid Id { get; set; }

        public string Key { get; set; }

        public string Value { get; set; }

        public DateTime Created { get; set; }
        
    }
}
