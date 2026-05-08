using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerRole;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers;

namespace ProducingAPI.Core.Services.Entities.LookUps.Customers
{
    public class CustomerRoleLookUpService(ICustomerCustomerRoleRepository repo) : ICustomerRoleLookUpService
    {
        public async Task<List<int>> GetRoleIdsByCustomerIdAsync(int customerId)
        {
            var roles = await repo.GetRolesByCustomerIdAsync(customerId);
            return [.. roles.Select(r => r.CustomerRoleId)];
        }

        public async Task<List<GetCustomerRoleDto>> GetRolesByCustomerIdAsync(int customerId)
        {
            var roles = await repo.GetRolesByCustomerIdAsync(customerId);

            return [.. roles.Select(r => new GetCustomerRoleDto
            {
                CustomerRoleId = r.CustomerRoleId,
                Name = r.Role.Name,
                Description = r.Role.Description
            })];
        }
    }
}
