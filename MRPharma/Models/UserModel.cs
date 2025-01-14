using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MRPharma.Models
{
    public class UserModel
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage ="Name must be required")]
        public string? Name { get; set; }
        [Required(ErrorMessage ="Email must be required")]
        [EmailAddress(ErrorMessage ="Invalid Email")]
        public string? Email { get; set; }
        [Required(ErrorMessage ="Password must be required")]
        public string? Password { get; set; }

        [Required(ErrorMessage ="Confirm Password must be required")]
		[Compare("Password", ErrorMessage = "Passwords do not match")]
		[Display(Name = "Confirm Password")]
		public string? ConfirmPassword { get; set; }
        public bool IsActive { get; set; }

        [Required(ErrorMessage = "Role Name is required")]
        public Guid? RoleId { get; set; }
        public string? RoleName { get; set; }
	}
}
