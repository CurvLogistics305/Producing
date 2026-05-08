using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Products;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Products
{
    public class ProductStatusRepository(ApplicationDbContext context) : BaseRepository<ProductStatus>(context), IProductStatusRepository
    {
        public Task<bool> ExistsAsync(Expression<Func<ProductStatus, bool>> predicate)
        {
            return _context.ProductStatuses.AnyAsync(predicate);
        }
    }
}
