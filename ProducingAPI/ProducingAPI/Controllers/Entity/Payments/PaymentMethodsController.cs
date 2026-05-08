using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.PaymentMethod;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;

namespace ProducingAPI.Controllers.Entity.Payments
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentMethodsController : ControllerBase
    {
        private readonly IPaymentMethodService _paymentMethodService;

        public PaymentMethodsController(IPaymentMethodService paymentMethodService)
        {
            _paymentMethodService = paymentMethodService;
        }

        [HttpGet("{paymentMethodId}")]
        public async Task<IActionResult> GetPaymentMethodById(int paymentMethodId)
        {
            var paymentMethod = await _paymentMethodService.GetPaymentMethodByIdAsync(paymentMethodId);

            if (paymentMethod == null)
                return NotFound();

            return Ok(paymentMethod);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPaymentMethods()
        {
            var paymentMethods = await _paymentMethodService.GetAllPaymentMethodsAsync();
            return Ok(paymentMethods);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePaymentMethod([FromBody] CreatePaymentMethodDto paymentMethodDto)
        {
            var createdPaymentMethodId = await _paymentMethodService.CreatePaymentMethodAsync(paymentMethodDto);
            return CreatedAtAction(nameof(GetPaymentMethodById), new { paymentMethodId = createdPaymentMethodId }, paymentMethodDto);
        }

        [HttpPut("{paymentMethodId}")]
        public async Task<IActionResult> UpdatePaymentMethod(int paymentMethodId, [FromBody] UpdatePaymentMethodDto paymentMethodDto)
        {
            await _paymentMethodService.UpdatePaymentMethodAsync(paymentMethodId, paymentMethodDto);
            return NoContent();
        }

        [HttpDelete("{paymentMethodId}")]
        public async Task<IActionResult> DeletePaymentMethod(int paymentMethodId)
        {
            await _paymentMethodService.DeletePaymentMethodAsync(paymentMethodId);
            return NoContent();
        }
    }
}
