using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Withdrawal;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Withdrawals;

namespace ProducingAPI.Controllers.Entity.Offers.Withdrawals
{
    [Route("api/[controller]")]
    [ApiController]
    public class WithdrawalsController : ControllerBase
    {
        private readonly IWithdrawalService _withdrawalService;

        public WithdrawalsController(IWithdrawalService withdrawalService)
        {
            _withdrawalService = withdrawalService;
        }

        [HttpGet("{withdrawalId}")]
        public async Task<IActionResult> GetWithdrawalById(int withdrawalId)
        {
            var withdrawal = await _withdrawalService.GetWithdrawalByIdAsync(withdrawalId);

            if (withdrawal == null)
                return NotFound();

            return Ok(withdrawal);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllWithdrawals()
        {
            var withdrawals = await _withdrawalService.GetAllWithdrawalsAsync();
            return Ok(withdrawals);
        }

        [HttpPost]
        public async Task<IActionResult> CreateWithdrawal([FromBody] CreateWithdrawalDto withdrawalDto)
        {
            var createdWithdrawalId = await _withdrawalService.CreateWithdrawalAsync(withdrawalDto);
            return CreatedAtAction(nameof(GetWithdrawalById), new { withdrawalId = createdWithdrawalId }, withdrawalDto);
        }

        [HttpPut("{withdrawalId}")]
        public async Task<IActionResult> UpdateWithdrawal(int withdrawalId, [FromBody] UpdateWithdrawalDto withdrawalDto)
        {
            await _withdrawalService.UpdateWithdrawalAsync(withdrawalId, withdrawalDto);
            return NoContent();
        }

        [HttpDelete("{withdrawalId}")]
        public async Task<IActionResult> DeleteWithdrawal(int withdrawalId)
        {
            await _withdrawalService.DeleteWithdrawalAsync(withdrawalId);
            return NoContent();
        }
    }
}
