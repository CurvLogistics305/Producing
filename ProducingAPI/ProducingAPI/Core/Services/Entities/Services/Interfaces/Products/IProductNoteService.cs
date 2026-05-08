using ProducingAPI.Core.Domain.DTOs.Product_.ProductNote;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products
{
    public interface IProductNoteService
    {
        Task<GetProductNoteDto> GetProductNoteByIdsAsync(int productId, int noteId);
        Task<List<GetProductNoteDto>> GetAllProductNotesByProductIdAsync(int productId);
        Task CreateProductNoteAsync(CreateProductNoteDto productNoteDto);
        Task DeleteProductNoteAsync(int productId, int noteId);
    }
}
