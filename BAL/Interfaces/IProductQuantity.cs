using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
    public interface IProductQuantity
    {
        Task AddOrUpdateInventory(Guid productId, int quantity, decimal price);
        Task<int> GetAvailableQuantity(Guid productId);
        Task<bool> UpdateInventoryOnSale(Guid productId, int quantitySold);
        IEnumerable<ProductQuantity> GetAllQuantity();
    }
}
