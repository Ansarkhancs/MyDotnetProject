using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Enities
{
    public class PurchaseReport
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? Product { get; set; }
        public string? Vendor { get; set; }
        public int price { get; set; }

        public DateTime Date { get; set; }
    }
}
