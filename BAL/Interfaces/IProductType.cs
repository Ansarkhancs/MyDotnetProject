using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
	public interface IProductType
	{
		public bool AddProductType(ProductType producttype);
		void UpdateProductType(ProductType producttype);
		void DeleteProductType(Guid id);
		IEnumerable<ProductType> GetAllProducttype();
		ProductType GetProductTypeById(Guid id);
	
	}
}
