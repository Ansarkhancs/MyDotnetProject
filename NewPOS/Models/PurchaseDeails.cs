namespace NewPOS.Models
{
    public class PurchaseDeails
    {
        public int Id { get; set; } 
        public int MainId { get; set; } 
        public int ProductId { get; set; }
        public int PurchasePrice { get; set; }
        public int SalePrice { get; set; }
        public int Qty { get; set; }
        public int UnitId { get; set; }
        public int CategoryId { get; set; }
        public int TotalPrice { get; set; }
        public decimal KG { get; set; }
        public decimal GR { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
