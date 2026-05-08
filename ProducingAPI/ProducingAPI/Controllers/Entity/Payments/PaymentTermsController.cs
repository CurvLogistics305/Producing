using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.PaymentTerm;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;

namespace ProducingAPI.Controllers.Entity.Payments
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentTermsController(IPaymentTermService paymentTermService) : ControllerBase
    {
        private readonly IPaymentTermService _paymentTermService = paymentTermService;

        [HttpGet("{paymentTermId}")]
        public async Task<IActionResult> GetPaymentTermById(int paymentTermId)
        {
            var paymentTerm = await _paymentTermService.GetPaymentTermByIdAsync(paymentTermId);

            if (paymentTerm == null)
                return NotFound();

            return Ok(paymentTerm);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPaymentTerms()
        {
            var paymentTerms = await _paymentTermService.GetAllPaymentTermsAsync();
            return Ok(paymentTerms);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePaymentTerm([FromBody] CreatePaymentTermDto paymentTermDto)
        {
            var createdPaymentTermId = await _paymentTermService.CreatePaymentTermAsync(paymentTermDto);
            return CreatedAtAction(nameof(GetPaymentTermById), new { paymentTermId = createdPaymentTermId }, paymentTermDto);
        }

        [HttpPut("{paymentTermId}")]
        public async Task<IActionResult> UpdatePaymentTerm(int paymentTermId, [FromBody] UpdatePaymentTermDto paymentTermDto)
        {
            await _paymentTermService.UpdatePaymentTermAsync(paymentTermId, paymentTermDto);
            return NoContent();
        }

        [HttpDelete("{paymentTermId}")]
        public async Task<IActionResult> DeletePaymentTerm(int paymentTermId)
        {
            await _paymentTermService.DeletePaymentTermAsync(paymentTermId);
            return NoContent();
        }
    }
}
