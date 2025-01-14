using System.ComponentModel.DataAnnotations;

namespace MRPharma.Models
{
	public class VendorModel
	{
		public Guid Id { get; set; }

		[Required(ErrorMessage = "Name is required")]
		public string? Name { get; set; }

		[Required(ErrorMessage = "Location is required")]
		public string? Location { get; set; }
		public bool Status { get; set; }
	}
}
