using ProducingAPI.Core.Domain.DTOs.Entities.Products.ShelfLife;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products
{
    public interface IShelfLifeService
    {
        Task<int> CreateShelfLifeAsync(CreateShelfLifeDto shelfLifeDto);
        Task DeleteShelfLifeAsync(int shelfLifeId);
        Task<List<GetShelfLifeDto>> GetAllShelfLivesAsync();
        Task<GetShelfLifeDto> GetShelfLifeByIdAsync(int shelfLifeId);
        Task UpdateShelfLifeAsync(int shelfLifeId, UpdateShelfLifeDto shelfLifeDto);
    }
}
