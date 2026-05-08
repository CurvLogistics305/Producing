using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.TotalSegmentValue;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface ITotalSegmentValueService
    {
        Task<int> CreateTotalSegmentValueAsync(CreateTotalSegmentValueDto totalSegmentValueDto);
        Task DeleteTotalSegmentValueAsync(int totalSegmentValueId);
        Task<List<GetTotalSegmentValueDto>> GetAllTotalSegmentValuesAsync();
        Task<GetTotalSegmentValueDto> GetTotalSegmentValueByIdAsync(int totalSegmentValueId);
        Task UpdateTotalSegmentValueAsync(int totalSegmentValueId, UpdateTotalSegmentValueDto totalSegmentValueDto);
    }
}
