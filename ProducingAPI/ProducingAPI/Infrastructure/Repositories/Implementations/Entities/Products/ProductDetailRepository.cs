using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products
{
    public class ProductDetailRepository : BaseRepository<ProductDetail>, IProductDetailRepository
    {
        public ProductDetailRepository(ApplicationDbContext context) : base(context)
        {
        }

        // Custom method to get all product details by ProductId
        public async Task<List<ProductDetail>> GetAllProductDetailsByProductIdAsync(int productId)
        {
            return await _context.ProductDetails
                .Where(pd => pd.ProductId == productId)
                .ToListAsync();
        }
    }
}
