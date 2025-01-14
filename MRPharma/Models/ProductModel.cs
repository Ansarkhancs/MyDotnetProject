using System.ComponentModel.DataAnnotations;

namespace MRPharma.Models
{
	public class ProductModel
	{
		public Guid Id { get; set; }

		[Required(ErrorMessage = "Product name is required")]
		public string? Name { get; set; }

		[Required(ErrorMessage = "Description is required")]
		public string? Description { get; set; }

		[Required(ErrorMessage = "Company name is required")]
		public string? Company { get; set; }
		public bool Status { get; set; }

		[Required(ErrorMessage = "Type Name is required")]
		public Guid? TypeId { get; set; }
		
		public string? TypeName { get; set; }

	}
}
