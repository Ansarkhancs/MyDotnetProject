using BAL.Interfaces;
using DAL.Enities;
using DAL.Migrations;
using Microsoft.AspNetCore.Mvc;
using MRPharma.Models;

namespace MRPharma.Controllers
{
    public class DailyExpenseController : Controller
    {
        private readonly IDailyExpenses _dailyExpenses;
		private readonly IDeletedRecord _deletedRecords;


		public DailyExpenseController(IDailyExpenses dailyExpenses, IUser users, IDeletedRecord deletedRecords)
        {
            _dailyExpenses = dailyExpenses;
            _deletedRecords = deletedRecords;
          
        }
        public IActionResult List()
        {
            try
            {
                var listModel = new List<DailyExpensesModel>();
                var data = _dailyExpenses.GetAllDailyExpense();
                foreach (var item in data)
                {
                    var model = new DailyExpensesModel();
                    model.Note = item.Note;
                    model.Amount = item.Amount;
                    model.Date = item.Date;
                    model.CreatedBy = item.CreatedBy;
                    model.IsActive = item.IsActive;
                    model.ID = item.ID;
                    listModel.Add(model);
                }

                return View(listModel);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(DailyExpensesModel expenses)
        {
         
            try
            {


                //if (ModelState.IsValid)
                //{
                    var dailydata = new DailyExpenses    // object for entity
                    {
                        ID = Guid.NewGuid(),
                        Date = expenses.Date,
                        Note = expenses.Note,
                        Amount = expenses.Amount,
                        CreatedBy=expenses.CreatedBy,
                        IsActive=expenses.IsActive,
                    };

                    _dailyExpenses.AddDailyExpense(dailydata);
                TempData["SuccessMessage"] = "Expense has been added successfully!";
                return RedirectToAction("Create");
               
				//}
    //            else
    //            {
				//	return View(expenses);
				//}
                
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public IActionResult Edit(Guid Id)
        {
            try
            {

                // here we pass the repository Data to Model, we store the repository data in expense variable, and then create object for medel by giving the name dailyExpenseModel.
                var expense = _dailyExpenses.GetDailyExpenseById(Id);
                if (expense == null)
                {
                    return NotFound();
                }
                var dailyExpenseModel = new DailyExpensesModel
                {
                    ID = expense.ID,
                    Note = expense.Note,
                    Amount = expense.Amount,
                    CreatedBy=expense.CreatedBy,
                    IsActive=expense.IsActive,
                    Date = expense.Date
                    
                };
                return View(dailyExpenseModel);

            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public IActionResult Edit(Guid Id, DailyExpensesModel expenses)
        {
            try
            {


                if (ModelState.IsValid)
                {
                    var updateDailyExpense = new DailyExpenses
                    {
                        ID = expenses.ID,
                        Amount = expenses.Amount,
                        Date = expenses.Date,
                        Note = expenses.Note,
						CreatedBy = expenses.CreatedBy,
						IsActive = expenses.IsActive,

					};
                    _dailyExpenses.UpdateDailyExpense(updateDailyExpense);
                    return RedirectToAction("List");
                }
                return View(expenses);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public IActionResult Delete(Guid Id)
        {
            var expense = _dailyExpenses.GetDailyExpenseById(Id);
			if (expense == null)
			{
				return NotFound();
			}

			var deleteRecords = new DeletedRecord
			{
				ModuleType = "DailyExpense",
				ModuleId = expense.ID,
				DeletedBy = User.Identity.Name,
				DeletedAt = DateTime.Now,
			};
			_deletedRecords.AddDeletedRecord(deleteRecords);
			_dailyExpenses.DeleteDailyExpense(Id);
            return RedirectToAction("List");
        }
    }
}
