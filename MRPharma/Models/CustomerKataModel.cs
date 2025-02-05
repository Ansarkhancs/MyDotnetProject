using System.ComponentModel.DataAnnotations.Schema;

namespace MRPharma.Models
{
	public class CustomerKataModel
	{
        public Guid ID { get; set; }

        [ForeignKey("Product")]
        public Guid CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalSalePrice { get; set; }
        public decimal OrderAmount { get; set; }
        public int RemaningAmount { get; set; }


    }
}
