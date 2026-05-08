using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Fee;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;

namespace ProducingAPI.Controllers.Entity.Payments
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeesController(IFeeService feeService) : ControllerBase
    {
        private readonly IFeeService _feeService = feeService;

        [HttpGet("{feeId}")]
        public async Task<IActionResult> GetFeeById(int feeId)
        {
            var fee = await _feeService.GetFeeByIdAsync(feeId);

            if (fee == null)
                return NotFound();

            return Ok(fee);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFees()
        {
            var fees = await _feeService.GetAllFeesAsync();
            return Ok(fees);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFee([FromBody] CreateFeeDto feeDto)
        {
            var createdFeeId = await _feeService.CreateFeeAsync(feeDto);
            return CreatedAtAction(nameof(GetFeeById), new { feeId = createdFeeId }, feeDto);
        }

        [HttpPut("{feeId}")]
        public async Task<IActionResult> UpdateFee(int feeId, [FromBody] UpdateFeeDto feeDto)
        {
            await _feeService.UpdateFeeAsync(feeId, feeDto);
            return NoContent();
        }

        [HttpDelete("{feeId}")]
        public async Task<IActionResult> DeleteFee(int feeId)
        {
            await _feeService.DeleteFeeAsync(feeId);
            return NoContent();
        }

        // GET: api/Fees/by-payment/paymentId}
        [HttpGet("by-payment/{paymentId}")]
        public async Task<IActionResult> GetFeesByPaymentId(int paymentId)
        {
            var fees = await _feeService.GetFeesByPaymentIdAsync(paymentId);

            if (fees == null || fees.Count == 0)
                return NotFound();

            return Ok(fees);
        }
    }
}
