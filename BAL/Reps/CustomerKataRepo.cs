using BAL.Interfaces;
using DAL;
using DAL.Enities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reps
{
    public class CustomerKataRepo: ICustomerKata   // CustomerKataRepo is our class name, which inherit from ICustomerKata interface, where we define our methods and here we give that methods a body.
    {
        private readonly MRContext _context;
        public CustomerKataRepo(MRContext context)  // this is constructor of our CustomerKataRepo class, which take a parameter of MRContext which is our DbContext class.
        {
            _context = context;
        }

        public bool AddCustomerKata(CustomerKata Kata)   // CustomerKata is Model Or entity.
        {
            try

            {
                _context.CustomerKatas.Add(Kata);  // _context represent Dbcontext and CustomerKatas is table in it. 
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteCustomerKata(Guid Id)
        {
            try
            {
                var kata=_context.CustomerKatas.FirstOrDefault(k => k.Id == Id);
                if (kata != null)
                {
                    _context.CustomerKatas.Remove(kata);
                    _context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }

        }
        public IEnumerable<CustomerKata> GetAllCustomerKatas()
        {
            try
            {
                return _context.CustomerKatas.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public CustomerKata GetCustomerKata(Guid Id)
        {
            try
            {
               var Kata= _context.CustomerKatas.FirstOrDefault(k=>k.Id==Id);
                if(Kata == null)
                {
                    throw new InvalidOperationException("Kata Not Found");
                }
                return Kata;
            }
            catch(Exception)
            {
                throw;
            }
        }
      
		public List<CustomerKata> GetCustomerKataByCustomer(Guid Id)
		{
			try
			{
				var kata = _context.CustomerKatas.Where(k => k.CustomerId == Id).ToList();
                if (kata == null)
                {
                    throw new InvalidOperationException("Kata Not Found");
				}
				return kata; 
			}
			catch (Exception)
			{
				throw;
			}
		}

		public CustomerKata GetCustomerKataById(Guid Id)
		{
			try
			{
				var kata = _context.CustomerKatas.Where(k => k.Id == Id).FirstOrDefault();
				if (kata == null)
				{
					throw new InvalidOperationException("Kata Not Found");
				}
				return kata; // If not found, this will be null (no need for exception)
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void UpdateCustomerKata (CustomerKata kata)
        {
            try
            {
              var existingKata= _context.CustomerKatas.FirstOrDefault(k=>k.Id == kata.Id);
              if(existingKata != null)
                {
                    existingKata.Id= kata.Id;
                    existingKata.OrderDate= DateTime.Now;
                    existingKata.CustomerId= kata.CustomerId;
                    existingKata.OrderAmount= kata.OrderAmount;
                    existingKata.RemaningAmount= kata.RemaningAmount;

                    _context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw ;
            }
            
        }
    }
}
