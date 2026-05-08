using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.PaymentStatus;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;

namespace ProducingAPI.Controllers.Entity.Payments
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentStatusesController(IPaymentStatusService paymentStatusService) : ControllerBase
    {
        private readonly IPaymentStatusService _paymentStatusService = paymentStatusService;

        [HttpGet("{paymentStatusId}")]
        public async Task<IActionResult> GetPaymentStatusById(int paymentStatusId)
        {
            var paymentStatus = await _paymentStatusService.GetPaymentStatusByIdAsync(paymentStatusId);

            if (paymentStatus == null)
                return NotFound();

            return Ok(paymentStatus);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPaymentStatuses()
        {
            var paymentStatuses = await _paymentStatusService.GetAllPaymentStatusesAsync();
            return Ok(paymentStatuses);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePaymentStatus([FromBody] CreatePaymentStatusDto paymentStatusDto)
        {
            var createdPaymentStatusId = await _paymentStatusService.CreatePaymentStatusAsync(paymentStatusDto);
            return CreatedAtAction(nameof(GetPaymentStatusById), new { paymentStatusId = createdPaymentStatusId }, paymentStatusDto);
        }

        [HttpPut("{paymentStatusId}")]
        public async Task<IActionResult> UpdateOrderStatus(int paymentStatusId, [FromBody] UpdatePaymentStatusDto paymentStatusDto)
        {
            await _paymentStatusService.UpdatePaymentStatusAsync(paymentStatusId, paymentStatusDto);
            return NoContent();
        }

        [HttpDelete("{paymentStatusId}")]
        public async Task<IActionResult> DeletePaymentStatus(int paymentStatusId)
        {
            await _paymentStatusService.DeletePaymentStatusAsync(paymentStatusId);
            return NoContent();
        }
    }
}
