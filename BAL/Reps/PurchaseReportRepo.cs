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
    public class PurchaseReportRepo:IPurchaseReport
    {
        private readonly MRContext _context;

        public PurchaseReportRepo(MRContext context)
        {
            _context = context;
        }
        public List<PurchaseReport> GetPurchaseReports()
        {
            return _context.PurchaseReports.ToList();
        }
        public bool Addpurchases(PurchaseReport purchase)
        {
           _context.PurchaseReports.Add(purchase);
            _context.SaveChanges();
            return true;
        }
        public IEnumerable<PurchaseReport> GetPurchaseByDateRange(DateTime startDate, DateTime endDate)
        {
            return _context.PurchaseReports.Where(p=>p.Date>=startDate && p.Date<=endDate).ToList();
        }
    }
}
