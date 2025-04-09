using BAL.Interfaces;
using BAL.Reps;
using DAL.Enities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MRPharma.Models;

namespace MRPharma.Controllers
{
	[Authorize]
	public class ProductController : Controller
	{
		private readonly IProduct _productService;
		private readonly IProductType _producttypeService;
		private readonly IDeletedRecord _deletedRecord;

		public ProductController(IProduct productService, IProductType producttypeService,IDeletedRecord deletedRecord)
		{
			_productService = productService;
			_producttypeService = producttypeService;
			_deletedRecord = deletedRecord;
		}

		[HttpGet]
		public IActionResult Products()
		{
			try
			{
				var productListModel = new List<ProductModel>();
				var products = _productService.GetAllProduct();
				if (products != null)
				{
					foreach (var product in products)
					{
						var typeName = "";
						try
						{
							var productType = _producttypeService.GetProductTypeById(product.TypeId);
							typeName = productType.Name;
						}
						catch (InvalidOperationException ex)
						{
							// Log the exception or handle it as needed
							// For now, simply skip this product and continue
							continue;
						}

						var model = new ProductModel()
						{
							Name = product.Name,
							Description = product.Description,
							Company = product.Company,
							Id = product.Id,
							Status = product.Status,
							TypeName = typeName
						};
						productListModel.Add(model);
					}
				}
				return View(productListModel);
			}
			catch (Exception)
			{
				throw;
			}
		}

		public ActionResult Create()
		{
			var productType = _producttypeService.GetAllProducttype();
			ViewBag.Roles = productType.Select(role => new SelectListItem
			{
				Value = role.Id.ToString(),
				Text = role.Name
			}).ToList();
			return View();
		}

		[HttpPost]
		public ActionResult Create(ProductModel product)
		{
			try
			{
				if (ModelState.IsValid)
				{
					var addproduct = new Product();
					addproduct.Description = product.Description;
					addproduct.Name = product.Name;

					addproduct.Status = product.Status;
					addproduct.Company = string.IsNullOrEmpty(product.Company) ? "MRPharma" : product.Company;

					addproduct.TypeId = product.TypeId ?? Guid.Empty;
					_productService.AddProduct(addproduct);
					TempData["SuccessMessage"] = "Product has been added successfully!";
					return RedirectToAction("Products");
				}
				else
				{
					// If model state is invalid, repopulate the dropdown before returning the view
					PopulateTypeDropdown();
					return View(product);
				}
			}
			catch (Exception)
			{
				throw;
			}
		}



		public ActionResult Edit(Guid id)
		{
			var product = _productService.GetProductById(id);
			if (product == null)
			{
				return NotFound();
			}

			var productModel = new ProductModel
			{
				Id = product.Id,
				Name = product.Name,
				Description = product.Description,
				Company = product.Company,
				TypeId = product.TypeId,
				Status = product.Status,
			};

			var productType = _producttypeService.GetAllProducttype();
			ViewBag.Roles = productType.Select(role => new SelectListItem
			{
				Value = role.Id.ToString(),
				Text = role.Name
			}).ToList();

			return View(productModel); // Return the correct model type
		}

		[HttpPost]
		public ActionResult Edit(ProductModel product)
		{
			try
			{
				if (ModelState.IsValid)
				{
					var addproduct = new Product();
					addproduct.Id = product.Id;
					addproduct.Name = product.Name;
					addproduct.Description = product.Description;
					addproduct.Company = product.Company;
					addproduct.TypeId = product.TypeId ?? Guid.Empty;
					addproduct.Status = product.Status;
					_productService.UpdateProduct(addproduct);
					return RedirectToAction("Products");
				}
				else
				{
					// If model state is invalid, repopulate the dropdown before returning the view
					PopulateTypeDropdown();
					return View(product);
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		[HttpGet]
		public async Task<IActionResult> Delete(Guid id)
		{
			var product=_productService.GetProductById(id);
			if (product == null)
			{
				return NotFound();
			}

			var deletedRecords = new DeletedRecord
			{
				ModuleType ="Product",
				ModuleId=product.Id,
				DeletedAt = DateTime.Now,
				DeletedBy=User.Identity.Name

			};
			_deletedRecord.AddDeletedRecord(deletedRecords);
			_productService.DeleteProduct(id);
			return RedirectToAction(nameof(Products));
		}
		private void PopulateTypeDropdown()
		{
			var productType = _producttypeService.GetAllProducttype();
			ViewBag.Roles = productType.Select(role => new SelectListItem
			{
				Value = role.Id.ToString(),
				Text = role.Name
			}).ToList();
		}
	}
}
