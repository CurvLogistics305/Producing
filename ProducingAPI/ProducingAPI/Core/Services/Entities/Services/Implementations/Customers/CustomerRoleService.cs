using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerRole;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Customers
{
    public class CustomerRoleService(ICustomerRoleRepository customerRoleRepository)
            : ICustomerRoleService
    {
        private readonly ICustomerRoleRepository _customerRoleRepository = customerRoleRepository;

        public async Task<GetCustomerRoleDto> GetCustomerRoleByIdAsync(int customerRoleId)
        {
            var role = await _customerRoleRepository.GetByIdAsync(customerRoleId);

            return role == null
                ? throw new Exception("CustomerRole not found")
                : new GetCustomerRoleDto
                {
                    CustomerRoleId = role.CustomerRoleId,
                    Name = role.Name,
                    Description = role.Description
                };
        }

        public async Task<List<GetCustomerRoleDto>> GetAllCustomerRolesAsync()
        {
            var roles = await _customerRoleRepository.GetAllAsync();

            return [.. roles.Select(r => new GetCustomerRoleDto
            {
                CustomerRoleId = r.CustomerRoleId,
                Name = r.Name,
                Description = r.Description
            })];
        }

        public async Task<int> CreateCustomerRoleAsync(CreateCustomerRoleDto dto)
        {
            var role = new CustomerRole
            {
                Name = dto.Name,
                Description = dto.Description
            };

            await _customerRoleRepository.AddAsync(role);

            return role.CustomerRoleId;
        }

        public async Task UpdateCustomerRoleAsync(int customerRoleId, UpdateCustomerRoleDto dto)
        {
            var role = await _customerRoleRepository.GetByIdAsync(customerRoleId)
                ?? throw new Exception("CustomerRole not found");

            role.Name = dto.Name;
            role.Description = dto.Description;

            await _customerRoleRepository.UpdateAsync(role);
        }

        public async Task DeleteCustomerRoleAsync(int customerRoleId)
        {
            await _customerRoleRepository.DeleteAsync(customerRoleId);
        }

        //Seed default customer roles
        public async Task SeedDefaultCustomerRolesAsync()
        {
            var requiredCustomerRoles = new List<CustomerRole>
            {
                new CustomerRole { Name = "Buyer" },
                new CustomerRole { Name = "Shipper" },
                new CustomerRole { Name = "Vendor" },
                new CustomerRole { Name = "Grower" }
            };

            foreach (var s in requiredCustomerRoles)
            {
                var exists = await _customerRoleRepository.ExistsAsync(x => x.Name == s.Name);
                if (!exists)
                    await _customerRoleRepository.AddAsync(s);
            }
        }
    }
}
