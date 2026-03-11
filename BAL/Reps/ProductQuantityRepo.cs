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
    public class ProductQuantityRepo : IProductQuantity
    {
        private readonly MRContext _context;
        public ProductQuantityRepo(MRContext context)
        {
            _context = context;
        }

        public async Task AddOrUpdateInventory(Guid productId, int quantity, decimal price)
        {
            var existingInventory = await _context.ProductQuantity.FirstOrDefaultAsync(pi => pi.ProductId == productId);

            if (existingInventory == null)
            {
                _context.ProductQuantity.Add(new ProductQuantity
                {
                    ProductId = productId,
                    Quantity = quantity,
                    Price = price
                });
            }
            else
            {
                existingInventory.Quantity += quantity;
                existingInventory.Price = price; // Update price if necessary
            }

            await _context.SaveChangesAsync();
        }


        public async Task<bool> UpdateInventoryOnSale(Guid productId, int quantitySold)
        {
            var inventory = await _context.ProductQuantity.FirstOrDefaultAsync(pi => pi.ProductId == productId);

            if (inventory == null || inventory.Quantity < quantitySold)
            {
                return false; 
            }

            inventory.Quantity -= quantitySold;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<int> GetAvailableQuantity(Guid productId)
        {

            // "Look in the ProductQuantity table for the first record where the ProductId equals the given productId.
            // If found, store it in inventory; if not found, store null."

            var inventory = await _context.ProductQuantity.FirstOrDefaultAsync(pi => pi.ProductId == productId);
            return inventory?.Quantity ?? 0;
        }

        public IEnumerable<ProductQuantity> GetAllQuantity()
        {
            return _context.ProductQuantity.ToList();
        }


    }

}
