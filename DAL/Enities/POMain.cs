using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Enities
{
    public class POMain
    {
        public Guid Id { get; set; }
        public string? PONumber { get; set; }
        public Guid VendorId { get; set; }
        public DateTime PODate { get; set; }
        public string? Note { get; set; }
        public string? TotalPOPrice { get; set; }

        public virtual List<PODetail> PODetails { get; set; } = new List<PODetail>();
        //public virtual List<ProductInventory> ProductInventories { get; set; } = new List<ProductInventory>();

    }
}
