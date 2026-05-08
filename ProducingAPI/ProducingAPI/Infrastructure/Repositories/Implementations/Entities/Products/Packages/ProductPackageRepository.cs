using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products.Packages
{
    public class ProductPackageRepository(ApplicationDbContext context) : BaseRepository<ProductPackage>(context), IProductPackageRepository
    {
        public async Task<ProductPackage> GetProductPackageAsync(int productId, int packageId)
        {
            return await _context.ProductPackages
                .Include(pp => pp.Product)
                .Include(pp => pp.Package)
                .FirstOrDefaultAsync(pp => pp.ProductId == productId && pp.PackageId == packageId);
        }

        public async Task<List<ProductPackage>> GetAllProductPackagesAsync()
        {
            return await _context.ProductPackages
                .Include(pp => pp.Product)
                .Include(pp => pp.Package)
                .ToListAsync();
        }

        public async Task<List<ProductPackage>> GetProductsByPackageIdAsync(int packageId)
        {
            return await _context.ProductPackages
                .Include(pp => pp.Product)
                .Where(pp => pp.PackageId == packageId)
                .ToListAsync();
        }

        public async Task<List<ProductPackage>> GetPackagesByProductIdAsync(int productId)
        {
            return await _context.ProductPackages
                .Include(pp => pp.Package)
                .Where(pp => pp.ProductId == productId)
                .ToListAsync();
        }

        public async Task CreateProductPackageAsync(ProductPackage productPackage)
        {
            _context.ProductPackages.Add(productPackage);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductPackageAsync(int productId, int packageId)
        {
            var productPackage = await GetProductPackageAsync(productId, packageId);
            if (productPackage != null)
            {
                _context.ProductPackages.Remove(productPackage);
                await _context.SaveChangesAsync();
            }
        }
    }
}
