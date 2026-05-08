using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Rejection.RejectionReason;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Offers.Rejections
{
    public interface IRejectionReasonService
    {
        Task<List<GetRejectionReasonDto>> GetAllRejectionReasonsAsync();
        Task<GetRejectionReasonDto> GetRejectionReasonByIdAsync(int rejectionReasonId);
        Task<int> CreateRejectionReasonAsync(CreateRejectionReasonDto rejectionReasonDto);
        Task UpdateRejectionReasonAsync(int rejectionReasonId, UpdateRejectionReasonDto rejectionReasonDto);
        Task DeleteRejectionReasonAsync(int rejectionReasonId);
    }
}
