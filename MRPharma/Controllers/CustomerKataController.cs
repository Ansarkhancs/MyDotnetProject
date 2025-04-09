using BAL.Interfaces;
using DAL.Enities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MRPharma.Models;

namespace MRPharma.Controllers
{
	public class CustomerKataController : Controller
	{
		private readonly ICustomerKata _customerKata;
		private readonly ICustomer _customer;
		
		public CustomerKataController(ICustomerKata customerKata, ICustomer customer)
		{
			_customerKata = customerKata;
			_customer = customer;
			

		}

		//[HttpGet]
		//public JsonResult GetCustomerDetails(Guid id)
		//{
		//	var customer = _customerKata.GetCustomerKataByCustomer(id); // Fetch the customer details

		//	var custmermodel = new List<CustomerKataModel>();

		//	foreach (var item in customer)
		//	{
		//		var customerDetails = new CustomerKataModel
		//		{
		//			OrderDate = item.OrderDate,  // Use actual OrderDate from the customer object
		//			OrderAmount = item.OrderAmount,
		//			RemaningAmount = item.RemaningAmount
		//		};
		//		custmermodel.Add(customerDetails);


		//		return Json(customerDetails);
		//	}

		//	return Json(null);
		//}

		[HttpGet]
		public JsonResult GetCustomerRemainingAmount(Guid customerId)
		{
			var customerList = _customerKata.GetCustomerKataByCustomer(customerId).OrderByDescending(x=>x.OrderDate).FirstOrDefault();

			if (customerList == null)
			{
				return Json(new { remainingAmount = 0, error = "Customer data not found." });
			}

			return Json(new { remainingAmount = customerList.RemaningAmount });
		}


		[HttpGet]
		public JsonResult GetCustomerDetails(Guid id)   // here CustomerId will come....
		{
			var customerList = _customerKata.GetCustomerKataByCustomer(id)     //this will Get CustomerKata by CustomerId and set in decending Order according to date. and convert it into list.
											.OrderByDescending(item => item.OrderDate) // Order latest first
											.ToList();

			var totalRemainingAmount = customerList.Sum(item => item.RemaningAmount);

			var customerModels = customerList.Select(item => new CustomerKataModel   // this will select the Three columns only OrderDate, OrderAmount, And RemaningAmount and make a new list and pass to it
			{
				OrderDate = item.OrderDate,
				TotalSalePrice=item.TotalSalePrice,
				OrderAmount = item.OrderAmount,
				RemaningAmount = item.RemaningAmount
			}).ToList();

			//customerModels.Insert(0, new CustomerKataModel
			//{
			//	OrderDate = DateTime.MinValue,  // Placeholder or empty date
			//	TotalSalePrice = 0,             // Set to 0, or any other placeholder value
			//	OrderAmount = 0,                // Set to 0, or any other placeholder value
			//	RemaningAmount = totalRemainingAmount // Show the sum in the first row
			//});

			return Json(customerModels); // Return ordered list as JSON
			
		}






		public IActionResult List()
		{
			var listModel = new List<CustomerKataModel>();
			//var data = _customerKata.GetAllCustomerKatas();
			//foreach (var item in data)
			//{
			//	var model = new CustomerKataModel();
			//	model.OrderDate = item.OrderDate;
			//	model.CustomerId = item.CustomerId;
			//	model.OrderAmount = item.OrderAmount;
			//	model.RemaningAmount = item.RemaningAmount;
			//	model.IsActive=item.Isactive;
			//	model.ID = item.Id;
			//	listModel.Add(model);
			//}
			var customer = _customer.GetAllCustomer();
			ViewBag.customer = customer.Select(customer => new SelectListItem
			{
				Value = customer.Id.ToString(),
				Text = customer.Name


			}).ToList();
			return View(listModel);
		}

		[HttpGet]
		public IActionResult Create()
		{
			var customer = _customer.GetAllCustomer();
			ViewBag.customer = customer.Select(customer => new SelectListItem
			{
				Value = customer.Id.ToString(),
				Text = customer.Name


			}).ToList();

			return View();

		}

		[HttpPost]
		public IActionResult Create(CustomerKataModel kata)
		{
			try
			{

				if (ModelState.IsValid)
				{

					var customerKatas = new CustomerKata();
					customerKatas.Id = Guid.NewGuid();
					customerKatas.CustomerId = kata.CustomerId;
					customerKatas.OrderDate = DateTime.Now;
					customerKatas.OrderAmount = kata.OrderAmount;
					customerKatas.RemaningAmount = kata.RemaningAmount;
					_customerKata.AddCustomerKata(customerKatas);
                    TempData["SuccessMessage"] = "Kata has been added successfully!";
                    return RedirectToAction("Create");
				}
				else
				{
					return View(kata);
				}
				
			}
			catch
			{
				throw;
			}
			}


			
		[HttpGet]
		public IActionResult Delete(Guid Id)
		{
			_customerKata.DeleteCustomerKata(Id);
			return RedirectToAction("Create");
		}

		[HttpGet]
		public IActionResult Edit(Guid ID)
		{
			try
			{

				var kata = _customerKata.GetCustomerKataById(ID);


				if (kata == null)
				{
					return NotFound();
				}


				var customerkataModel = new CustomerKataModel
				{
					ID = kata.Id,
					OrderDate = DateTime.Now,
					OrderAmount = kata.OrderAmount,
					RemaningAmount = kata.RemaningAmount
				};

				return View(customerkataModel);
			}
			catch (Exception)
			{

				throw;
			}
		}

		[HttpPost]
		public IActionResult Edit(Guid Id, CustomerKataModel kata)
		{
			try
			{
				if (ModelState.IsValid)
				{
					var updatecustomerkata = new CustomerKata
					{
						Id = kata.ID,
						OrderDate = DateTime.Now,
						OrderAmount = kata.OrderAmount,
						RemaningAmount = kata.RemaningAmount
					};
					_customerKata.UpdateCustomerKata(updatecustomerkata);
					return RedirectToAction("Create");
				}
				return View(kata);

			}
			catch
			{
				throw;
			}


		}

	}
}
