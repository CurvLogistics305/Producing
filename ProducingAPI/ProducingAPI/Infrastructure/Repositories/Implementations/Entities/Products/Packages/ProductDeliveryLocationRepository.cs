using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products.Packages
{
    public class ProductDeliveryLocationRepository(ApplicationDbContext context) : BaseRepository<ProductDeliveryLocation>(context), IProductDeliveryLocationRepository
    {
        public async Task<ProductDeliveryLocation> GetProductDeliveryLocationAsync(int productId, int deliveryLocationId)
        {
            return await _context.ProductDeliveryLocations
                .Include(pdl => pdl.Product)
                .Include(pdl => pdl.DeliveryLocation)
                .FirstOrDefaultAsync(pdl => pdl.ProductId == productId && pdl.DeliveryLocationId == deliveryLocationId);
        }

        public async Task<List<ProductDeliveryLocation>> GetProductsByDeliveryLocationIdAsync(int deliveryLocationId)
        {
            return await _context.ProductDeliveryLocations
                .Include(pdl => pdl.Product)
                .Where(pdl => pdl.DeliveryLocationId == deliveryLocationId)
                .ToListAsync();
        }

        public async Task<List<ProductDeliveryLocation>> GetDeliveryLocationsByProductIdAsync(int productId)
        {
            return await _context.ProductDeliveryLocations
                .Include(pdl => pdl.DeliveryLocation)
                .Where(pdl => pdl.ProductId == productId)
                .ToListAsync();
        }

        public async Task DeleteProductDeliveryLocationAsync(int productId, int deliveryLocationId)
        {
            var productDeliveryLocation = await GetProductDeliveryLocationAsync(productId, deliveryLocationId);
            if (productDeliveryLocation != null)
            {
                _context.ProductDeliveryLocations.Remove(productDeliveryLocation);
                await _context.SaveChangesAsync();
            }
        }
    }
}
