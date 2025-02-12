using BAL.Interfaces;
using DAL;
using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reps
{
	public class DeletedRecordRepo : IDeletedRecord
	{
		private readonly MRContext _context;

		public DeletedRecordRepo(MRContext context)
        {
			_context = context;
		}
        public void AddDeletedRecord (DeletedRecord record)
		{
			try
			{
				_context.DeletedRecords.Add (record);
				_context.SaveChanges();
				
			}
			catch (Exception )
			{
				throw;
			}
			
			
		}

		public IEnumerable<DeletedRecord> GetAllDeletedRecords()
		{
			try
			{
				return _context.DeletedRecords.ToList();

			}
			catch (Exception)
			{
				throw;
			}

		}
	}
}