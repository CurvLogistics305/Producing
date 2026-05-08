using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Payments;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Payments
{
    public class PaymentRepository(ApplicationDbContext context) : BaseRepository<Payment>(context), IPaymentRepository
    {
        public async Task<List<Payment>> GetByOrderProductIdAsync(int orderProductId)
        {
            return await _context.Payments
                .Where(p => p.OrderProductId == orderProductId)
                .OrderBy(p => p.PaidDate)
                .ToListAsync();
        }

        public async Task AddPaymentAsync(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
        }

        public async Task ReassignOrderProductAsync(int oldOrderProductId, int newOrderProductId)
        {
            var payments = await _context.Payments
                .Where(p => p.OrderProductId == oldOrderProductId)
                .ToListAsync();

            foreach (var p in payments)
                p.OrderProductId = newOrderProductId;

            await _context.SaveChangesAsync();
        }
    }
}
