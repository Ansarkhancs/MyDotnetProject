using Microsoft.AspNetCore.Mvc;

namespace NewPOS.Controllers
{
    public class PurchaseController : Controller
    {
        public IActionResult List()
        {
            return View();
        }
    }
}
