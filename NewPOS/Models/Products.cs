namespace NewPOS.Models
{
    public class Products
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; } 
        public int SalePrice { get; set; }  
        public int PurchasePrice { get; set; }  
        public DateTime UpdatedDate { get; set; }
        public int UpdatedBy { get; set; }
        public bool Status { get; set; }
        public string CategoryName { get; set; }    
        public List<Category> Categories { get; set; }  

    }
}
