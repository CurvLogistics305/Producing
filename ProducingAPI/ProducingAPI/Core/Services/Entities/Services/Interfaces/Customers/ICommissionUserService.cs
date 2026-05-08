using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CommissionUser;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Customers
{
    public interface ICommissionUserService
    {
        Task<int> CreateCommissionUserAsync(CreateCommissionUserDto commissionUserDto);
        Task DeleteCommissionUserAsync(int commissionUserId);
        Task<List<GetCommissionUserDto>> GetAllCommissionUsersAsync();
        Task<GetCommissionUserDto> GetCommissionUserByIdAsync(int commissionUserId);
        Task UpdateCommissionUserAsync(int commissionUserId, UpdateCommissionUserDto commissionUserDto);
    }
}
