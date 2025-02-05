using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Enities
{
    public class CustomerKata
    {
        public Guid Id { get; set; }

		[ForeignKey("Customer")]
		public Guid CustomerId { get; set; }
        public DateTime OrderDate { get; set; }

		public decimal TotalSalePrice { get; set; }
		public decimal OrderAmount { get; set; }
        public int RemaningAmount { get; set; }
    }
}
