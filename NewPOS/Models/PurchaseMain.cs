namespace NewPOS.Models
{
    public class PurchaseMain
    {
        public int Id { get; set; } 
        public string Note { get; set; }    
        public int SupplierId { get; set; }
        public DateTime Date { get; set; }  
        public bool Status { get; set; }    
        public int CreatedBy { get; set; }
        public int InvoiceNumber { get; set; } 
        public string SupplierName { get; set; }    
        public List<Supplier> suppliers { get; set; }
    }
}
