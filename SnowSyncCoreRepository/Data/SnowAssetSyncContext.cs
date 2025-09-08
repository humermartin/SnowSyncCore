using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using SnowSyncCoreRepository.Data.Models;
using SnowSyncCoreRepository.Models;
using System;

namespace SnowSyncCoreRepository.Data
{
    public partial class SnowAssetSyncContext : DbContext
    {
        private IDbContextTransaction tx = null;

        //todo - handle secure connection string data

        public string DBHOST { get; set; } = @"VMSNWQP160\ICTS_SNOW_DWH";

        public string DBNAME
        {
            get
            {
                IConfiguration config = new ConfigurationBuilder().AddJsonFile("tam_appsettings.json").Build();
                return config.GetValue<string>("DatabaseName");
            }
        } 

        public string DBUSER { get; set; } = "dwh_sync";

        public string DBPWD { protected get; set; } = "W$5WZQh!h23KGcC2";

        public DbSet<AppSettings> AppSettings { get; set; }

        public DbSet<ManagementRole> ManagementRole { get; set; }

        public DbSet<Principal> Principals { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<InstanceSettings> InstanceSettings { get; set; }

        public DbSet<IncomingMsg> IncomingMsgs { get; set; }

        public DbSet<NotificationHistory> NotificationHistory { get; set; }

        public DbSet<MappingConfigurations> MappingConfigurations { get; set; }

        public DbSet<UserCoreStaging> UserCoreStaging { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(GetConnectionString(), builder =>
            {
                builder.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
            });
        }


        public void BeginTransaction()
        {
            tx = Database.BeginTransaction();
        }

        public bool HasTransaction()
        {
            return tx != null;
        }

        public void Commit()
        {
            if (tx != null)
            {
                tx.Commit();
                tx = null;
            }
        }

        public void Rollback()
        {
            if (tx != null)
            {
                tx.Rollback();
                tx = null;
            }
        } 

        string GetConnectionString()
        {
            return "Server=" + DBHOST + ";Database=" + DBNAME + ";User Id=" + DBUSER + ";Password=" + DBPWD;
        }
    }
}
