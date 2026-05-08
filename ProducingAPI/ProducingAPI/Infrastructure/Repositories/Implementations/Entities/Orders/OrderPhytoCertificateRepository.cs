using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Orders
{
    public class OrderPhytoCertificateRepository(ApplicationDbContext context) : BaseRepository<OrderPhytoCertificate>(context), IOrderPhytoCertificateRepository
    {
        public async Task<OrderPhytoCertificate?> GetByOrderIdAsync(int orderId)
        {
            return await _context.OrderPhytoCertificates
                .FirstOrDefaultAsync(x => x.OrderId == orderId);
        }
    }
}
