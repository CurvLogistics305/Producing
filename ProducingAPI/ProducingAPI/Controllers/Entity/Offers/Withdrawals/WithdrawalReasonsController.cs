using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Withdrawal.WithdrawalReason;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Withdrawals;

namespace ProducingAPI.Controllers.Entity.Offers.Withdrawals
{
    [Route("api/[controller]")]
    [ApiController]
    public class WithdrawalReasonsController : ControllerBase
    {
        private readonly IWithdrawalReasonService _withdrawalReasonService;

        public WithdrawalReasonsController(IWithdrawalReasonService withdrawalReasonService)
        {
            _withdrawalReasonService = withdrawalReasonService;
        }

        [HttpGet("{withdrawalReasonId}")]
        public async Task<IActionResult> GetWithdrawalReasonById(int withdrawalReasonId)
        {
            var withdrawalReason = await _withdrawalReasonService.GetWithdrawalReasonByIdAsync(withdrawalReasonId);

            if (withdrawalReason == null)
                return NotFound();

            return Ok(withdrawalReason);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllWithdrawalReasons()
        {
            var withdrawalReasons = await _withdrawalReasonService.GetAllWithdrawalReasonsAsync();
            return Ok(withdrawalReasons);
        }

        [HttpPost]
        public async Task<IActionResult> CreateWithdrawalReason([FromBody] CreateWithdrawalReasonDto withdrawalReasonDto)
        {
            var createdWithdrawalReasonId = await _withdrawalReasonService.CreateWithdrawalReasonAsync(withdrawalReasonDto);
            return CreatedAtAction(nameof(GetWithdrawalReasonById), new { withdrawalReasonId = createdWithdrawalReasonId }, withdrawalReasonDto);
        }

        [HttpPut("{withdrawalReasonId}")]
        public async Task<IActionResult> UpdateWithdrawalReason(int withdrawalReasonId, [FromBody] UpdateWithdrawalReasonDto withdrawalReasonDto)
        {
            await _withdrawalReasonService.UpdateWithdrawalReasonAsync(withdrawalReasonId, withdrawalReasonDto);
            return NoContent();
        }

        [HttpDelete("{withdrawalReasonId}")]
        public async Task<IActionResult> DeleteWithdrawalReason(int withdrawalReasonId)
        {
            await _withdrawalReasonService.DeleteWithdrawalReasonAsync(withdrawalReasonId);
            return NoContent();
        }
    }
}
