using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Costs;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments.Costs
{
    public interface ICostService
    {
        Task<List<GetCostDto>> GetAllCostsAsync();
        Task<GetCostDto> GetCostByIdAsync(int costId);
        Task<int> CreateCostAsync(CreateCostDto costDto);
        Task UpdateCostAsync(int costId, UpdateCostDto costDto);
        Task DeleteCostAsync(int costId);
    }
}
