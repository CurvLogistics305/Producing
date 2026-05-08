using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Quantity;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics
{
    public interface IQuantityService
    {
        Task<int> CreateQuantityAsync(CreateQuantityDto quantityDto);
        Task DeleteQuantityAsync(int quantityId);
        Task<List<GetQuantityDto>> GetAllQuantitiesAsync();
        Task<GetQuantityDto> GetQuantityByIdAsync(int quantityId);
        Task UpdateQuantityAsync(int quantityId, UpdateQuantityDto quantityDto);
    }
}
