using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderCost;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Implementations.Orders
{
    public class OrderCostService(
            IOrderCostRepository orderCostRepository
            //IOrderService orderService,
            //ICostService costService
            ) : IOrderCostService
    {
        private readonly IOrderCostRepository _orderCostRepository = orderCostRepository;
        //private readonly IOrderService _orderService = orderService;
        //private readonly ICostService _costService = costService;

        public async Task<List<GetOrderCostDto>> GetAllOrderCostsAsync()
        {
            var orderCosts = await _orderCostRepository.GetAllOrderCostsAsync();

            return [.. orderCosts.Select(oc => new GetOrderCostDto
            {
                OrderId = oc.OrderId,
                CostId = oc.CostId,
                AppliedOn = oc.AppliedOn
            })];
        }

        public async Task<List<int>> GetOrderIdsByCostIdAsync(int costId)
        {
            var orderCosts = await _orderCostRepository.GetOrdersByCostIdAsync(costId);
            return [.. orderCosts.Select(oc => oc.OrderId)];
        }

        public async Task<List<int>> GetCostIdsByOrderIdAsync(int orderId)
        {
            var orderCosts = await _orderCostRepository.GetCostsByOrderIdAsync(orderId);
            return [.. orderCosts.Select(oc => oc.CostId)];
        }

        public async Task CreateOrderCostAsync(CreateOrderCostDto orderCostDto)
        {
            //var order = await _orderService.GetOrderByIdAsync(orderCostDto.OrderId);
            //var cost = await _costService.GetCostByIdAsync(orderCostDto.CostId);

            //if (order == null || cost == null)
            //    throw new Exception("Order or Cost not found");

            var orderCost = new OrderCost
            {
                OrderId = orderCostDto.OrderId,
                CostId = orderCostDto.CostId,
                AppliedOn = orderCostDto.AppliedOn
            };

            await _orderCostRepository.CreateOrderCostAsync(orderCost);
        }

        public async Task DeleteOrderCostAsync(int orderId, int costId)
        {
            await _orderCostRepository.DeleteOrderCostAsync(orderId, costId);
        }
    }
}
