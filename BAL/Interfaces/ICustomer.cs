using DAL.Enities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
    public interface ICustomer
    {
        public bool AddCustomer(Customer customer);
        void UpdateCustomer(Customer customer);
        void DeleteCustomer(Guid id);
        IEnumerable<Customer> GetAllCustomer();
        Customer GetCustomerById(Guid id);
       

	}
}
