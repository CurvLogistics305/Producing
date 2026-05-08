using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerRole;

namespace ProducingAPI.Core.Services.Entities.LookUps.Customers
{
    public interface ICustomerRoleLookUpService
    {
        Task<List<int>> GetRoleIdsByCustomerIdAsync(int customerId);
        Task<List<GetCustomerRoleDto>> GetRolesByCustomerIdAsync(int customerId);
    }
}
