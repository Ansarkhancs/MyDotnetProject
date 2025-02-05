using System.ComponentModel.DataAnnotations.Schema;

namespace MRPharma.Models
{
    public class SalesDetailModel
    {
        public Guid Id { get; set; }

		[ForeignKey("SalesMain")]
		public Guid SaleMainId { get; set; }

        [ForeignKey("Product")]
        public Guid ProductId { get; set; }
        public string? Quantity { get; set; }
        public string? SalePrice { get; set; }
        public string? TotalPrice { get; set; }

    }
}
