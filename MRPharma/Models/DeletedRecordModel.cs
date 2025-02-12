namespace MRPharma.Models
{
	public class DeletedRecordModel
	{
		public Guid Id { get; set; } = Guid.NewGuid();
		public Guid ModuleId { get; set; }
		public string ModuleType { get; set; }
			
		public DateTime DeletedAt { get; set; }=DateTime.Now;
		public string? DeletedBy { get; set; }
		
	}
}
