using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Customers
{
    public interface ICustomerContactRepository : IBaseRepository<CustomerContact>
    {
        Task<List<CustomerContact>> GetByCustomerIdAsync(int customerId);
    }
}
