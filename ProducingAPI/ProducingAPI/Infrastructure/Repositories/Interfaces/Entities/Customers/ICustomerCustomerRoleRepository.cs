using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers
{
    public interface ICustomerCustomerRoleRepository : IBaseRepository<CustomerCustomerRole>
    {
        Task<List<CustomerCustomerRole>> GetRolesByCustomerIdAsync(int customerId);
        Task<List<CustomerCustomerRole>> GetCustomersByRoleIdAsync(int roleId);
        Task<CustomerCustomerRole?> GetAsync(int customerId, int roleId);

        Task DeleteAsync(int customerId, int roleId);
    }
}
