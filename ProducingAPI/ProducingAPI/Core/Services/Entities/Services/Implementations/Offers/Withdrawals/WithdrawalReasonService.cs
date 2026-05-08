using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Withdrawal.WithdrawalReason;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Withdrawals;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Withdrawals;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers.Withdrawals;

namespace ProducingAPI.Core.Services.Entities.Implementations.Offers.Withdrawals
{
    public class WithdrawalReasonService(IWithdrawalReasonRepository withdrawalReasonRepository) : IWithdrawalReasonService
    {
        private readonly IWithdrawalReasonRepository _withdrawalReasonRepository = withdrawalReasonRepository;

        public async Task<GetWithdrawalReasonDto> GetWithdrawalReasonByIdAsync(int withdrawalReasonId)
        {
            var withdrawalReason = await _withdrawalReasonRepository.GetByIdAsync(withdrawalReasonId) ??
                throw new Exception("WithdrawalReason not found");

            return new GetWithdrawalReasonDto
            {
                WithdrawalReasonId = withdrawalReason.WithdrawalReasonId,
                Key = withdrawalReason.Key,
                Value = withdrawalReason.Value,
                WithdrawalId = withdrawalReason.WithdrawalId
            };
        }

        public async Task<List<GetWithdrawalReasonDto>> GetAllWithdrawalReasonsAsync()
        {
            var withdrawalReasons = await _withdrawalReasonRepository.GetAllAsync();

            return withdrawalReasons.Select(wr => new GetWithdrawalReasonDto
            {
                WithdrawalReasonId = wr.WithdrawalReasonId,
                Key = wr.Key,
                Value = wr.Value,
                WithdrawalId = wr.WithdrawalId
            }).ToList();
        }

        public async Task<int> CreateWithdrawalReasonAsync(CreateWithdrawalReasonDto withdrawalReasonDto)
        {
            var withdrawalReason = new WithdrawalReason
            {
                Key = withdrawalReasonDto.Key,
                Value = withdrawalReasonDto.Value,
                WithdrawalId = withdrawalReasonDto.WithdrawalId
            };

            await _withdrawalReasonRepository.AddAsync(withdrawalReason);

            return withdrawalReason.WithdrawalReasonId;
        }

        public async Task UpdateWithdrawalReasonAsync(int withdrawalReasonId, UpdateWithdrawalReasonDto withdrawalReasonDto)
        {
            var withdrawalReason = await _withdrawalReasonRepository.GetByIdAsync(withdrawalReasonId) ??
                throw new Exception("WithdrawalReason not found");

            withdrawalReason.Key = withdrawalReasonDto.Key;
            withdrawalReason.Value = withdrawalReasonDto.Value;
            withdrawalReason.WithdrawalId = withdrawalReasonDto.WithdrawalId;

            await _withdrawalReasonRepository.UpdateAsync(withdrawalReason);
        }

        public async Task DeleteWithdrawalReasonAsync(int withdrawalReasonId)
        {
            await _withdrawalReasonRepository.DeleteAsync(withdrawalReasonId);
        }
    }
}
