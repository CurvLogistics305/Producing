using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RateRange;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes
{
    public interface IRateRangeService
    {
        Task<int> CreateRateRangeAsync(CreateRateRangeDto rateRangeDto);
        Task DeleteRateRangeAsync(int rateRangeId);
        Task<List<GetRateRangeDto>> GetAllRateRangesAsync();
        Task<GetRateRangeDto> GetRateRangeByIdAsync(int rateRangeId);
        Task UpdateRateRangeAsync(int rateRangeId, UpdateRateRangeDto rateRangeDto);
    }
}
