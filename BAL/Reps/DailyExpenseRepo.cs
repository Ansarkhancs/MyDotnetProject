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
	public class DailyExpenseRepo : IDailyExpenses

	{

		private readonly MRContext _context;
		public DailyExpenseRepo(MRContext context)
		{
			_context = context;
		}
		public bool AddDailyExpense(DailyExpenses customer)
		{
			throw new NotImplementedException();
		}

		public void DeleteDailyExpense(Guid id)
		{

			throw new NotImplementedException();
		}

		public IEnumerable<DailyExpenses> GetAllDailyExpense()
		{
			throw new NotImplementedException();
		}

		public DailyExpenses GetDailyExpenseById(Guid id)
		{
			throw new NotImplementedException();
		}

		public void UpdateDailyExpense(DailyExpenses customer)
		{
			throw new NotImplementedException();
		}
	}
}
