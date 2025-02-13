using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
    public interface IPurchaseReport
    {
        List<PurchaseReport> GetPurchaseReports();
        public bool Addpurchases(PurchaseReport purchase);

        public IEnumerable<PurchaseReport> GetPurchaseByDateRange(DateTime startDate, DateTime endDate);
    }
}
