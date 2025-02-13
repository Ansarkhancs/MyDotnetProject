using System.ComponentModel.DataAnnotations.Schema;

namespace MRPharma.Models
{
	public class SalesReportModel
	{
		public Guid Id { get; set; } = Guid.NewGuid();
        public string Note { get; set; }
        public string Vender { get; set; }
        public int Price { get; set; }
        public DateTime Date { get; set; }

		[NotMapped] // If you don't want these to be part of the database
		public DateTime? FromDate { get; set; }

		[NotMapped]
		public DateTime? ToDate { get; set; }
	}
}
