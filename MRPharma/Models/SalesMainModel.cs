using DAL.Enities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MRPharma.Models
{
    public class SalesMainModel
    {
		[Key]
		public Guid Id { get; set; }
        public string? SaleNO { get; set; }

		[ForeignKey("Custumer")]
		public Guid CustomerId { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now.Date;
        public string? Note { get; set; }
        public string? TotalSalePrice { get; set; }
        public string? CustomerName { get; set; }

		public virtual List<CustomerKataModel> CustomerKataModels { get; set; } = new List<CustomerKataModel>();

		public decimal OrderAmount => CustomerKataModels?.OrderByDescending(c => c.OrderDate).FirstOrDefault()?.OrderAmount ?? 0;
		public int RemaningAmount => CustomerKataModels?.OrderByDescending(c => c.OrderDate).FirstOrDefault()?.RemaningAmount ?? 0;
		public virtual List<SalesDetail> SalesDetails { get; set; } = new List<SalesDetail>();

        public List<Product> Products { get; set; }

        public string ProductName(Guid productId)
        {

            var product = Products.FirstOrDefault(p => p.Id == productId);
            return product != null ? product.Name : "Product Not Found";
        }

        public string ProductDescription(Guid productId)
        {

            var product = Products.FirstOrDefault(p => p.Id == productId);
            return product != null ? product.Description : "Product Not Found";
        }
    }
}
