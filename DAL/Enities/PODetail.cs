using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Enities
{
    public class PODetail
    {
        public Guid Id { get; set; }

        [ForeignKey("POMain")]
        public Guid POMainId { get; set; }
        public virtual POMain POMain { get; set; }
        public Guid ProductId { get; set; }
        public string? Quantity { get; set; }
        public string? PurchasePrice { get; set;}
        public string? TotalPrice { get; set; }

    }
}
