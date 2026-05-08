using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderAuditLog;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderAuditLogsController(IOrderAuditLogService service) : ControllerBase
    {
        private readonly IOrderAuditLogService _service = service;

        [HttpGet("by-order/{orderId}")]
        public async Task<IActionResult> GetByOrder(int orderId)
        {
            var logs = await _service.GetByOrderIdAsync(orderId);
            return Ok(logs);
        }

        [HttpPost("batch")]
        public async Task<IActionResult> BatchCreate([FromBody] BatchCreateOrderAuditLogDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _service.BatchCreateAsync(dto);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }
    }
}
