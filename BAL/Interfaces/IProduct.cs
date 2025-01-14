using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
	public interface IProduct
	{
		public bool AddProduct(Product product);
		void UpdateProduct(Product product);
		void DeleteProduct(Guid id);
		IEnumerable<Product> GetAllProduct();
		Product GetProductById(Guid id);
	}
}
