using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Products
{
    public interface IProductStatusRepository : IBaseRepository<ProductStatus>
    {
        Task<bool> ExistsAsync(Expression<Func<ProductStatus, bool>> predicate);
    }
}
