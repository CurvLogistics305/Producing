using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerRole;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers
{
    public interface ICustomerCustomerRoleService
    {
        Task<List<GetCustomerRoleDto>> GetRolesByCustomerIdAsync(int customerId);

        Task<List<int>> GetRoleIdsByCustomerIdAsync(int customerId);
        Task<List<int>> GetCustomerIdsByRoleIdAsync(int roleId);

        Task AddRoleToCustomerAsync(int customerId, int roleId);
        Task AddRolesToCustomerAsync(int customerId, List<int> roleIds);

        Task RemoveRoleFromCustomerAsync(int customerId, int roleId);
        Task ReplaceCustomerRolesAsync(int customerId, List<int> roleIds);
    }
}
