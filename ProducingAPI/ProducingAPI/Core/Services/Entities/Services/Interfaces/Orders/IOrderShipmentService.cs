using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShipment;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Orders
{
    public interface IOrderShipmentService
    {
        Task CreateOrderShipmentAsync(CreateOrderShipmentDto orderShipmentDto);
        Task DeleteOrderShipmentAsync(int orderId, int shipmentId);
        Task<List<GetOrderShipmentDto>> GetAllOrderShipmentsAsync();
        Task<List<int>> GetOrdersByShipmentIdAsync(int shipmentId);
        Task<GetOrderShipmentDto> GetOrderShipmentAsync(int orderId, int shipmentId);
        Task<List<int>> GetShipmentsByOrderIdAsync(int orderId);
    }
}
