namespace MRPharma.Models
{
    public class SalesDetailModel
    {
        public Guid Id { get; set; }
        public Guid SalesMainId { get; set; }
        public Guid ProductId { get; set; }
        public string? Quantity { get; set; }
        public string? SalePrice { get; set; }
        public string? TotalPrice { get; set; }
    }
}
