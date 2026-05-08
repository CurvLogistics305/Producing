using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RateRangeType;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes
{
    public interface IRateRangeTypeService
    {
        Task<int> CreateRateRangeTypeAsync(CreateRateRangeTypeDto rateRangeTypeDto);
        Task DeleteRateRangeTypeAsync(int rateRangeTypeId);
        Task<List<GetRateRangeTypeDto>> GetAllRateRangeTypesAsync();
        Task<GetRateRangeTypeDto> GetRateRangeTypeByIdAsync(int rateRangeTypeId);
        Task UpdateRateRangeTypeAsync(int rateRangeTypeId, UpdateRateRangeTypeDto rateRangeTypeDto);
    }
}
