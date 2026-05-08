using ProducingAPI.Core.Domain.DTOs.Entities.Incidents.Reason;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Incidents
{
    public interface IReasonService
    {
        Task<List<GetReasonDto>> GetAllReasonsAsync();
        Task<GetReasonDto> GetReasonByIdAsync(int reasonId);
        Task<int> CreateReasonAsync(CreateReasonDto reasonDto);
        Task UpdateReasonAsync(int reasonId, UpdateReasonDto reasonDto);
        Task DeleteReasonAsync(int reasonId);
    }
}
