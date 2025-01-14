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
		public VendorController(IVendor vendor)
		{
			_vendor = vendor;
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
			_vendor.DeleteVendor(id);
			return RedirectToAction(nameof(Vendors));
		}
	}
}
