using ProducingAPI.Core.Domain.Entities.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products
{
    public interface IProductAttributeRepository : IBaseRepository<ProductAttribute>
    {
        Task<ProductAttribute> GetByIdAsync(int productId, int attributeId);
        Task<List<ProductAttribute>> GetAllByProductIdAsync(int productId);
        Task DeleteAsync(int productId, int attributeId);
        //Task<IEnumerable<ProductAttribute>> GetAllAsync();
        //Task<ProductAttribute> GetByIdsAsync(int productId, int attributeId);
        //Task AddAsync(ProductAttribute productAttribute);
        //Task DeleteAsync(int productId, int attributeId);
    }

}
