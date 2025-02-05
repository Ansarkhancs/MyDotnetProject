using BAL.Interfaces;
using DAL.Enities;
using Microsoft.AspNetCore.Mvc;
using MRPharma.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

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


                if (ModelState.IsValid)
                {
                    var dailydata = new DailyExpenses();
                    dailydata.ID = Guid.NewGuid();
                    dailydata.Date = expenses.Date;
                    dailydata.Note = expenses.Note;
                    dailydata.Amount = expenses.Amount;
                    var DailyExpense = _dailyExpenses.AddDailyExpense(dailydata);
                }

                return View(expenses);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public IActionResult Edit(Guid ID)
        {
            try
            {

                // here we pass the repository Data to Model, we store the repository data in expense variable, and then create object for medel by giving the name dailyExpenseModel.
                var expense = _dailyExpenses.GetDailyExpenseById(ID);
                if (expense == null)
                {
                    return NotFound();
                }
                var dailyExpenseModel = new DailyExpensesModel
                {
                    ID = expense.ID,
                    Note = expense.Note,
                    Amount = expense.Amount,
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

                    };
                    _dailyExpenses.UpdateDailyExpense(updateDailyExpense);
                    return RedirectToAction("Create");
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
            _dailyExpenses.DeleteDailyExpense(Id);
            return RedirectToAction("Create");
        }
    }
}
