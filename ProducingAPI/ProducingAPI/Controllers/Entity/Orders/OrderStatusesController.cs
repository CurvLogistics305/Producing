using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatus;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderStatusesController(IOrderStatusService orderStatusService) : ControllerBase
    {
        private readonly IOrderStatusService _orderStatusService = orderStatusService;

        [HttpGet("{orderStatusId}")]
        public async Task<IActionResult> GetOrderStatusById(int orderStatusId)
        {
            var orderStatus = await _orderStatusService.GetOrderStatusByIdAsync(orderStatusId);

            if (orderStatus == null)
                return NotFound();

            return Ok(orderStatus);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrderStatuses()
        {
            var orderStatuses = await _orderStatusService.GetAllOrderStatusesAsync();
            return Ok(orderStatuses);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderStatus([FromBody] CreateOrderStatusDto orderStatusDto)
        {
            var createdOrderStatusId = await _orderStatusService.CreateOrderStatusAsync(orderStatusDto);
            var createdOrderStatus = await _orderStatusService.GetOrderStatusByIdAsync(createdOrderStatusId);

            return CreatedAtAction(nameof(GetOrderStatusById), new { orderStatusId = createdOrderStatusId }, createdOrderStatus);
        }

        [HttpPut("{orderStatusId}")]
        public async Task<IActionResult> UpdateOrderStatus(int orderStatusId, [FromBody] UpdateOrderStatusDto orderStatusDto)
        {
            await _orderStatusService.UpdateOrderStatusAsync(orderStatusId, orderStatusDto);
            return NoContent();
        }

        [HttpDelete("{orderStatusId}")]
        public async Task<IActionResult> DeleteOrderStatus(int orderStatusId)
        {
            await _orderStatusService.DeleteOrderStatusAsync(orderStatusId);
            return NoContent();
        }
    }
}
