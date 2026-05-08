using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Customers
{
    public interface ICustomerGroupRepository : IBaseRepository<CustomerGroup>
    {
        Task<CustomerGroup> GetCustomerGroupAsync(int customerId, int groupId);
        Task<List<CustomerGroup>> GetCustomersByGroupIdAsync(int groupId);
        Task<List<CustomerGroup>> GetGroupsByCustomerIdAsync(int customerId);
        Task DeleteAsync(int customerId, int groupId);
    }
}
