using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
	public interface IDeletedRecord
	{
	    void AddDeletedRecord (DeletedRecord record);
		IEnumerable<DeletedRecord> GetAllDeletedRecords();
	}
}
