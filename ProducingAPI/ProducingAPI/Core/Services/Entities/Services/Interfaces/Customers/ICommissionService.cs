using ProducingAPI.Core.Domain.DTOs.Entities.Customer.Commission;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Customers
{
    public interface ICommissionService
    {
        Task<int> CreateCommissionAsync(CreateCommissionDto commissionDto);
        Task DeleteCommissionAsync(int commissionId);
        Task<List<GetCommissionDto>> GetAllCommissionsAsync();
        Task<GetCommissionDto> GetCommissionByIdAsync(int commissionId);
        Task UpdateCommissionAsync(int commissionId, UpdateCommissionDto commissionDto);
    }
}
