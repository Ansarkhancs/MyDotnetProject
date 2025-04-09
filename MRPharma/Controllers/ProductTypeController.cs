using BAL.Interfaces;
using DAL.Enities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MRPharma.Models;
using System;
using System.Linq;

namespace MRPharma.Controllers
{
	[Authorize]
	public class ProductTypeController : Controller
	{
		private readonly IProductType _productType;
		private readonly IDeletedRecord _deletedRecord;

		public ProductTypeController(IProductType productType,IDeletedRecord deletedRecord)
		{
			_productType = productType;
			_deletedRecord = deletedRecord;
		}

		[HttpGet]
		public IActionResult ProductTypes()
		{
			try
			{
				var productTypes = _productType.GetAllProducttype()
					.Select(pt => new ProductTypeModel
					{
						Id = pt.Id,
						Name = pt.Name,
						IsActive = pt.IsActive
					});
				return View(productTypes);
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
		public ActionResult Create(ProductTypeModel productType)
		{
			if (ModelState.IsValid)
			{
				var addProductType = new ProductType
				{
					IsActive = productType.IsActive,
					Name = productType.Name
				};
				_productType.AddProductType(addProductType);
				TempData["SuccessMessage"] = "Product has been defined Successfully!";
				return RedirectToAction("ProductTypes");
			}
			return View(productType);
		}

		public ActionResult Edit(Guid id)
		{
			var productType = _productType.GetProductTypeById(id);
			if (productType == null)
			{
				return NotFound();
			}

			var productTypeModel = new ProductTypeModel
			{
				Id = productType.Id,
				Name = productType.Name,
				IsActive = productType.IsActive
			};
			return View(productTypeModel);
		}

		[HttpPost]
		public ActionResult Edit(Guid id, ProductTypeModel productType)
		{
			try
			{
				if (ModelState.IsValid) 
				{ 
				var updateType = new ProductType
				{
					Id = productType.Id,
					Name = productType.Name,
					IsActive = productType.IsActive
				};
				_productType.UpdateProductType(updateType);
				return RedirectToAction("ProductTypes");
                }
				return View(productType);
            }
			catch (Exception)
			{
				throw;
			}
		}

		[HttpGet]
		public IActionResult Delete(Guid id)
		{

			var producttype=_productType.GetProductTypeById(id);
			if (producttype == null)
			{
				return NotFound();
			}

			var deletedRecords = new DeletedRecord
			{
				ModuleType="ProductType",
				ModuleId=producttype.Id,
				DeletedAt=DateTime.Now,
				DeletedBy=User.Identity.Name
			};
			_deletedRecord.AddDeletedRecord(deletedRecords);
			_productType.DeleteProductType(id);
			return RedirectToAction(nameof(ProductTypes));
		}
	}
}
