using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Enities
{
    public class SalesMain
    {
        public Guid Id { get; set; }
        public string? SaleNO { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime SaleDate { get; set; }
        public string? Note { get; set; }
        public string? TotalSalePrice { get; set; }

        public virtual List<SalesDetail> SalesDetails { get; set; } = new List<SalesDetail>();
        //public virtual List<ProductInventory> ProductInventories { get; set; } = new List<ProductInventory>();
    }
}
