using DAL.Enities;

namespace MRPharma.Models
{
    public class POMainModel
    {
        public Guid Id { get; set; }
        public string? PONumber { get; set; }
        public Guid VendorId { get; set; }
        public DateTime PODate { get; set; } = DateTime.Now.Date;
        public string? Note { get; set; }
        public string? TotalPOPrice { get; set; }
        public string? RoleName { get; set; }

        public List<PODetail> PODetails { get; set; } = new List<PODetail>();
    

        public string ProductName(Guid productId)
        {
           
            var product = Products.FirstOrDefault(p => p.Id == productId);
            return product != null ? product.Name : "Product Not Found";
        }

    
        public List<Product> Products { get; set; }
       


    }
}
