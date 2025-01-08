using Dapper;
using Microsoft.AspNetCore.Connections;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NewPOS.Models;
using System.Data;

namespace NewPOS.Controllers
{
    public class ProductController : Controller
    {


        private readonly ConnectionContext _connectionContext;
        public ProductController(ConnectionContext connectionContext)
        {
            _connectionContext = connectionContext;
        }
        // GET: ProductController
        public ActionResult List()
        {

            try
            {
                var listdata = new List<Products>();
                using (var connection = _connectionContext.CreateConnection())
                {
                    var data = connection.Query<Products>("sp_GetProducts", commandType: CommandType.StoredProcedure);
                    foreach (var item in data)
                    {
                        listdata.Add(item);

                    }
                }

                return View(listdata);

            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public ActionResult Add()
        {

            var categories = GetCategories();
            var model = new Products();
            model.Categories = categories;
            return View(model);  
        }


        [HttpPost]
        public ActionResult Add(Products customer)
        {

            try
            {


                using (var connection = _connectionContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("Name", customer.Name, DbType.String);
                    parameters.Add("Status", 1, DbType.Boolean);
                    parameters.Add("SalePrice", customer.SalePrice, DbType.String);
                    parameters.Add("PurchasePrice", customer.PurchasePrice, DbType.String);
                    parameters.Add("CategoryId", customer.CategoryId, DbType.String);

                    connection.Execute("sp_AddProduct", parameters, commandType: CommandType.StoredProcedure);
                }


                return RedirectToAction("List");

            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public IActionResult Edit(int id)
        {

            try
            {
                using (var connection = _connectionContext.CreateConnection())
                {
                    var categories = GetCategories();

                    var parameters = new DynamicParameters();
                    parameters.Add("Id", id, DbType.Int32);

                    var data = connection.QuerySingleOrDefault<Products>("sp_GetProductById", parameters, commandType: CommandType.StoredProcedure);
                  data.Categories = categories;
                    return View(data);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Couldn't retrieve product: {ex.Message}");
            }
        }


        [HttpPost]
        public ActionResult Edit(Products customer)
        {

            try
            {


                using (var connection = _connectionContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("Name", customer.Name, DbType.String);
                    parameters.Add("Status", 1, DbType.Boolean);
                    parameters.Add("SalePrice", customer.SalePrice, DbType.String);
                    parameters.Add("PurchasePrice", customer.PurchasePrice, DbType.String);
                    parameters.Add("CategoryId", customer.CategoryId, DbType.String);
                    parameters.Add("Id", customer.Id, DbType.Int32);

                    connection.Execute("sp_UpdateProduct", parameters, commandType: CommandType.StoredProcedure);
                }


                return RedirectToAction("List");

            }
            catch (Exception ex)
            {

                throw;
            }

        }
        [HttpPost]
        public ActionResult Delete(int Id)
        {

            try
            {


                using (var connection = _connectionContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("Id", Id, DbType.Int32);

                    connection.Execute("sp_DeleteProduct", parameters, commandType: CommandType.StoredProcedure);
                }


                return RedirectToAction("List");

            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public List<Category> GetCategories() {
            try
            {
                var listdata = new List<Category>();
                using (var connection = _connectionContext.CreateConnection())
                {
                    var data = connection.Query<Category>("sp_GetCategory", commandType: CommandType.StoredProcedure);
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
