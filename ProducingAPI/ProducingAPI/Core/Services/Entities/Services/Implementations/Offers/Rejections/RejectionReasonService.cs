using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Rejection.RejectionReason;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Rejections;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Rejections;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers.Rejections;

namespace ProducingAPI.Core.Services.Entities.Implementations.Offers.Rejections
{
    public class RejectionReasonService(IRejectionReasonRepository rejectionReasonRepository) : IRejectionReasonService
    {
        private readonly IRejectionReasonRepository _rejectionReasonRepository = rejectionReasonRepository;

        public async Task<GetRejectionReasonDto> GetRejectionReasonByIdAsync(int rejectionReasonId)
        {
            var rejectionReason = await _rejectionReasonRepository.GetByIdAsync(rejectionReasonId) ??
                                  throw new Exception("RejectionReason not found");

            return new GetRejectionReasonDto
            {
                RejectionReasonId = rejectionReason.RejectionReasonId,
                Key = rejectionReason.Key,
                Value = rejectionReason.Value
            };
        }

        public async Task<List<GetRejectionReasonDto>> GetAllRejectionReasonsAsync()
        {
            var rejectionReasons = await _rejectionReasonRepository.GetAllAsync();

            return rejectionReasons.Select(rr => new GetRejectionReasonDto
            {
                RejectionReasonId = rr.RejectionReasonId,
                Key = rr.Key,
                Value = rr.Value
            }).ToList();
        }

        public async Task<int> CreateRejectionReasonAsync(CreateRejectionReasonDto rejectionReasonDto)
        {
            var rejectionReason = new RejectionReason
            {
                Key = rejectionReasonDto.Key,
                Value = rejectionReasonDto.Value
            };

            await _rejectionReasonRepository.AddAsync(rejectionReason);
            return rejectionReason.RejectionReasonId;
        }

        public async Task UpdateRejectionReasonAsync(int rejectionReasonId, UpdateRejectionReasonDto rejectionReasonDto)
        {
            var rejectionReason = await _rejectionReasonRepository.GetByIdAsync(rejectionReasonId) ??
                                  throw new Exception("RejectionReason not found");

            rejectionReason.Key = rejectionReasonDto.Key;
            rejectionReason.Value = rejectionReasonDto.Value;

            await _rejectionReasonRepository.UpdateAsync(rejectionReason);
        }

        public async Task DeleteRejectionReasonAsync(int rejectionReasonId)
        {
            _ = await _rejectionReasonRepository.GetByIdAsync(rejectionReasonId) ??
                                  throw new Exception("RejectionReason not found");

            await _rejectionReasonRepository.DeleteAsync(rejectionReasonId);
        }
    }
}
