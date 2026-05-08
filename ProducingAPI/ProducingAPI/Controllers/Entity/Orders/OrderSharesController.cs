using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShare;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderSharesController(IOrderShareService orderShareService) : ControllerBase
    {
        private readonly IOrderShareService _orderShareService = orderShareService;

        // -------------------------
        // GET: by order
        // -------------------------
        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetByOrderId(int orderId)
        {
            try
            {
                var shares = await _orderShareService.GetByOrderIdAsync(orderId);
                return Ok(shares);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // -------------------------
        // GET: by user
        // -------------------------
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(string userId)
        {
            try
            {
                var shares = await _orderShareService.GetByUserIdAsync(userId);
                return Ok(shares);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // -------------------------
        // POST: create / replace shares
        // -------------------------
        [HttpPost]
        public async Task<IActionResult> CreateOrReplace([FromBody] CreateOrderSharesDto dto)
        {
            try
            {
                await _orderShareService.ReplaceOrderSharesAsync(dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // -------------------------
        // DELETE: remove all shares for order
        // -------------------------
        [HttpDelete("order/{orderId}")]
        public async Task<IActionResult> DeleteByOrderId(int orderId)
        {
            try
            {
                await _orderShareService.DeleteByOrderIdAsync(orderId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
