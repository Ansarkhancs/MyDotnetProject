using BAL.Interfaces;
using DAL.Enities;
using Microsoft.AspNetCore.Mvc;
using MRPharma.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MRPharma.Controllers
{
    public class CustomerKataController : Controller
    {
        private ICustomerKata _customerKata; 
        public CustomerKataController(ICustomerKata customerKata)
        {
            _customerKata= customerKata;
        }
        public IActionResult List()
        {
            var listModel = new List<CustomerKataModel>();
            var data=_customerKata.GetAllCustomerKatas();
            foreach (var item in data)
            {
                var model=new CustomerKataModel();
                model.OrderDate = item.OrderDate;
                model.CustomerId = item.CustomerId;
                model.OrderAmount = item.OrderAmount;
                model.RemaningAmount = item.RemaningAmount;
                model.ID=item.Id;
                listModel.Add(model);
            }
            return View(listModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Create(CustomerKataModel katas)
        {
            if (ModelState.IsValid)
            {
                var customerKatas = new CustomerKata();
                customerKatas.Id=Guid.NewGuid();
                customerKatas.CustomerId= Guid.NewGuid();
                customerKatas.OrderDate= DateTime.Now;
                customerKatas.OrderAmount=katas.OrderAmount;
                customerKatas.RemaningAmount=katas.RemaningAmount;

                var cus_kata = _customerKata.AddCustomerKata(customerKatas);
            
            }
            return View(katas);
        }
        [HttpGet]
        public IActionResult Delete(Guid Id)
        {
            _customerKata.DeleteCustomerKata(Id);
            return RedirectToAction("Create");
        }

        [HttpGet]
        public IActionResult Edit(Guid ID)
        {
            try
            {
              
                var kata = _customerKata.GetCustomerKataById(ID);

                
                if (kata == null)
                {
                    return NotFound();
                }

                
                var customerkataModel = new CustomerKataModel
                {
                    ID = kata.Id,
                    OrderDate = DateTime.Now, 
                    OrderAmount = kata.OrderAmount,
                    RemaningAmount = kata.RemaningAmount 
                };

                return View(customerkataModel);
            }
            catch (Exception)
            {
                
                throw; 
            }
        }

        [HttpPost]
        public IActionResult Edit(Guid Id, CustomerKataModel kata)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var updatecustomerkata = new CustomerKata
                    {
                        Id = kata.ID,
                        OrderDate = DateTime.Now,
                        OrderAmount = kata.OrderAmount,
                        RemaningAmount = kata.RemaningAmount
                    };
                    _customerKata.UpdateCustomerKata(updatecustomerkata);
                    return RedirectToAction("Create");
                }
                return View(kata);

            }
            catch
            {
                throw;
            }
            
        }

    }
}
