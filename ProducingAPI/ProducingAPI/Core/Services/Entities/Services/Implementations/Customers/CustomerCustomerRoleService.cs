using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerRole;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Customers
{
    public class CustomerCustomerRoleService(
        ICustomerCustomerRoleRepository customerCustomerRoleRepo,
        ICustomerRoleService roleService)
        : ICustomerCustomerRoleService
    {
        private readonly ICustomerCustomerRoleRepository _customerCustomerRoleRepo = customerCustomerRoleRepo;
        private readonly ICustomerRoleService _roleService = roleService;

        public async Task<List<GetCustomerRoleDto>> GetRolesByCustomerIdAsync(int customerId)
        {
            var entries = await _customerCustomerRoleRepo.GetRolesByCustomerIdAsync(customerId);

            return [.. entries.Select(r => new GetCustomerRoleDto
            {
                CustomerRoleId = r.CustomerRoleId,
                Name = r.Role.Name,
                Description = r.Role.Description
            })];
        }

        public async Task<List<int>> GetRoleIdsByCustomerIdAsync(int customerId)
        {
            var roles = await _customerCustomerRoleRepo.GetRolesByCustomerIdAsync(customerId);
            return [.. roles.Select(r => r.CustomerRoleId)];
        }

        public async Task<List<int>> GetCustomerIdsByRoleIdAsync(int roleId)
        {
            var customers = await _customerCustomerRoleRepo.GetCustomersByRoleIdAsync(roleId);
            return [.. customers.Select(c => c.CustomerId)];
        }

        public async Task AddRoleToCustomerAsync(int customerId, int roleId)
        {
            // validate role exists
            await _roleService.GetCustomerRoleByIdAsync(roleId);

            // check if already assigned
            var existing = await _customerCustomerRoleRepo.GetAsync(customerId, roleId);
            if (existing != null)
                return;

            await _customerCustomerRoleRepo.AddAsync(new CustomerCustomerRole
            {
                CustomerId = customerId,
                CustomerRoleId = roleId
            });
        }

        public async Task AddRolesToCustomerAsync(int customerId, List<int> roleIds)
        {
            var existing = await _customerCustomerRoleRepo.GetRolesByCustomerIdAsync(customerId);

            var newEntities = roleIds
                .Where(roleId => existing.All(e => e.CustomerRoleId != roleId))
                .Select(roleId => new CustomerCustomerRole
                {
                    CustomerId = customerId,
                    CustomerRoleId = roleId
                })
                .ToList();

            if (newEntities.Count != 0)
                await _customerCustomerRoleRepo.AddRangeAsync(newEntities);
        }

        public async Task RemoveRoleFromCustomerAsync(int customerId, int roleId)
        {
            await _customerCustomerRoleRepo.DeleteAsync(customerId, roleId);
        }

        // Full replacement (used when updating a customer)
        public async Task ReplaceCustomerRolesAsync(int customerId, List<int> roleIds)
        {
            var existing = await _customerCustomerRoleRepo.GetRolesByCustomerIdAsync(customerId);

            // remove old ones
            foreach (var old in existing)
            {
                if (!roleIds.Contains(old.CustomerRoleId))
                    await _customerCustomerRoleRepo.DeleteAsync(customerId, old.CustomerRoleId);
            }

            // add missing
            await AddRolesToCustomerAsync(customerId, roleIds);
        }
    }
}
