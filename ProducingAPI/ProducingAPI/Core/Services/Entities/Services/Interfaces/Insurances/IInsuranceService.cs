using ProducingAPI.Core.Domain.DTOs.Entities.Insurances;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Insurances
{
    public interface IInsuranceService
    {
        Task CreateInsuranceAsync(CreateInsuranceDto insuranceDto);
        Task DeleteInsuranceAsync(string insuranceId);
        Task<List<GetInsuranceDto>> GetAllInsurancesAsync();
        Task<GetInsuranceDto> GetInsuranceByIdAsync(string insuranceId);
        Task UpdateInsuranceAsync(string insuranceId, UpdateInsuranceDto insuranceDto);
    }
}
