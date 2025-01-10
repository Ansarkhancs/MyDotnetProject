using Dapper;
using Microsoft.AspNetCore.Mvc;
using NewPOS.Models;
using System.Data;

namespace NewPOS.Controllers
{
    public class PurchaseController : Controller
    {

        private readonly ConnectionContext _connectionContext;
        public PurchaseController(ConnectionContext connectionContext)
        {
            _connectionContext = connectionContext;
        }
        public IActionResult List()
        {
            var list = new List<PurchaseMain>();
            try
            {
                using (var connection = _connectionContext.CreateConnection())
                {
                    var data = connection.Query<PurchaseMain>("sp_GetPurchaseMain", commandType: CommandType.StoredProcedure);
                    foreach (var item in data)
                    {
                        list.Add(item);

                    }
                }

                return View(list);

            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public IActionResult Add()
        {
            var purchaseMain = new PurchaseMain();
            purchaseMain.suppliers = GetSupplier();

            return View(purchaseMain);
        }

        public List<Supplier> GetSupplier()
        {
            try
            {
                var listdata = new List<Supplier>();
                using (var connection = _connectionContext.CreateConnection())
                {
                    var data = connection.Query<Supplier>("sp_GetSupplier", commandType: CommandType.StoredProcedure);
                    foreach (var item in data)
                    {
                        listdata.Add(item);

                    }
                }
                return listdata;

            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
