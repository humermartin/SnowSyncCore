using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Model
{
	public class AuthorizationModel
	{
		public Guid UserUID { get; set; }
		public int AuthorizationId { get; set; }
		public int BereichId { get; set; }
		public string Bezeichnung { get; set; }
		public byte Read { get; set; }
		public byte Write { get; set; }
		public byte Create { get; set; }
		public byte Delete { get; set; }
		public byte List { get; set; }
	}
}
