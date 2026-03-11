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
        public bool AddCustomer(Customer customer);  // the bool return is use here because it return either true or false. like the customer is added successfully or not.
        void UpdateCustomer(Customer customer);   // Void return type is used for returning nothing, like dn't need anything in return.
        void DeleteCustomer(Guid id);       
        IEnumerable<Customer> GetAllCustomer();  // IEnumerable is an interface that allows you to access and iterate through the elements of a collection.
        Customer GetCustomerById(Guid id);  // Customer return type is used for returning one Customer on the basis of Id.
       

	}
}
