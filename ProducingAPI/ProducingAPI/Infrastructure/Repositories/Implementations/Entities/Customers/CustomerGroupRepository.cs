using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Customers;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Customers
{
    public class CustomerGroupRepository(ApplicationDbContext context) : BaseRepository<CustomerGroup>(context), ICustomerGroupRepository
    {
        public async Task<CustomerGroup> GetCustomerGroupAsync(int customerId, int groupId)
        {
            return await _context.CustomerGroups
                .FirstOrDefaultAsync(cg => cg.CustomerId == customerId && cg.GroupId == groupId);
        }

        public async Task<List<CustomerGroup>> GetGroupsByCustomerIdAsync(int customerId)
        {
            return await _context.CustomerGroups
                .Where(cg => cg.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<List<CustomerGroup>> GetCustomersByGroupIdAsync(int groupId)
        {
            return await _context.CustomerGroups
                .Where(cg => cg.GroupId == groupId)
                .ToListAsync();
        }

        public async Task DeleteAsync(int customerId, int groupId)
        {
            var customerGroup = await _context.CustomerGroups
                .FirstOrDefaultAsync(cg => cg.CustomerId == customerId && cg.GroupId == groupId);

            if (customerGroup != null)
            {
                _context.CustomerGroups.Remove(customerGroup);
                await _context.SaveChangesAsync();
            }
        }
    }
}
