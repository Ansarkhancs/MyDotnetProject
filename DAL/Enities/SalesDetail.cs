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
        public Guid SaleMainId { get; set; }
        public virtual SalesMain SalesMain { get; set; }
        public Guid ProductId { get; set; }
        public string? Quantity { get; set; }
        public string? SalePrice { get; set; }
        public string? TotalPrice { get; set; }
    }
}
