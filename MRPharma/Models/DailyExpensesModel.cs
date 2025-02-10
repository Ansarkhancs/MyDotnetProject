using System.ComponentModel.DataAnnotations;

namespace MRPharma.Models
{
	public class DailyExpensesModel
	{
        [Key]
        public Guid ID { get; set; }
        public int Amount { get; set; }
        public DateTime Date { get; set; }
        public string Note { get; set; }
        public string CreatedBy { get; set; }

		public bool IsActive { get; set; }
	}
}
