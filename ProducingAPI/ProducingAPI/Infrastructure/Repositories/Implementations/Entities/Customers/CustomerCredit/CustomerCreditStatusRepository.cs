using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers.CustomerCredit;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Customers.CustomerCredit
{
    public class CustomerCreditStatusRepository(ApplicationDbContext context)
                : BaseRepository<CustomerCreditStatus>(context), ICustomerCreditStatusRepository
    {
        //NOTE: DUHET MU KTHY NGENERIC MU PERDOR GJITHKUN JO KSHTU NCDO REPO PERSERITET
        public Task<bool> ExistsAsync(Expression<Func<CustomerCreditStatus, bool>> predicate)
        {
            return _context.CustomerCreditStatuses.AnyAsync(predicate);
        }
    }
}
