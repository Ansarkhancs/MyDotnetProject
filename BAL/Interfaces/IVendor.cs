using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
	public interface IVendor
	{
		public bool AddVendor(Vendor vendor);
		void UpdateVendor(Vendor vendor);
		void DeleteVendor(Guid id);
		IEnumerable<Vendor> GetAllVendor();
		Vendor GetVendorById(Guid id);
	}
}
