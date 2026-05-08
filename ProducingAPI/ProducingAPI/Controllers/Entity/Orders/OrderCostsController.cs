using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderCost;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderCostsController(IOrderCostService orderCostService) : ControllerBase
    {
        private readonly IOrderCostService _orderCostService = orderCostService;

        [HttpGet]
        public async Task<IActionResult> GetAllOrderCosts()
        {
            var orderCosts = await _orderCostService.GetAllOrderCostsAsync();
            return Ok(orderCosts);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderCost([FromBody] CreateOrderCostDto orderCostDto)
        {
            await _orderCostService.CreateOrderCostAsync(orderCostDto);
            return CreatedAtAction(nameof(GetAllOrderCosts), null);
        }

        [HttpDelete("{orderId}/{costId}")]
        public async Task<IActionResult> DeleteOrderCost(int orderId, int costId)
        {
            await _orderCostService.DeleteOrderCostAsync(orderId, costId);
            return NoContent();
        }

        [HttpGet("by-order/{orderId}")]
        public async Task<IActionResult> GetCostsByOrderId(int orderId)
        {
            var costIds = await _orderCostService.GetCostIdsByOrderIdAsync(orderId);
            return Ok(costIds);
        }

        [HttpGet("by-cost/{costId}")]
        public async Task<IActionResult> GetOrdersByCostId(int costId)
        {
            var orderIds = await _orderCostService.GetOrderIdsByCostIdAsync(costId);
            return Ok(orderIds);
        }
    }
}
