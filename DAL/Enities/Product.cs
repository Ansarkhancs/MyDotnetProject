using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Enities
{
	public class Product
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string? Description { get; set; }
		public string? Company { get; set; }
		public Guid TypeId { get; set; }
		public bool Status { get; set; }


	}
}
