using BAL.Interfaces;
using DAL;
using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reps
{
    public class CustomerRepo : ICustomer
    {
        private readonly MRContext _context;
        public CustomerRepo(MRContext context)
        {
            _context = context;
        }
        public bool AddCustomer(Customer customer)
        {
            try
            {
                _context.Customers.Add(customer);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteCustomer(Guid id)
        {
            try
            {
                var customer = _context.Customers.FirstOrDefault(x => x.Id == id);
                if (customer != null)
                {
                    _context.Customers.Remove(customer);
                    _context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<Customer> GetAllCustomer()
        {
            return _context.Customers.ToList();
        }

        public Customer GetCustomerById(Guid id)
        {
            try
            {
                var customerById = _context.Customers.FirstOrDefault(u => u.Id == id);
                if (customerById == null)
                {
                    throw new InvalidOperationException("customer not found");
                }
                return customerById;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public void UpdateCustomer(Customer customer)
        {
            try
            {
                var existingcustomer = _context.Customers.FirstOrDefault(u => u.Id == customer.Id);
                if (existingcustomer != null)
                {
                    existingcustomer.Name = customer.Name;
                    existingcustomer.Address = customer.Address;
                    existingcustomer.Email = customer.Email;
                    existingcustomer.PhoneNo = customer.PhoneNo;

                    _context.SaveChanges();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
