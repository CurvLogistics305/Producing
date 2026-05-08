using ProducingAPI.Core.Domain.DTOs.Entities.Insurances;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Insurances;
using ProducingAPI.Core.Services.Entities.Interfaces.Insurances;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Insurances;

namespace ProducingAPI.Core.Services.Entities.Implementations.Insurances
{
    public class InsuranceService(IInsuranceRepository insuranceRepository) : IInsuranceService
    {
        private readonly IInsuranceRepository _insuranceRepository = insuranceRepository;

        public async Task<GetInsuranceDto> GetInsuranceByIdAsync(string insuranceId)
        {
            var insurance = await _insuranceRepository.GetByIdAsync(insuranceId);

            return insurance == null
                ? throw new Exception("Insurance not found")
                : new GetInsuranceDto
                {
                    InsuranceId = insurance.InsuranceId,
                    InsuranceType = insurance.InsuranceType,
                    Amount = insurance.Amount,
                    ExpirationDate = insurance.ExpirationDate,
                    Provider = insurance.Provider,
                    Producer = insurance.Producer,
                    Notes = insurance.Notes,
                    PolicyNo = insurance.PolicyNo,
                    State = insurance.State,
                    RefCoverage = insurance.RefCoverage,
                    Deleted = insurance.Deleted
                };
        }

        public async Task<List<GetInsuranceDto>> GetAllInsurancesAsync()
        {
            var insurances = await _insuranceRepository.GetAllAsync();

            return insurances.Select(i => new GetInsuranceDto
            {
                InsuranceId = i.InsuranceId,
                InsuranceType = i.InsuranceType,
                Amount = i.Amount,
                ExpirationDate = i.ExpirationDate,
                Provider = i.Provider,
                Producer = i.Producer,
                Notes = i.Notes,
                PolicyNo = i.PolicyNo,
                State = i.State,
                RefCoverage = i.RefCoverage,
                Deleted = i.Deleted
            }).ToList();
        }

        public async Task CreateInsuranceAsync(CreateInsuranceDto insuranceDto)
        {
            var insurance = new Insurance
            {
                InsuranceId = Guid.NewGuid().ToString(),
                InsuranceType = insuranceDto.InsuranceType,
                Amount = insuranceDto.Amount,
                ExpirationDate = insuranceDto.ExpirationDate,
                Provider = insuranceDto.Provider,
                Producer = insuranceDto.Producer,
                Notes = insuranceDto.Notes,
                PolicyNo = insuranceDto.PolicyNo,
                State = insuranceDto.State,
                RefCoverage = insuranceDto.RefCoverage
            };

            await _insuranceRepository.AddAsync(insurance);
        }

        public async Task UpdateInsuranceAsync(string insuranceId, UpdateInsuranceDto insuranceDto)
        {
            var insurance = await _insuranceRepository.GetByIdAsync(insuranceId) ??
                throw new Exception("Insurance not found");

            insurance.InsuranceType = insuranceDto.InsuranceType;
            insurance.Amount = insuranceDto.Amount;
            insurance.ExpirationDate = insuranceDto.ExpirationDate;
            insurance.Provider = insuranceDto.Provider;
            insurance.Producer = insuranceDto.Producer;
            insurance.Notes = insuranceDto.Notes;
            insurance.PolicyNo = insuranceDto.PolicyNo;
            insurance.State = insuranceDto.State;
            insurance.RefCoverage = insuranceDto.RefCoverage;
            insurance.Deleted = insuranceDto.Deleted;

            await _insuranceRepository.UpdateAsync(insurance);
        }

        public async Task DeleteInsuranceAsync(string insuranceId)
        {
            await _insuranceRepository.DeleteAsync(insuranceId);
        }

    }
}
