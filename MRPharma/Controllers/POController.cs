using BAL.Interfaces;
using BAL.Reps;
using DAL.Enities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MRPharma.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MRPharma.Controllers
{
    [Authorize]
    public class POController : Controller
    {
        private readonly IPO _poService;
        private readonly IVendor _vendorService;
        private readonly IProduct _productService;
        private readonly IProductQuantity _quantityService;
        private readonly IDeletedRecord _deletedRecords;
        private readonly IPurchaseReport _purchaseReport;

        public POController(IPO poService, IVendor vendorService, IProduct productService, IProductQuantity quantityService,IDeletedRecord deletedRecord,IPurchaseReport purchaseReport)
        {
            _poService = poService;
            _vendorService = vendorService;
            _productService = productService;
            _quantityService = quantityService;
            _deletedRecords = deletedRecord;
            _purchaseReport = purchaseReport;
        }

        public IActionResult POs()
        {
            try
            {
                var POListModel = new List<POMainModel>();
                var pos = _poService.GetAllPO();
                if (pos != null)
                {
                    foreach (var po in pos)
                    {
                        var vendorName = _vendorService.GetVendorById(po.VendorId)?.Name;
                        var model = new POMainModel()
                        {
                            PONumber = po.PONumber,
                            PODate = po.PODate,
                            RoleName = vendorName,
                            Id = po.Id,
                            Note = po.Note,
                            TotalPOPrice = po.TotalPOPrice,
                            PODetails = po.PODetails,
                        };
                        POListModel.Add(model);
                    }
                }
                return View(POListModel);
            }
            catch (Exception)
            {
                throw; 
            }
        }

        public ActionResult Create()
        {
            POMainModel model = new POMainModel();
            model.PODetails.Add(new PODetail() { Id = Guid.NewGuid() });

            var products = _productService.GetAllProduct();
            ViewBag.Product = products.Select(product => new SelectListItem
            {
                Value = product.Id.ToString(),
                Text = product.Name
            }).ToList();

            var vendors = _vendorService.GetAllVendor();
            ViewBag.Vendor = vendors.Select(vendor => new SelectListItem
            {
                Value = vendor.Id.ToString(),
                Text = vendor.Name
            }).ToList();

            model.PONumber = _poService.GetNewPONUmber();

            return View(model);
        }

        //[HttpPost]
        //public ActionResult Create(POMainModel poModel)
        //{
        //    try
        //    {
        //        var poEntity = new POMain
        //        {
        //            PONumber = poModel.PONumber,
        //            VendorId = poModel.VendorId,
        //            PODate = poModel.PODate,
        //            TotalPOPrice = poModel.TotalPOPrice,
        //            Note = poModel.Note,
        //            PODetails = poModel.PODetails,
        //            ProductInventories = poModel.ProductInventories,
        //        };

        //        _poService.AddPO(poEntity);

        //        _productInventoryService.UpdateProductInventoryOnPOAddition(poEntity);

        //        return RedirectToAction("POs");

        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        [HttpPost]
        public async Task<ActionResult> Create(POMainModel poModel)
        {
            try
            {
                var poEntity = new POMain
                {
                    PONumber = poModel.PONumber,
                    VendorId = poModel.VendorId,
                    PODate = poModel.PODate,
                    TotalPOPrice = poModel.TotalPOPrice,
                    Note = poModel.Note,
                    PODetails = poModel.PODetails,
                };



                // Update product inventory
                foreach (var detail in poModel.PODetails)
                {
                    await _quantityService.AddOrUpdateInventory(detail.ProductId, int.Parse(detail.Quantity), decimal.Parse(detail.PurchasePrice));
                }

                var vendor = _vendorService.GetVendorById(poModel.VendorId);
                var vendorName = vendor != null ? vendor.Name : "Unknown vendor";


                var purchase = new PurchaseReport
                {
                    Date = poModel.PODate,
                    Vendor = vendorName,
                    Product = poModel.PONumber.ToString(),
                    price = (int)Math.Floor(decimal.Parse(poModel.TotalPOPrice)),
                };

                _purchaseReport.Addpurchases(purchase);
                _poService.AddPO(poEntity);
                TempData["SuccessMessage"] = "PO has been added successfully!";
                return RedirectToAction("POs");
            }
            catch (Exception)
            {
                throw;
            }
        }



        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            try
            {
                var po = _poService.GetPOById(id);
                if (po == null)
                {
                    return NotFound();
                }


                var model = new POMainModel
                {
                    Id = po.Id,
                    PONumber = po.PONumber,
                    PODate = po.PODate,
                    VendorId = po.VendorId,
                    Note = po.Note,
                    TotalPOPrice = po.TotalPOPrice,
                    PODetails = po.PODetails,
                    Products = (List<Product>)_productService.GetAllProduct(),
                };

                var products = _productService.GetAllProduct();
                ViewBag.Product = products.Select(product => new SelectListItem
                {
                    Value = product.Id.ToString(),
                    Text = product.Name
                }).ToList();

                var vendors = _vendorService.GetAllVendor();
                ViewBag.Vendor = vendors.Select(vendor => new SelectListItem
                {
                    Value = vendor.Id.ToString(),
                    Text = vendor.Name
                }).ToList();

                return View(model);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public IActionResult Edit(POMainModel poModel)
        {
            try
            {
                var poEntity = new POMain
                {
                    Id = poModel.Id,
                    PONumber = poModel.PONumber,
                    VendorId = poModel.VendorId,
                    PODate = poModel.PODate,
                    TotalPOPrice = poModel.TotalPOPrice,
                    Note = poModel.Note,
                    PODetails = poModel.PODetails
                };

                _poService.UpdatePO(poEntity);

                return RedirectToAction("POs");
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        { 
            var purchase=_poService.GetPOById(id);
            if (purchase == null)
            {
                return NotFound();
            }

            var deletedrecords = new DeletedRecord
            {
                ModuleType="PO",
                ModuleId=purchase.Id,
                DeletedAt=DateTime.Now,
                DeletedBy=User.Identity.Name
            };
            _deletedRecords.AddDeletedRecord(deletedrecords);
            _poService.DeletePo(id);
            return RedirectToAction(nameof(POs));
        }

        public IActionResult Details(Guid id)
        {
            var po = _poService.GetPOById(id);
            if (po == null)
            {
                return NotFound();
            }

            var model = new POMainModel
            {
                Id = po.Id,
                PONumber = po.PONumber,
                PODate = po.PODate,
                VendorId = po.VendorId,
                Note = po.Note,
                TotalPOPrice = po.TotalPOPrice,
                PODetails = po.PODetails
            };

            
            model.Products = _productService.GetAllProduct().ToList();  

            return View(model);
        }


    }
}
