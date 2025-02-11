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
		public bool AddDailyExpense(DailyExpenses Expense)
		{
			try
			{
				_context.DailyExpenses.Add(Expense);
				_context.SaveChanges();
				return true;
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		public void DeleteDailyExpense(Guid id)
		{
			try
			{
				var Expense = _context.DailyExpenses.FirstOrDefault(x => x.ID == id);
				if (Expense != null)
				{
					_context.DailyExpenses.Remove(Expense);
					_context.SaveChanges();
				}

			}
			catch (Exception)
			{
				throw;
			}

		}


		public IEnumerable<DailyExpenses> GetAllDailyExpense()
		{
			try
			{
				return _context.DailyExpenses.ToList();
			}
			catch(Exception)
			{
				throw;
			}
		}

		public DailyExpenses GetDailyExpenseById(Guid id)
		{
			try
			{
				var ExpenseByID=_context.DailyExpenses.FirstOrDefault(a=>a.ID == id);
				if(ExpenseByID == null)
				{
					throw new InvalidOperationException("Expense Not Found");
				}
				return ExpenseByID;
			}
			catch(Exception)
			{
				throw;
			}
		}

		public void UpdateDailyExpense(DailyExpenses Expense)
		{
			try
			{
				var existingExpense = _context.DailyExpenses.FirstOrDefault(u => u.ID == Expense.ID);
				if (existingExpense != null)
				{
					existingExpense.Amount = Expense.Amount;
					existingExpense.Date = Expense.Date;
					existingExpense.Note = Expense.Note;
					existingExpense.CreatedBy = Expense.CreatedBy;

					_context.SaveChanges();
				}
			}
			catch (Exception)
			{

				throw;
			}
		}
	}
}
