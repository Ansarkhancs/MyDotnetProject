using BAL.Interfaces;
using DAL.Enities;
using Microsoft.AspNetCore.Mvc;
using MRPharma.Models;

namespace MRPharma.Controllers
{
	public class SalesReportController : Controller
	{
		private readonly ISalesReport _salesReport;
		private readonly ISales _sales;

		public SalesReportController(ISalesReport salesReport, ISales sale)
		{
			_salesReport = salesReport;
			_sales = sale;
		}
		

		[HttpGet]
		public IActionResult List()
		{
			try
			{
				var salesrecord = new List<SalesReportModel>();
				var record = _salesReport.GetSalesReports();
				foreach (var data in record)
				{
					var Record = new SalesReportModel();
					Record.Id = data.Id;
					Record.Date = data.Date;
					Record.Vender = data.Vender;
					Record.Price = data.Price;
					Record.Note = data.Note;
					salesrecord.Add(Record);
				}
				return View(salesrecord);
			}
			catch (Exception)
			{
				throw;
			}

		}

		[HttpGet]
		public IActionResult FilterSales(DateTime? FromDate, DateTime? ToDate)
		{
			if (!FromDate.HasValue || !ToDate.HasValue)
			{
				TempData["ErrorMessage"] = "Please select both dates.";
				return RedirectToAction("List");
			}

			
			var salesEntities = _salesReport.GetSalesByDateRange(FromDate.Value, ToDate.Value);

			
			var salesModels = salesEntities.Select(s => new SalesReportModel
			{
				Id = s.Id,
				Date = s.Date,
				Vender = s.Vender,
				Note = s.Note,
				Price = s.Price,
			}).ToList();

			
			var totalPrice = salesModels.Sum(s => s.Price);  

			
			ViewBag.TotalPrice = totalPrice;
			ViewBag.FromDate = FromDate;
			ViewBag.ToDate = ToDate;

			return View("List", salesModels);
		}



	}
}
