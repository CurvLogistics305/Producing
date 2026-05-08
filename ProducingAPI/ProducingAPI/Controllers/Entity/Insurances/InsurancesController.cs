using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Insurances;
using ProducingAPI.Core.Services.Entities.Interfaces.Insurances;

namespace ProducingAPI.Controllers.Entity.Insurances
{
    [Route("api/[controller]")]
    [ApiController]
    public class InsurancesController : ControllerBase
    {
        private readonly IInsuranceService _insuranceService;

        public InsurancesController(IInsuranceService insuranceService)
        {
            _insuranceService = insuranceService;
        }

        [HttpGet("{insuranceId}")]
        public async Task<IActionResult> GetInsuranceById(string insuranceId)
        {
            var insurance = await _insuranceService.GetInsuranceByIdAsync(insuranceId);

            if (insurance == null)
                return NotFound();

            return Ok(insurance);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInsurances()
        {
            var insurances = await _insuranceService.GetAllInsurancesAsync();
            return Ok(insurances);
        }

        [HttpPost]
        public async Task<IActionResult> CreateInsurance([FromBody] CreateInsuranceDto insuranceDto)
        {
            await _insuranceService.CreateInsuranceAsync(insuranceDto);
            return CreatedAtAction(nameof(GetInsuranceById), new { insuranceId = insuranceDto.InsuranceType }, insuranceDto);
        }

        [HttpPut("{insuranceId}")]
        public async Task<IActionResult> UpdateInsurance(string insuranceId, [FromBody] UpdateInsuranceDto insuranceDto)
        {
            await _insuranceService.UpdateInsuranceAsync(insuranceId, insuranceDto);
            return NoContent();
        }

        [HttpDelete("{insuranceId}")]
        public async Task<IActionResult> DeleteInsurance(string insuranceId)
        {
            await _insuranceService.DeleteInsuranceAsync(insuranceId);
            return NoContent();
        }
    }
}
