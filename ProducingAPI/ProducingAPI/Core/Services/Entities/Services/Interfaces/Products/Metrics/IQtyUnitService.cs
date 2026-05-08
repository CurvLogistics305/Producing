using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.QtyUnit;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics
{
    public interface IQtyUnitService
    {
        Task<int> CreateQtyUnitAsync(CreateQtyUnitDto qtyUnitDto);
        Task DeleteQtyUnitAsync(int qtyUnitId);
        Task<List<GetQtyUnitDto>> GetAllQtyUnitsAsync();
        Task<GetQtyUnitDto> GetQtyUnitByIdAsync(int qtyUnitId);
        Task UpdateQtyUnitAsync(int qtyUnitId, UpdateQtyUnitDto qtyUnitDto);
    }
}
