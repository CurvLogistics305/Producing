using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShipment;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Core.Services.Entities.LookUps.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Implementations.Orders
{
    public class OrderShipmentService(
                IOrderShipmentRepository orderShipmentRepository,
                IOrderLookupService orderLookupService,
                IShipmentService shipmentService) : IOrderShipmentService
    {
        private readonly IOrderShipmentRepository _orderShipmentRepository = orderShipmentRepository;
        private readonly IOrderLookupService _orderLookUpService = orderLookupService;
        private readonly IShipmentService _shipmentService = shipmentService;

        public async Task<GetOrderShipmentDto> GetOrderShipmentAsync(int orderId, int shipmentId)
        {
            var orderShipment = await _orderShipmentRepository.GetOrderShipmentAsync(orderId, shipmentId) ??
                throw new Exception("Order-Shipment relationship not found");

            return new GetOrderShipmentDto
            {
                OrderId = orderShipment.OrderId,
                ShipmentId = orderShipment.ShipmentId
            };
        }

        public async Task<List<GetOrderShipmentDto>> GetAllOrderShipmentsAsync()
        {
            var orderShipments = await _orderShipmentRepository.GetAllOrderShipmentsAsync();

            return [.. orderShipments.Select(os => new GetOrderShipmentDto
            {
                OrderId = os.OrderId,
                ShipmentId = os.ShipmentId
            })];
        }

        //NOTE: noshta me ja ndrru emnin get OrderIds, kjo metod kthen OrderIds
        //tvyn me shku te OrderService -> getById()
        public async Task<List<int>> GetOrdersByShipmentIdAsync(int shipmentId)
        {
            var orderShipments = await _orderShipmentRepository.GetOrdersByShipmentIdAsync(shipmentId);
            return [.. orderShipments.Select(os => os.OrderId)];
        }

        public async Task<List<int>> GetShipmentsByOrderIdAsync(int orderId)
        {
            var orderShipments = await _orderShipmentRepository.GetShipmentsByOrderIdAsync(orderId);
            return [.. orderShipments.Select(os => os.ShipmentId)];
        }

        public async Task CreateOrderShipmentAsync(CreateOrderShipmentDto orderShipmentDto)
        {
            var order = await _orderLookUpService.GetOrderDtoByIdAsync(orderShipmentDto.OrderId);
            var shipment = await _shipmentService.GetShipmentByIdAsync(orderShipmentDto.ShipmentId);

            if (order == null || shipment == null)
                throw new Exception("Order or Shipment not found");

            var orderShipment = new OrderShipment
            {
                OrderId = orderShipmentDto.OrderId,
                ShipmentId = orderShipmentDto.ShipmentId
            };

            await _orderShipmentRepository.CreateOrderShipmentAsync(orderShipment);
        }

        public async Task DeleteOrderShipmentAsync(int orderId, int shipmentId)
        {
            await _orderShipmentRepository.DeleteOrderShipmentAsync(orderId, shipmentId);
        }
    }
}
