using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
    public interface ICustomerKata
    {
        public bool AddCustomerKata(CustomerKata Kata);
        void UpdateCustomerKata(CustomerKata kata);

        void DeleteCustomerKata(Guid Id);

        IEnumerable<CustomerKata> GetAllCustomerKatas();

        CustomerKata GetCustomerKataById(Guid Id);
        
    }
}
