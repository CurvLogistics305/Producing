using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderPhytoCertificate;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderPhytoCertificatesController(IOrderPhytoCertificateService service) : ControllerBase
    {
        private readonly IOrderPhytoCertificateService _service = service;

        [HttpGet("by-order/{orderId}")]
        public async Task<IActionResult> GetByOrder(int orderId)
        {
            var cert = await _service.GetByOrderIdAsync(orderId);
            return Ok(cert);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderPhytoCertificateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var id = await _service.CreateAsync(dto);
                return Ok(id);
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        [HttpPut("{certificateId}")]
        public async Task<IActionResult> Update(int certificateId, [FromBody] UpdateOrderPhytoCertificateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _service.UpdateAsync(certificateId, dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }
    }
}
