namespace MRPharma.Models
{
    public class PODetailModel
    {
        public Guid Id { get; set; }
        public Guid MainId { get; set; }
        public Guid ProductId { get; set; }
        public string? Quantity { get; set; }
        public string? PurchasePrice { get; set; }
        public string? TotalPrice { get; set; }
    }
}
