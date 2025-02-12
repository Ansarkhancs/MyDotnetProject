using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Enities
{
	public class DeletedRecord
	{
		public Guid Id { get; set; }=Guid.NewGuid();
		public Guid ModuleId { get; set; }
		public string ModuleType { get; set; }

		public DateTime DeletedAt { get; set; } = DateTime.Now;
		public string? DeletedBy { get; set; }
	}
}
