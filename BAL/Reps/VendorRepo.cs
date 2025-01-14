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
	public class VendorRepo : IVendor
	{
		private readonly MRContext _context;
		public VendorRepo(MRContext context)
		{
			_context = context;
		}
		public bool AddVendor(Vendor vendor)
		{
			try
			{
				_context.Vendors.Add(vendor);
				_context.SaveChanges();
				return true;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void DeleteVendor(Guid id)
		{
			try
			{
				var vendor = _context.Vendors.FirstOrDefault(x => x.Id == id);
				if (vendor != null)
				{
					_context.Vendors.Remove(vendor);
					_context.SaveChanges();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		public IEnumerable<Vendor> GetAllVendor()
		{
			var vendor = _context.Vendors.ToList();
			return vendor;
		}

		public Vendor GetVendorById(Guid id)
		{
			try
			{
				var vendorById = _context.Vendors.FirstOrDefault(u => u.Id == id);
				if (vendorById == null)
				{
					throw new InvalidOperationException("vendor not found");
				}
				return vendorById;
			}
			catch (Exception)
			{

				throw;
			}
		}

		public void UpdateVendor(Vendor vendor)
		{
			try
			{
				var existingvendor = _context.Vendors.FirstOrDefault(u => u.Id == vendor.Id);
				if (existingvendor != null)
				{
					existingvendor.Name = vendor.Name;
					existingvendor.Location = vendor.Location;
					existingvendor.Status = vendor.Status;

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
