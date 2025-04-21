using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Enities
{
    public class SalesDetail
    {
        public Guid Id { get; set; }

        [ForeignKey("SalesMain")]
		[Column("SaleMainId")]
		public Guid SaleMainId { get; set; }
        public virtual SalesMain SalesMain { get; set; }   // The virtual keyword in C# is used to indicate that a property or method can be overridden in a derived class.

		[ForeignKey("Product")]
		public Guid ProductId { get; set; }
        public string? Quantity { get; set; }
        public string? SalePrice { get; set; }
        public string? TotalPrice { get; set; }
    }
}
