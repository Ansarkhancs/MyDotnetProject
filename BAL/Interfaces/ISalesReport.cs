using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
	public interface ISalesReport
	{
		List<SalesReport> GetSalesReports();
		public bool AddSales(SalesReport sale);

		public IEnumerable<SalesReport> GetSalesByDateRange(DateTime startDate, DateTime endDate);
	}
}
