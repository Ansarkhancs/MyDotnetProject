using BAL.Interfaces;
using DAL.Enities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MRPharma.Models;

namespace MRPharma.Controllers
{
    [Authorize]
    public class CustomerController : Controller
    {
        private readonly ICustomer _customer;
        private readonly IDeletedRecord _deletedRecords;
        public CustomerController(ICustomer customer, IDeletedRecord deletedRecords)
        {
            _customer = customer;
            _deletedRecords = deletedRecords;
        }
        [HttpGet]
        public ActionResult Customers()
        {
            try
            {
                var customer = _customer.GetAllCustomer()
                    .Select(pt => new CustomerModel
                    {
                        Id = pt.Id,
                        Name = pt.Name,
                        Email = pt.Email,
                        Address = pt.Address,
                        PhoneNo = pt.PhoneNo,
                    });
                return View(customer);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(CustomerModel customer)
        {
            if (ModelState.IsValid)
            {
                var addcustomer = new Customer
                {
                    Name = customer.Name,
                    Email = customer.Email,
                    Address = customer.Address,
                    PhoneNo = customer.PhoneNo,
                };
                _customer.AddCustomer(addcustomer);
                TempData["SuccessMessage"] = "Customer has been added successfully!";
                return RedirectToAction("Customers");
            }
            return View(customer);
        }

        public ActionResult Edit(Guid id)
        {
            var customer = _customer.GetCustomerById(id);
            if (customer == null)
            {
                return NotFound();
            }

            var customerModel = new CustomerModel
            {
                Id = customer.Id,
                Name = customer.Name,
                Address = customer.Address,
                PhoneNo = customer.PhoneNo,
                Email = customer.Email,
            };
            return View(customerModel);
        }

        [HttpPost]
        public ActionResult Edit(Guid id, CustomerModel customer)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var updateCustomer = new Customer
                    {
                        Id = customer.Id,
                        Name = customer.Name,
                        Address = customer.Address,
                        PhoneNo = customer.PhoneNo,
                        Email = customer.Email
                    };
                    _customer.UpdateCustomer(updateCustomer);
                    TempData["SuccessMessage"] = "Customer has been Updated successfully!";
                    return RedirectToAction("Customers");
                }
                return View(customer);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public IActionResult Delete(Guid id)
        {
            var customer = _customer.GetCustomerById(id);
            if (customer == null)
            {
                return NotFound();
            }

            var deleteRecords = new DeletedRecord
            {
                ModuleType = "Customer",
                ModuleId = customer.Id,
                DeletedBy = User.Identity.Name,
                DeletedAt = DateTime.Now,
            };

            _deletedRecords.AddDeletedRecord(deleteRecords);
            _customer.DeleteCustomer(id);
            return RedirectToAction(nameof(Customers));
        }
    }
}
