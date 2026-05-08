using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Customers
{
    public class CustomerRoleRepository(ApplicationDbContext context) : BaseRepository<CustomerRole>(context), ICustomerRoleRepository
    {
        public Task<bool> ExistsAsync(Expression<Func<CustomerRole, bool>> predicate)
        {
            return _context.CustomerRoles.AnyAsync(predicate);
        }
    }
}
