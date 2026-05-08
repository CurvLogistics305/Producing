using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers
{
    public interface ICustomerRoleRepository : IBaseRepository<CustomerRole>
    {
        Task<bool> ExistsAsync(Expression<Func<CustomerRole, bool>> predicate);
    }
}
