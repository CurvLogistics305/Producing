using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Payments
{
    public class BillingRepository(ApplicationDbContext context) : BaseRepository<Billing>(context), IBillingRepository
    {
        public async Task<ICollection<int>> GetBillingIdsByCustomerIdAsync(int customerId)
        {
            return await _context.Billings
                .Where(b => b.CustomerId == customerId)
                .Select(b => b.BillingId)
                .ToListAsync();
        }

        public async Task<List<Billing>> GetBillingsByCustomerIdAsync(int customerId)
        {
            return await _context.Billings
                .Where(b => b.CustomerId == customerId)
                .ToListAsync();
        }
    }
}
