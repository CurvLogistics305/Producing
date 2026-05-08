using ProducingAPI.Core.Domain.DTOs.Entities.Factor.FactorStatus;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Factors
{
    public interface IFactorStatusService
    {
        Task<int> CreateFactorStatusAsync(CreateFactorStatusDto factorStatusDto);
        Task DeleteFactorStatusAsync(int factorStatusId);
        Task<List<GetFactorStatusDto>> GetAllFactorStatusesAsync();
        Task<GetFactorStatusDto> GetFactorStatusByIdAsync(int factorStatusId);
        Task UpdateFactorStatusAsync(int factorStatusId, UpdateFactorStatusDto factorStatusDto);
    }
}
