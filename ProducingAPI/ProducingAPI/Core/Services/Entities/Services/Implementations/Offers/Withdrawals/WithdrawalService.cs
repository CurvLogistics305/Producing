using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Withdrawal;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Withdrawals;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Withdrawals;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers.Withdrawals;

namespace ProducingAPI.Core.Services.Entities.Implementations.Offers.Withdrawals
{
    //NOTE: E ke lon me repositor jo me servis tinjektum
    public class WithdrawalService(
            IWithdrawalRepository withdrawalRepository,
            IWithdrawalReasonRepository withdrawalReasonRepository) : IWithdrawalService
    {
        private readonly IWithdrawalRepository _withdrawalRepository = withdrawalRepository;
        private readonly IWithdrawalReasonRepository _withdrawalReasonRepository = withdrawalReasonRepository;

        public async Task<GetWithdrawalDto> GetWithdrawalByIdAsync(int withdrawalId)
        {
            var withdrawal = await _withdrawalRepository.GetByIdAsync(withdrawalId) ??
                             throw new Exception("Withdrawal not found");

            return new GetWithdrawalDto
            {
                WithdrawalId = withdrawal.WithdrawalId,
                Message = withdrawal.Message,
                WithdrawalReasonIds = withdrawal.Reasons.Select(r => r.WithdrawalReasonId).ToList()
            };
        }

        public async Task<List<GetWithdrawalDto>> GetAllWithdrawalsAsync()
        {
            var withdrawals = await _withdrawalRepository.GetAllAsync();

            return withdrawals.Select(w => new GetWithdrawalDto
            {
                WithdrawalId = w.WithdrawalId,
                Message = w.Message,
                WithdrawalReasonIds = w.Reasons.Select(r => r.WithdrawalReasonId).ToList()
            }).ToList();
        }

        public async Task<int> CreateWithdrawalAsync(CreateWithdrawalDto withdrawalDto)
        {
            // Fetch reasons from repository
            var reasons = new List<WithdrawalReason>();
            foreach (var reasonId in withdrawalDto.WithdrawalReasonIds)
            {
                var reason = await _withdrawalReasonRepository.GetByIdAsync(reasonId) ??
                             throw new Exception($"WithdrawalReason with ID {reasonId} not found");
                reasons.Add(reason);
            }

            // Create new Withdrawal
            var withdrawal = new Withdrawal
            {
                Message = withdrawalDto.Message,
                Reasons = reasons
            };

            await _withdrawalRepository.AddAsync(withdrawal);
            return withdrawal.WithdrawalId;
        }

        public async Task UpdateWithdrawalAsync(int withdrawalId, UpdateWithdrawalDto withdrawalDto)
        {
            var withdrawal = await _withdrawalRepository.GetByIdAsync(withdrawalId) ??
                             throw new Exception("Withdrawal not found");

            // Fetch and validate reasons
            var reasons = new List<WithdrawalReason>();
            foreach (var reasonId in withdrawalDto.WithdrawalReasonIds)
            {
                var reason = await _withdrawalReasonRepository.GetByIdAsync(reasonId) ??
                             throw new Exception($"WithdrawalReason with ID {reasonId} not found");
                reasons.Add(reason);
            }

            // Update properties
            withdrawal.Message = withdrawalDto.Message;
            withdrawal.Reasons = reasons;

            await _withdrawalRepository.UpdateAsync(withdrawal);
        }

        public async Task DeleteWithdrawalAsync(int withdrawalId)
        {
            _ = await _withdrawalRepository.GetByIdAsync(withdrawalId) ??
                             throw new Exception("Withdrawal not found");

            await _withdrawalRepository.DeleteAsync(withdrawalId);
        }
    }
}
