using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
	public interface IDailyExpenses
	{
		public bool AddDailyExpense(DailyExpenses customer);
		void UpdateDailyExpense(DailyExpenses customer);
		void DeleteDailyExpense(Guid id);
		IEnumerable<DailyExpenses> GetAllDailyExpense();
		DailyExpenses GetDailyExpenseById(Guid id);
	}
}
