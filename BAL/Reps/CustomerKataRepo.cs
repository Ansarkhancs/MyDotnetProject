using BAL.Interfaces;
using DAL;
using DAL.Enities;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reps
{
    public class CustomerKataRepo: ICustomerKata
    {
        private readonly MRContext _context;
        public CustomerKataRepo(MRContext context)
        {
            _context = context;
        }

        public bool AddCustomerKata(CustomerKata Kata)
        {
            try

            {
                _context.CustomerKatas.Add(Kata);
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
                if(Kata != null)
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

        public CustomerKata GetCustomerKataById(Guid Id)
        {
            throw new NotImplementedException();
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
