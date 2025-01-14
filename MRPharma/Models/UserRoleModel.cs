using System.ComponentModel.DataAnnotations;

namespace MRPharma.Models
{
	public class UserRoleModel
	{
		public Guid Id { get; set; }
        [Required(ErrorMessage = "Role name is required")]
        public string? Name { get; set; }
		public bool IsActive { get; set; }
		
	}
}
