using BAL.Interfaces;
using DAL.Enities;
using Microsoft.AspNetCore.Mvc;
using MRPharma.Models;

namespace MRPharma.Controllers
{
	public class DeletedRecordsController : Controller
	{
		private readonly IDeletedRecord _record;

		public DeletedRecordsController(IDeletedRecord record)
        {
			_record = record;
		}

		[HttpGet]
        public IActionResult List()
		{
			try
			{
				var deleterecord = new List<DeletedRecordModel>();
				var record = _record.GetAllDeletedRecords();
				foreach (var data in record)
				{
					var Record = new DeletedRecordModel();
					Record.Id = data.Id;
					Record.ModuleId = data.ModuleId;
					Record.DeletedBy = data.DeletedBy;
					Record.DeletedAt = data.DeletedAt;
					Record.ModuleType = data.ModuleType;
					deleterecord.Add(Record);
				}
				return View(deleterecord);
			}
			catch (Exception)
			{
				throw;
			}
			
		}
	}
}
