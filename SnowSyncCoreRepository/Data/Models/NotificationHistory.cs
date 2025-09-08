using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SnowSyncCoreRepository.Data.Models
{
    [Table("NotificationHistory")]
    public partial class NotificationHistory
    {

        [Key]
        public System.Guid Id { get; set; }

        public int ExternalId { get; set; }

        public int MandantId { get; set; }

        public string Object { get; set; }

        public string Message { get; set; }

        public DateTime? CreateTime { get; set; }

    }
}
