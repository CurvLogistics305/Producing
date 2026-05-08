using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Customers;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Customers
{
    public class CustomerCustomerRoleRepository(ApplicationDbContext context) : BaseRepository<CustomerCustomerRole>(context), ICustomerCustomerRoleRepository
    {
        public async Task<CustomerCustomerRole?> GetAsync(int customerId, int roleId)
        {
            return await _context.CustomerCustomerRoles
                .Include(cr => cr.Customer)
                .Include(cr => cr.Role)
                .FirstOrDefaultAsync(cr => cr.CustomerId == customerId && cr.CustomerRoleId == roleId);
        }

        public async Task<List<CustomerCustomerRole>> GetRolesByCustomerIdAsync(int customerId)
        {
            return await _context.CustomerCustomerRoles
                .Include(cr => cr.Role)
                .Where(cr => cr.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<List<CustomerCustomerRole>> GetCustomersByRoleIdAsync(int roleId)
        {
            return await _context.CustomerCustomerRoles
                .Include(cr => cr.Customer)
                .Where(cr => cr.CustomerRoleId == roleId)
                .ToListAsync();
        }

        public async Task DeleteAsync(int customerId, int roleId)
        {
            var entity = await GetAsync(customerId, roleId);
            if (entity != null)
            {
                _context.CustomerCustomerRoles.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
