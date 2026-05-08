using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products
{
    public interface IProductNoteRepository : IBaseRepository<ProductNote>
    {
        Task<ProductNote> GetProductNoteByIdsAsync(int productId, int noteId);
        Task<List<ProductNote>> GetAllProductNotesByProductIdAsync(int productId);
        Task DeleteAsync(int productId, int noteId);
    }
}
