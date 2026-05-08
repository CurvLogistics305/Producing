using ProducingAPI.Core.Domain.DTOs.Entities.Incidents.Reason;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Incidents;
using ProducingAPI.Core.Services.Entities.Interfaces.Incidents;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Incidents;

namespace ProducingAPI.Core.Services.Entities.Implementations.Incidents
{
    public class ReasonService(IReasonRepository reasonRepository) : IReasonService
    {
        private readonly IReasonRepository _reasonRepository = reasonRepository;

        public async Task<GetReasonDto> GetReasonByIdAsync(int reasonId)
        {
            var reason = await _reasonRepository.GetByIdAsync(reasonId) ??
                throw new Exception("Reason not found");

            return new GetReasonDto
            {
                ReasonId = reason.ReasonId,
                Key = reason.Key,
                Value = reason.Value,
                EdiCode = reason.EdiCode
            };
        }

        public async Task<List<GetReasonDto>> GetAllReasonsAsync()
        {
            var reasons = await _reasonRepository.GetAllAsync();

            return reasons.Select(r => new GetReasonDto
            {
                ReasonId = r.ReasonId,
                Key = r.Key,
                Value = r.Value,
                EdiCode = r.EdiCode
            }).ToList();
        }

        public async Task<int> CreateReasonAsync(CreateReasonDto reasonDto)
        {
            var reason = new Reason
            {
                Key = reasonDto.Key,
                Value = reasonDto.Value,
                EdiCode = reasonDto.EdiCode
            };

            await _reasonRepository.AddAsync(reason);

            return reason.ReasonId;
        }

        public async Task UpdateReasonAsync(int reasonId, UpdateReasonDto reasonDto)
        {
            var reason = await _reasonRepository.GetByIdAsync(reasonId) ??
                throw new Exception("Reason not found");

            reason.Key = reasonDto.Key;
            reason.Value = reasonDto.Value;
            reason.EdiCode = reasonDto.EdiCode;

            await _reasonRepository.UpdateAsync(reason);
        }

        public async Task DeleteReasonAsync(int reasonId)
        {
            await _reasonRepository.DeleteAsync(reasonId);
        }
    }
}
