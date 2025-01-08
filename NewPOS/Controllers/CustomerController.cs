using Dapper;
using Microsoft.AspNetCore.Mvc;
using NewPOS.Models;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NewPOS.Controllers
{
    public class CustomerController: Controller
    {
        private readonly ConnectionContext _connectionContext;
        public CustomerController(ConnectionContext connectionContext) { 
        _connectionContext = connectionContext;
        }

        public ActionResult List() 
        {

            try
            {
                var listdata = new List<Customer>();
                using (var connection = _connectionContext.CreateConnection())
                {
                    var data=  connection.Query<Customer>("sp_LoadActiveCustomer", commandType: CommandType.StoredProcedure);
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
            return View();
        }
        [HttpPost]
        public ActionResult Add(Customer customer) {

            try
            {


                using (var connection = _connectionContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("Name", customer.Name, DbType.String);
                    parameters.Add("Status",1, DbType.Boolean);
                    parameters.Add("Phone", customer.Phone, DbType.String);
                    parameters.Add("Email", customer.Email, DbType.String);
                    parameters.Add("Address", customer.Address, DbType.String);

                      connection.Execute("AddCustomer", parameters, commandType: CommandType.StoredProcedure);
                }


                return RedirectToAction("List");

            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public ActionResult Edit(int id)
        {

            try
            {
                using (var connection = _connectionContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("Id", id, DbType.Int32);

                   var data=   connection.QuerySingleOrDefault<Customer>("sp_GetCustomerById", parameters, commandType: CommandType.StoredProcedure);
                    return View(data);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Couldn't retrieve product: {ex.Message}");
            }

        }
        [HttpPost]
        public ActionResult Edit(Customer customer) {


            try
            {


                using (var connection = _connectionContext.CreateConnection())
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("Id", customer.Id, DbType.Int32);
                    parameters.Add("Name", customer.Name, DbType.String);
                    parameters.Add("Status", 1, DbType.Boolean);
                    parameters.Add("Phone", customer.Phone, DbType.String);
                    parameters.Add("Email", customer.Email, DbType.String);
                    parameters.Add("Address", customer.Address, DbType.String);

                    connection.Execute("sp_UpdateCustomer", parameters, commandType: CommandType.StoredProcedure);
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
       
                    connection.Execute("sp_DeleteCustomer", parameters, commandType: CommandType.StoredProcedure);
                }


                return RedirectToAction("List");

            }
            catch (Exception ex)
            {

                throw;
            }

        }
    }
}
