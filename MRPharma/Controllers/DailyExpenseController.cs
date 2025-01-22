using BAL.Interfaces;
using DAL.Enities;
using Microsoft.AspNetCore.Mvc;
using MRPharma.Models;

namespace MRPharma.Controllers
{
	public class DailyExpenseController : Controller
	{
		private IDailyExpenses _dailyExpenses;
		public DailyExpenseController(IDailyExpenses dailyExpenses)
		{
			_dailyExpenses = dailyExpenses;	
		}
		public IActionResult List()
		{
			var listModel = new List<DailyExpensesModel>();
			var data = _dailyExpenses.GetAllDailyExpense();
			foreach (var item in data) {
				var model = new DailyExpensesModel();
				model.Note = item.Note;
				model.Amount = item.Amount;
				model.Date = item.Date;
				listModel.Add(model);
			}

			return View(listModel);
		}

		[HttpGet]
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public IActionResult Create(DailyExpensesModel expenses)
		{
			if (ModelState.IsValid)
			{
				var dailydata=new DailyExpenses();
				dailydata.ID = Guid.NewGuid();
				dailydata.Date = expenses.Date;
				dailydata.Note= expenses.Note;
				dailydata.Amount= expenses.Amount;
				var DailyExpense = _dailyExpenses.AddDailyExpense(dailydata);
			}

			return View(expenses);
		}

		public IActionResult Edit(Guid Id)
		{
			var expense=_dailyExpenses.GetDailyExpenseById(Id);
			if (expense == null)
			{ 
				return NotFound();
			}
			var dailyExpenseModel= new DailyExpensesModel();
            Id = expense.ID;
			

			return View();
		}

		[HttpGet]
		public IActionResult Delete(Guid Id) 
		{
			_dailyExpenses.DeleteDailyExpense(Id);
			return RedirectToAction("Create");
		}
	}
}
