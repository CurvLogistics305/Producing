using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Payments
{
    public class FeeRepository(ApplicationDbContext context) : BaseRepository<Fee>(context), IFeeRepository
    {
        //Additional
        public async Task<List<Fee>> GetByPaymentIdAsync(int paymentId)
        {
            return await _context.Fees
                .Where(f => f.PaymentId == paymentId)
                .ToListAsync();
        }
    }
}
