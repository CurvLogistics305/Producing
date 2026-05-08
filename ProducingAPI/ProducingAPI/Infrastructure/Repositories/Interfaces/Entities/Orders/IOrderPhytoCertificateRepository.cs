using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders
{
    public interface IOrderPhytoCertificateRepository : IBaseRepository<OrderPhytoCertificate>
    {
        Task<OrderPhytoCertificate?> GetByOrderIdAsync(int orderId);
    }
}
