using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerRole;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers
{
    public interface ICustomerRoleService
    {
        Task<int> CreateCustomerRoleAsync(CreateCustomerRoleDto dto);
        Task DeleteCustomerRoleAsync(int customerRoleId);
        Task<List<GetCustomerRoleDto>> GetAllCustomerRolesAsync();
        Task<GetCustomerRoleDto> GetCustomerRoleByIdAsync(int customerRoleId);
        Task UpdateCustomerRoleAsync(int customerRoleId, UpdateCustomerRoleDto dto);

        Task SeedDefaultCustomerRolesAsync();
    }
}
