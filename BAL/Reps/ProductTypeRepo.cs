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
	public class ProductTypeRepo : IProductType
	{
		private MRContext _context;
		public ProductTypeRepo(MRContext context) 
		{
			_context = context;
		}

		public bool AddProductType(ProductType producttype)
		{
			try
			{
				_context.ProductTypes.Add(producttype);
				_context.SaveChanges();
				return true;
			}
			catch (Exception)
			{

				throw;
			}
		}

		public void DeleteProductType(Guid id)
		{
			var producttype = _context.ProductTypes.FirstOrDefault(x => x.Id == id);
			if (producttype != null)
			{
				_context.ProductTypes.Remove(producttype);
				_context.SaveChanges();
			}
		}

		public IEnumerable<ProductType> GetAllProducttype()
		{
			return _context.ProductTypes.ToList();
		}

		public ProductType GetProductTypeById(Guid id)
		{
			var productType = _context.ProductTypes.FirstOrDefault(x => x.Id == id);
			if (productType == null)
			{
				// Handle the case when the product type is not found
				// For example, you can return null or throw a different exception
				throw new InvalidOperationException("Product type not found");
			}
			return productType;
		}


		public void UpdateProductType(ProductType producttype)
		{
			try
			{
				var ExistProductType = _context.ProductTypes.FirstOrDefault(x => x.Id == producttype.Id);
				if (ExistProductType != null)
				{
					ExistProductType.Name = producttype.Name;
					ExistProductType.IsActive = producttype.IsActive;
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
