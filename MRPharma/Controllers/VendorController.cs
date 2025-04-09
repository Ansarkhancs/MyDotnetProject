using BAL.Interfaces;
using DAL.Enities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MRPharma.Models;

namespace MRPharma.Controllers
{
	[Authorize]
	public class VendorController : Controller
	{
		private readonly IVendor _vendor;
		private readonly IDeletedRecord _deletedRecord;

		public VendorController(IVendor vendor,IDeletedRecord deletedRecord)
		{
			_vendor = vendor;
			_deletedRecord = deletedRecord;
		}
		[HttpGet]
		public IActionResult Vendors()
		{
			try
			{
				var vendors = _vendor.GetAllVendor()
					.Select(pt => new VendorModel
					{
						Id = pt.Id,
						Name = pt.Name,
						Status = pt.Status,
						Location = pt.Location,
					});
				return View(vendors);
			}
			catch (Exception)
			{
				throw;
			}
		}

		public ActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public ActionResult Create(VendorModel vendor)
		{
			if (ModelState.IsValid)
			{
				var addvendor = new Vendor
				{
					Name = vendor.Name,
					Status = vendor.Status,
					Location = vendor.Location,
				};
				_vendor.AddVendor(addvendor);
				TempData["SuccessMessage"] = "Vendor has been added Successfully!";
				return RedirectToAction("Vendors");

			}
			return View(vendor);
		}

		public ActionResult Edit(Guid id)
		{
			var vendor = _vendor.GetVendorById(id);
			if (vendor == null)
			{
				return NotFound();
			}

			var vendorModel = new VendorModel
			{
				Id = vendor.Id,
				Name = vendor.Name,
				Status = vendor.Status,
				Location = vendor.Location,
			};
			return View(vendorModel);
		}

		[HttpPost]
		public ActionResult Edit(Guid id, VendorModel vendor)
		{
			try
			{
				if (ModelState.IsValid)
				{
					var updatevendor = new Vendor
					{
						Id = vendor.Id,
						Name = vendor.Name,
						Status = vendor.Status,
						Location = vendor.Location,
					};
					_vendor.UpdateVendor(updatevendor);
					return RedirectToAction("Vendors");
				}
				return View(vendor);
			}
			catch (Exception)
			{
				throw;
			}
		}

		[HttpGet]
		public IActionResult Delete(Guid id)
		{
			var vendor=_vendor.GetVendorById(id);
			if (vendor == null)
			{
				return NotFound();
			}
			var deletedRecords = new DeletedRecord
			{
				ModuleType = "Vendor",
				ModuleId = vendor.Id,
				DeletedAt = DateTime.Now,
				DeletedBy = User.Identity.Name,
			};
			_deletedRecord.AddDeletedRecord(deletedRecords);
			_vendor.DeleteVendor(id);
			return RedirectToAction(nameof(Vendors));
		}
	}
}
