using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products
{
    public interface IProductDetailRepository : IBaseRepository<ProductDetail>
    {
        Task<List<ProductDetail>> GetAllProductDetailsByProductIdAsync(int productId);
    }
}
