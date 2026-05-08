using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Withdrawal.WithdrawalReason;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Offers.Withdrawals
{
    public interface IWithdrawalReasonService
    {
        Task<List<GetWithdrawalReasonDto>> GetAllWithdrawalReasonsAsync();
        Task<GetWithdrawalReasonDto> GetWithdrawalReasonByIdAsync(int withdrawalReasonId);
        Task<int> CreateWithdrawalReasonAsync(CreateWithdrawalReasonDto withdrawalReasonDto);
        Task UpdateWithdrawalReasonAsync(int withdrawalReasonId, UpdateWithdrawalReasonDto withdrawalReasonDto);
        Task DeleteWithdrawalReasonAsync(int withdrawalReasonId);
    }
}
