using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Withdrawal;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Offers.Withdrawals
{
    public interface IWithdrawalService
    {
        Task<List<GetWithdrawalDto>> GetAllWithdrawalsAsync();
        Task<GetWithdrawalDto> GetWithdrawalByIdAsync(int withdrawalId);
        Task<int> CreateWithdrawalAsync(CreateWithdrawalDto withdrawalDto);
        Task UpdateWithdrawalAsync(int withdrawalId, UpdateWithdrawalDto withdrawalDto);
        Task DeleteWithdrawalAsync(int withdrawalId);
    }
}
