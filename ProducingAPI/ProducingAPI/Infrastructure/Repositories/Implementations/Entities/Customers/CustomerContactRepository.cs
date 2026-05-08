using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Customers;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Customers
{
    public class CustomerContactRepository(ApplicationDbContext context) : BaseRepository<CustomerContact>(context), ICustomerContactRepository
    {
        public Task<List<CustomerContact>> GetByCustomerIdAsync(int customerId)
        {
            return _context.CustomerContacts
                .Where(cc => cc.CustomerId == customerId)
                .Include(cc => cc.ContactInfo)
                .ToListAsync();
        }
    }
}
