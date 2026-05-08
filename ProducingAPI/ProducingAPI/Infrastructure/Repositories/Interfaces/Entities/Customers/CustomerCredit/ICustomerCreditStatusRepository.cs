using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers.CustomerCredit
{
    public interface ICustomerCreditStatusRepository : IBaseRepository<CustomerCreditStatus>
    {
        Task<bool> ExistsAsync(Expression<Func<CustomerCreditStatus, bool>> predicate);
    }
}
