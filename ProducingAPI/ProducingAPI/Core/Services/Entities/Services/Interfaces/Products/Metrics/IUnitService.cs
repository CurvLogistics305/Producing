using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Unit;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics
{
    public interface IUnitService
    {
        Task<int> CreateUnitAsync(CreateUnitDto unitDto);
        Task DeleteUnitAsync(int unitId);
        Task<List<GetUnitDto>> GetAllUnitsAsync();
        Task<GetUnitDto> GetUnitByIdAsync(int unitId);
        Task UpdateUnitAsync(int unitId, UpdateUnitDto unitDto);
    }
}
