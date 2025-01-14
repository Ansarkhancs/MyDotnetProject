using BAL.Interfaces;
using DAL.Enities;
using Microsoft.AspNetCore.Mvc;
using MRPharma.Models;

namespace MRPharma.Controllers
{
    public class ProductQuantityController : Controller
    {
        private readonly IProductQuantity _productQuantity;
        private readonly IProduct _productService;
        public ProductQuantityController(IProductQuantity productQuantity, IProduct product)
        {
            _productQuantity = productQuantity;
			_productService = product;
        }
        public ActionResult ProductQuantity()
        {
            try
            {
                var productQuantity = _productQuantity.GetAllQuantity()
                    .Select(pt => new ProductQuantityModel
                    {
                        Id = pt.Id,
                        Quantity = pt.Quantity,
                        Price = pt.Price,
                        ProductId = pt.ProductId,
						ProductName = _productService.GetProductById(pt.ProductId)?.Name
					});
                return View(productQuantity);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
