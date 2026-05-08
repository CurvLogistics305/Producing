using ProducingAPI.Core.Domain.DTOs.Entities.Factor.FactorStatus;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Factors;
using ProducingAPI.Core.Services.Entities.Interfaces.Factors;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Factors;

namespace ProducingAPI.Core.Services.Entities.Implementations.Factors
{
    public class FactorStatusService(IFactorStatusRepository factorStatusRepository) : IFactorStatusService
    {
        private readonly IFactorStatusRepository _factorStatusRepository = factorStatusRepository;

        public async Task<GetFactorStatusDto> GetFactorStatusByIdAsync(int factorStatusId)
        {
            var factorStatus = await _factorStatusRepository.GetByIdAsync(factorStatusId)
                ?? throw new Exception("FactorStatus not found");

            return new GetFactorStatusDto
            {
                FactorStatusId = factorStatus.FactorStatusId,
                Notes = factorStatus.Notes,
                Description = factorStatus.Description
            };
        }

        public async Task<List<GetFactorStatusDto>> GetAllFactorStatusesAsync()
        {
            var factorStatuses = await _factorStatusRepository.GetAllAsync();

            return factorStatuses.Select(fs => new GetFactorStatusDto
            {
                FactorStatusId = fs.FactorStatusId,
                Notes = fs.Notes,
                Description = fs.Description
            }).ToList();
        }

        public async Task<int> CreateFactorStatusAsync(CreateFactorStatusDto factorStatusDto)
        {
            var factorStatus = new FactorStatus
            {
                Notes = factorStatusDto.Notes,
                Description = factorStatusDto.Description
            };

            await _factorStatusRepository.AddAsync(factorStatus);

            return factorStatus.FactorStatusId;
        }

        public async Task UpdateFactorStatusAsync(int factorStatusId, UpdateFactorStatusDto factorStatusDto)
        {
            var factorStatus = await _factorStatusRepository.GetByIdAsync(factorStatusId)
                ?? throw new Exception("FactorStatus not found");

            factorStatus.Notes = factorStatusDto.Notes;
            factorStatus.Description = factorStatusDto.Description;

            await _factorStatusRepository.UpdateAsync(factorStatus);
        }

        public async Task DeleteFactorStatusAsync(int factorStatusId)
        {
            await _factorStatusRepository.DeleteAsync(factorStatusId);
        }
    }
}
