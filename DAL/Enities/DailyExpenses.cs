using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Enities
{
	public class DailyExpenses
	{
        public Guid ID { get; set; }
        public int Amount { get; set; }
        public DateTime Date { get; set; }
        public string Note { get; set; }
        public string CreatedBy { get; set; }
		public bool IsActive { get; set; }
	}
}
