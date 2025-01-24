namespace MRPharma.Models
{
	public class CustomerKataModel
	{
        public Guid ID { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal OrderAmount { get; set; }
        public int RemaningAmount { get; set; }
		public bool IsActive { get; set; }
	}
}
