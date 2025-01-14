using DAL.Enities;

namespace MRPharma.Models
{
    public class SalesMainModel
    {
        public Guid Id { get; set; }
        public string? SaleNO { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now.Date;
        public string? Note { get; set; }
        public string? TotalSalePrice { get; set; }
        public string? CustomerName { get; set; }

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
