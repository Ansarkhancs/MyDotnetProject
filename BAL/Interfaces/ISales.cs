using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
    public interface ISales
    {
        public bool AddSale(SalesMain salesmain);
        void DeleteSale(Guid id);
        IEnumerable<SalesMain> GetAllSales();
        SalesMain GetSaleById(Guid id);
        bool UpdateSale(SalesMain sale);
        public string GetNewSaleNUmber();
    }
}
