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
	public class ProductRepo : IProduct
	{
		private readonly MRContext _context;
		public ProductRepo(MRContext context)
		{
			_context = context;
		}

		public bool AddProduct(Product product)
		{
			try
			{
				_context.Products.Add(product);
				_context.SaveChanges();
				return true;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void DeleteProduct(Guid id)
		{
			try
			{
				var product = _context.Products.FirstOrDefault(x => x.Id == id);
				if (product != null)
				{
					_context.Products.Remove(product);
					_context.SaveChanges();
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		public IEnumerable<Product> GetAllProduct()
		{
			return _context.Products.ToList();
		}

		public Product GetProductById(Guid id)
		{
			try
			{
				var productById = _context.Products.FirstOrDefault(u => u.Id == id);
				if (productById == null)
				{
					throw new InvalidOperationException("product not found");
				}
				return productById;
			}
			catch (Exception)
			{

				throw;
			}
		
		}

		public void UpdateProduct(Product product)
		{
			try
			{
				var existingproduct = _context.Products.FirstOrDefault(u => u.Id == product.Id);
				if (existingproduct != null)
				{
					existingproduct.Name = product.Name;
					existingproduct.Description = product.Description;
					existingproduct.Company = product.Company;
					existingproduct.TypeId = product.TypeId;
					existingproduct.Status = product.Status;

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
