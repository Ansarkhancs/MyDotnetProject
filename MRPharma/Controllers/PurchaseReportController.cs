using BAL.Interfaces;
using DAL.Enities;
using DAL.Migrations;
using Microsoft.AspNetCore.Mvc;
using MRPharma.Models;

namespace MRPharma.Controllers
{
    public class PurchaseReportController : Controller
    {
        private readonly IPurchaseReport _purchase;
        private readonly IPO _pO;

        public PurchaseReportController(IPurchaseReport purchase,IPO pO)
        {
           _purchase = purchase;
            _pO = pO;
        }
        public IActionResult List()
        {
            try
            {
                var purchaseRecord = new List<PurchaseReportModel>();
                var purchase = _purchase.GetPurchaseReports();
                foreach (var data in purchase)
                {
                    var purchaseOrder = new PurchaseReportModel();
                    purchaseOrder.Id = data.Id;
                    purchaseOrder.price = data.price;
                    purchaseOrder.Product = data.Product;
                    purchaseOrder.Vendor = data.Vendor;
                    purchaseOrder.Date = data.Date;
                    purchaseRecord.Add(purchaseOrder);
                }
                return View(purchaseRecord);
            }
            catch (Exception)
            {
                throw;
            }
            
        }
        [HttpGet]
        public IActionResult FilterPurchase(DateTime? FromDate, DateTime? ToDate)
        {
            if (!FromDate.HasValue || !ToDate.HasValue)
            {
                TempData["ErrorMessage"] = "Please select both dates.";
                return RedirectToAction("List");
            }

            var PurchaseEntities = _purchase.GetPurchaseByDateRange(FromDate.Value, ToDate.Value);

            // ✅ Convert to PurchaseReportModel instead of SalesReportModel
            var PurchaseModels = PurchaseEntities.Select(s => new PurchaseReportModel
            {
                Id = s.Id,
                Date = s.Date,
                Vendor = s.Vendor,  // ✅ Correct property name
                Product = s.Product, // ✅ Correct property name
                price = s.price,
            }).ToList();

            var totalPrice = PurchaseModels.Sum(s => s.price);

            ViewBag.TotalPrice = totalPrice;
            ViewBag.FromDate = FromDate;
            ViewBag.ToDate = ToDate;

            return View("List", PurchaseModels); // ✅ Now returning correct model
        }


    }
}
