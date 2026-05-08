using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products.Packages
{
    public class ProductPickUpLocationRepository(ApplicationDbContext context) : BaseRepository<ProductPickUpLocation>(context), IProductPickUpLocationRepository
    {
        public async Task<ProductPickUpLocation> GetProductPickUpLocationAsync(int productId, int pickUpLocationId)
        {
            return await _context.ProductPickUpLocations
                .Include(ppl => ppl.Product)
                .Include(ppl => ppl.PickUpLocation)
                .FirstOrDefaultAsync(ppl => ppl.ProductId == productId && ppl.PickUpLocationId == pickUpLocationId);
        }

        public async Task<List<ProductPickUpLocation>> GetAllProductPickUpLocationsAsync()
        {
            return await _context.ProductPickUpLocations
                .Include(ppl => ppl.Product)
                .Include(ppl => ppl.PickUpLocation)
                .ToListAsync();
        }

        public async Task<List<int>> GetPickUpLocationIdsByProductIdAsync(int productId)
        {
            return await _context.ProductPickUpLocations
                .Where(ppl => ppl.ProductId == productId)
                .Select(ppl => ppl.PickUpLocationId)
                .ToListAsync();
        }

        public async Task<List<int>> GetProductIdsByPickUpLocationIdAsync(int pickUpLocationId)
        {
            return await _context.ProductPickUpLocations
                .Where(ppl => ppl.PickUpLocationId == pickUpLocationId)
                .Select(ppl => ppl.ProductId)
                .ToListAsync();
        }

        public async Task CreateProductPickUpLocationAsync(ProductPickUpLocation productPickUpLocation)
        {
            _context.ProductPickUpLocations.Add(productPickUpLocation);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductPickUpLocationAsync(int productId, int pickUpLocationId)
        {
            var productPickUpLocation = await GetProductPickUpLocationAsync(productId, pickUpLocationId);

            if (productPickUpLocation != null)
            {
                _context.ProductPickUpLocations.Remove(productPickUpLocation);
                await _context.SaveChangesAsync();
            }
        }
    }
}
