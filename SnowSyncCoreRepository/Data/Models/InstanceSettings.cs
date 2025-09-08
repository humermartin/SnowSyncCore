using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SnowSyncCoreRepository.Data.Models
{
    [Table("InstanceSettings")]
    public partial class InstanceSettings
    {

        [Key]
        public System.Guid Id { get; set; }

        public string InstanzName { get; set; }

        public string Servername { get; set; }

        public int Port { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public string ProxyServer { get; set; }

        public string ProxyUserName { get; set; }

        public string ProxyUserPassword { get; set; }

        public Nullable<int> ProxyPort { get; set; }

        public Nullable<System.DateTime> LastChanged { get; set; }

        public Nullable<System.DateTime> Created { get; set; }

    }
}
