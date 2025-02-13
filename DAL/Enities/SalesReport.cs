using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Enities
{
	public class SalesReport
	{
		public Guid Id { get; set; } = Guid.NewGuid();
		public string Note { get; set; }
		public string Vender { get; set; }
		public int Price { get; set; }
		public DateTime Date { get; set; }

	}
}
