using Newtonsoft.Json;
using SnowSyncCoreRepository.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using TamAccess;

namespace SnowSyncCoreRepository.Models
{
    /********************
        create table IncomingMsg (
	        Id int identity(1,1), 
	        JsonMessage varchar(max),
	        ClassName varchar(1024),
	        ProcessingMessage varchar(max),
	        Status int not null default 0,
	        CustomerId uniqueidentifier,
	        constraint FK_IncomingMsgHasCustomer foreign key (CustomerId) references Customers (Id)
	        );
    */

    public enum InMsgStatus { NEW, HANDLED }

    [Table("IncomingMsg")]
    public partial class IncomingMsg
    {

        [Key]
        public int Id { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public byte[] Stamp { get; set; }

        public DateTime? CreateTime { get; set; } = DateTime.Now;
        
        public DateTime? UpdateTime { get; set; }

        public string JsonMessage { get; set; }

        public string ClassName { get; set; } = typeof(InventoryKey).Name;

        public string ProcessingMessage { get; set; }

        public int Status { get; set; }

        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        public InventoryKey GetObject()
        {
            Type clazz = (ClassName != null ? Type.GetType(ClassName) : typeof(InventoryKey));
            InventoryKey key = (InventoryKey)Activator.CreateInstance(clazz);
            if (JsonMessage == null) return null;
            JsonConvert.PopulateObject(JsonMessage, key);
            return key;
        }

        public IncomingMsg SetObject(InventoryKey key)
        {
            JsonMessage = JsonConvert.SerializeObject(key);
            ClassName = key.GetType().FullName;
            return this;
        }


        public static InventoryKey Convert(tamInventarTriggerevent tamEvent)
        {
            return new InventoryKey { InventoryId = tamEvent.inventarId.Value, ExternalKey = tamEvent.inventarId.ToString() };
        }

        public static InventoryKey Convert(tamInventar inventar)
        {
            return new InventoryKey { InventoryId = inventar.id, ExternalKey = inventar.id.ToString() };
        }

        public override string ToString()
        {
            return $"{ClassName}[{Id},{Customer}]{JsonMessage}";
        }
    }

    public class InventoryKey
    {
        public long InventoryId { get; set; }
        public string ExternalKey { get; set; }
    }
}
