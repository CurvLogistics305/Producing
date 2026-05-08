using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Billing;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;

namespace ProducingAPI.Controllers.Entity.Payments
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillingsController(IBillingService billingService) : ControllerBase
    {
        private readonly IBillingService _billingService = billingService;

        [HttpGet("{billingId}")]
        public async Task<IActionResult> GetBillingById(int billingId)
        {
            var billing = await _billingService.GetBillingByIdAsync(billingId);

            if (billing == null)
                return NotFound();

            return Ok(billing);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBillings()
        {
            var billings = await _billingService.GetAllBillingsAsync();
            return Ok(billings);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBilling([FromBody] CreateBillingDto billingDto)
        {
            var createdBillingId = await _billingService.CreateBillingAsync(billingDto);
            return CreatedAtAction(nameof(GetBillingById), new { billingId = createdBillingId }, billingDto);
        }

        [HttpPut("{billingId}")]
        public async Task<IActionResult> UpdateBilling(int billingId, [FromBody] UpdateBillingDto billingDto)
        {
            await _billingService.UpdateBillingAsync(billingId, billingDto);
            return NoContent();
        }

        [HttpDelete("{billingId}")]
        public async Task<IActionResult> DeleteBilling(int billingId)
        {
            await _billingService.DeleteBillingAsync(billingId);
            return NoContent();
        }

        [HttpGet("ids-by-customerId/{customerId}")]
        public async Task<IActionResult> GetBillingIdsByCustomerId(int customerId)
        {
            var billingIds = await _billingService.GetBillingIdsByCustomerIdAsync(customerId);

            if (billingIds == null || billingIds.Count == 0)
                return Ok("SHTIN TDHANA PIDHNANE TANI");

            return Ok(billingIds);
        }

        [HttpGet("by-customerId/{customerId}")]
        public async Task<IActionResult> GetBillingsByCustomerId(int customerId)
        {
            var billings = await _billingService.GetBillingsByCustomerIdAsync(customerId);

            if (billings == null || billings.Count == 0)
                return NotFound();

            return Ok(billings);
        }
    }
}
