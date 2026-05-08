using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders
{
    public interface IOrderDocumentRepository : IBaseRepository<OrderDocument>
    {
        Task CreateOrderDocumentAsync(OrderDocument orderDocument);
        Task DeleteOrderDocumentAsync(int orderId, int documentId);
        Task<List<OrderDocument>> GetAllOrderDocumentsAsync();
        Task<List<OrderDocument>> GetDocumentsByOrderIdAsync(int orderId);
        Task<OrderDocument> GetOrderDocumentAsync(int orderId, int documentId);
        Task<List<OrderDocument>> GetOrdersByDocumentIdAsync(int documentId);
    }
}
