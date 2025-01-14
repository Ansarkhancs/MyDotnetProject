using DAL.Enities;

namespace MRPharma.Models
{
    public class ProductQuantityModel
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
		public string ProductName { get; set; }


	}
}
