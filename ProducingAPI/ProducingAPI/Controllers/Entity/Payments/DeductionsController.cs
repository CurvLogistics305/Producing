using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Deduction;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;

namespace ProducingAPI.Controllers.Entity.Payments
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeductionsController : ControllerBase
    {
        private readonly IDeductionService _deductionService;

        public DeductionsController(IDeductionService deductionService)
        {
            _deductionService = deductionService;
        }

        [HttpGet("{deductionId}")]
        public async Task<IActionResult> GetDeductionById(int deductionId)
        {
            var deduction = await _deductionService.GetDeductionByIdAsync(deductionId);

            if (deduction == null)
                return NotFound();

            return Ok(deduction);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDeductions()
        {
            var deductions = await _deductionService.GetAllDeductionsAsync();
            return Ok(deductions);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDeduction([FromBody] CreateDeductionDto deductionDto)
        {
            var createdDeductionId = await _deductionService.CreateDeductionAsync(deductionDto);
            return CreatedAtAction(nameof(GetDeductionById), new { deductionId = createdDeductionId }, deductionDto);
        }

        [HttpPut("{deductionId}")]
        public async Task<IActionResult> UpdateDeduction(int deductionId, [FromBody] UpdateDeductionDto deductionDto)
        {
            await _deductionService.UpdateDeductionAsync(deductionId, deductionDto);
            return NoContent();
        }

        [HttpDelete("{deductionId}")]
        public async Task<IActionResult> DeleteDeduction(int deductionId)
        {
            await _deductionService.DeleteDeductionAsync(deductionId);
            return NoContent();
        }
    }
}
