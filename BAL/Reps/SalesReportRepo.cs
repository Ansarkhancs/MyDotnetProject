using BAL.Interfaces;
using DAL;
using DAL.Enities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reps
{
	public class SalesReportRepo : ISalesReport
	{
		private readonly MRContext _context;

        public SalesReportRepo(MRContext context)
        {
            _context = context;
        }
        public List<SalesReport> GetSalesReports()
		{
		    return _context.SalesReport.ToList();
		}

		public bool AddSales(SalesReport sale)
		{
			_context.SalesReport.Add(sale);
			_context.SaveChanges();
			return true;
		}

		public IEnumerable<SalesReport> GetSalesByDateRange(DateTime startDate, DateTime endDate)
		{
			// Filtering based on 'Date' property (which exists in the database)
			return _context.SalesReport
						   .Where(s => s.Date >= startDate && s.Date <= endDate)
						   .ToList();
		}



	}
}
