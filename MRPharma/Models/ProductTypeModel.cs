using System.ComponentModel.DataAnnotations;

namespace MRPharma.Models
{
	public class ProductTypeModel
	{
		public Guid Id { get; set; }

        [Required(ErrorMessage = "Product type is required")]
        public string? Name { get; set; }
		public bool IsActive { get; set; }
	}
}
