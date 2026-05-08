using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Rejection;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Offers.Rejections
{
    public interface IRejectionService
    {
        Task<List<GetRejectionDto>> GetAllRejectionsAsync();
        Task<GetRejectionDto> GetRejectionByIdAsync(int rejectionId);
        Task<int> CreateRejectionAsync(CreateRejectionDto rejectionDto);
        Task UpdateRejectionAsync(int rejectionId, UpdateRejectionDto rejectionDto);
        Task DeleteRejectionAsync(int rejectionId);
    }
}
