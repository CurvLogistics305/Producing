using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders
{
    public interface IOrderShipmentRepository : IBaseRepository<OrderShipment>
    {
        Task CreateOrderShipmentAsync(OrderShipment orderShipment);
        Task DeleteOrderShipmentAsync(int orderId, int shipmentId);
        Task<List<OrderShipment>> GetAllOrderShipmentsAsync();
        Task<List<OrderShipment>> GetOrdersByShipmentIdAsync(int shipmentId);
        Task<OrderShipment> GetOrderShipmentAsync(int orderId, int shipmentId);
        Task<List<OrderShipment>> GetShipmentsByOrderIdAsync(int orderId);
    }
}
