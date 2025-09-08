using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SnowSyncCoreRepository.Data.Models
{
    [Table("Customers")]
    public partial class Customer
    {
        [Key]
        public Guid Id { get; set; }

        public string Name { get; set; }

        public bool Active { get; set; }

        public string SvcUsername { get; set; }

        public string SvcPassword{ get; set; }

        public DateTime CreateTime { get; set; }

        public override string ToString()
        {
            return $"Customer[{Name},{Id}]";
        }
    }
}
