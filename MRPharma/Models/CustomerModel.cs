using System.ComponentModel.DataAnnotations;

namespace MRPharma.Models
{
    public class CustomerModel
    {
        public Guid Id { get; set; }

		[Required(ErrorMessage = "Customer Name is required")]
		public string? Name { get; set; }


		[Required(ErrorMessage = "Email is required")]
		[EmailAddress(ErrorMessage = "Invalid Email Address")]
		public string? Email { get; set; }


		[Required(ErrorMessage = "Address is required")]
		public string? Address { get; set; }


		[Required(ErrorMessage = "Phone No is required")]
		public string? PhoneNo { get; set; }
    }
}
