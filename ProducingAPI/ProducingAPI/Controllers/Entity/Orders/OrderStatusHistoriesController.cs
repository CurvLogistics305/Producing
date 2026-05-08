using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatusHistory;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderStatusHistoriesController(IOrderStatusHistoryService orderStatusHistoryService) : ControllerBase
    {
        private readonly IOrderStatusHistoryService _orderStatusHistoryService = orderStatusHistoryService;

        // GET: api/OrderStatusHistory/5
        [HttpGet("{orderStatusHistoryId}")]
        public async Task<IActionResult> GetOrderStatusHistoryById(int orderStatusHistoryId)
        {
            try
            {
                var orderStatusHistory = await _orderStatusHistoryService.GetOrderStatusHistoryByIdAsync(orderStatusHistoryId);
                return Ok(orderStatusHistory);
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }

        // POST: api/OrderStatusHistory
        [HttpPost]
        public async Task<IActionResult> CreateOrderStatusHistory([FromBody] CreateOrderStatusHistoryDto orderStatusHistoryDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdHistoryId = await _orderStatusHistoryService.CreateOrderStatusHistoryAsync(orderStatusHistoryDto);
                return CreatedAtAction(nameof(GetOrderStatusHistoryById), new { orderStatusHistoryId = createdHistoryId }, orderStatusHistoryDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        //PUT: api/OrderStatusHistory/5
        [HttpPut("{orderStatusHistoryId}")]
        public async Task<IActionResult> UpdateOrderStatusHistory(int orderStatusHistoryId, [FromBody] UpdateOrderStatusHistoryDto orderStatusHistoryDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _orderStatusHistoryService.UpdateOrderStatusHistoryAsync(orderStatusHistoryId, orderStatusHistoryDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        // DELETE: api/OrderStatusHistory/5
        [HttpDelete("{orderStatusHistoryId}")]
        public async Task<IActionResult> DeleteOrderStatusHistory(int orderStatusHistoryId)
        {
            try
            {
                await _orderStatusHistoryService.DeleteOrderStatusHistoryAsync(orderStatusHistoryId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }

        // GET: api/OrderStatusHistory/by-order/5
        [HttpGet("by-order/{orderId}")]
        public async Task<IActionResult> GetOrderStatusHistoryByOrderId(int orderId)
        {
            var orderStatusHistories = await _orderStatusHistoryService.GetOrderStatusHistoryByOrderIdAsync(orderId);

            if (orderStatusHistories == null || orderStatusHistories.Count == 0)
                return Ok(new List<GetOrderStatusHistoryDto>());

            return Ok(orderStatusHistories);
        }
    }
}
