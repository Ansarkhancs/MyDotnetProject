using System.ComponentModel.DataAnnotations.Schema;

namespace MRPharma.Models
{
    public class PurchaseReportModel
    {
        public Guid Id { get; set; }
        public string Product { get; set; }
        public string Vendor { get; set; }
        public int price { get; set; }

        public DateTime Date { get; set; }

        [NotMapped] // If you don't want these to be part of the database
        public DateTime? FromDate { get; set; }

        [NotMapped]
        public DateTime? ToDate { get; set; }
    }
}
