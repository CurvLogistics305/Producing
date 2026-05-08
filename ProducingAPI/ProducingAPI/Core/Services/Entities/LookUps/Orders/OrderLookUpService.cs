using ProducingAPI.Core.Domain.DTOs.Entities.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.LookUps.Orders
{
    public class OrderLookupService(
        IOrderRepository orderRepository, 
        IOrderCostService orderCostService, 
        IOrderRouteService orderRouteService)
        : IOrderLookupService
    {
        private readonly IOrderCostService _orderCostService = orderCostService;
        private readonly IOrderRouteService _orderRouteService = orderRouteService;

        public async Task<GetOrderDto> GetOrderDtoByIdAsync(int orderId)
        {
            var order = await orderRepository.GetByIdAsync(orderId) ?? throw new Exception("Order not found");

            var costIds = await _orderCostService.GetCostIdsByOrderIdAsync(orderId);
            var routeIds = await _orderRouteService.GetRouteIdsByOrderIdAsync(orderId);

            return new GetOrderDto
            {
                OrderId = order.OrderId,
                ShipDate = order.ShipDate,
                CustomId = order.CustomId,
                //IsParentOrder = order.IsParentOrder,
                //ParentOrderId = order.ParentOrderId,
                //OrderTypeId = order.OrderTypeId,
                OrderStatusId = order.OrderStatusId,
                PaymentTerms = order.PaymentTerms,
                Phase = order.Phase,
                LineItemNumberCounter = order.LineItemNumberCounter,

                CreatedById = order.CreatedById,
                UpdatedById = order.UpdatedById,
                CreatedDate = order.CreatedDate,
                LastUpdatedOn = order.LastUpdatedOn,

                BuyerCustomerId = order.BuyerCustomerId,
                //ShipperVendorCustomerId = order.ShipperVendorCustomerId,
                GrowerCustomerId = order.GrowerCustomerId,

                CarrierId = order.CarrierId,
                //VendorId = order.VendorId,
                //DirectionId = order.DirectionId,
                OriginId = order.OriginId,
                DestinationId = order.DestinationId,
                //StartDate = order.StartDate,
                //EndDate = order.EndDate,
                ShipmentCount = order.ShipmentCount,
                PickUpId = order.PickUpId,
                DeliveryId = order.DeliveryId,
                TotalMiles = order.TotalMiles,
                TotalCost = order.TotalCost,
                //LaneId = order.LaneId,
                //Fetch services
                //NOTE: Productet vijn prej OrderProduct tash
                //ProductIds = order.Products.Select(p => p.ProductId).ToList(),
                CostIds = costIds,//[.. order.Costs.Select(c => c.CostId)],
                RouteIds = routeIds,
                //NOTE: Shipments vijn prej OrderShipment tash
                //ShipmentIds = order.Shipments.Select(s => s.ShipmentId).ToList(),
                //DriverIds = order.Drivers.Select(d => d.DriverId).ToList(),
                //EquipmentIds = [.. order.Equipments.Select(e => e.EquipmentId)]
            };
        }

        public async Task<Order> GetOrderEntityByIdAsync(int orderId)
        {
            return await orderRepository.GetByIdAsync(orderId)
                ?? throw new Exception("Order not found");
        }

        public async Task<bool> OrderExistsAsync(int orderId)
        {
            return await orderRepository.GetByIdAsync(orderId) is not null;
        }
    }
}
