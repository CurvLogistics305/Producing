using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Deduction;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments
{
    public interface IDeductionService
    {
        Task<List<GetDeductionDto>> GetAllDeductionsAsync();
        Task<GetDeductionDto> GetDeductionByIdAsync(int deductionId);
        Task<int> CreateDeductionAsync(CreateDeductionDto deductionDto);
        Task UpdateDeductionAsync(int deductionId, UpdateDeductionDto deductionDto);
        Task DeleteDeductionAsync(int deductionId);
    }
}
