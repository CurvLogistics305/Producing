using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Factor.FactorStatus;
using ProducingAPI.Core.Services.Entities.Interfaces.Factors;

namespace ProducingAPI.Controllers.Entity.Factors
{
    [Route("api/[controller]")]
    [ApiController]
    public class FactorStatusesController : ControllerBase
    {
        private readonly IFactorStatusService _factorStatusService;

        public FactorStatusesController(IFactorStatusService factorStatusService)
        {
            _factorStatusService = factorStatusService;
        }

        [HttpGet("{factorStatusId}")]
        public async Task<IActionResult> GetFactorStatusById(int factorStatusId)
        {
            var factorStatus = await _factorStatusService.GetFactorStatusByIdAsync(factorStatusId);
            return Ok(factorStatus);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFactorStatuses()
        {
            var factorStatuses = await _factorStatusService.GetAllFactorStatusesAsync();
            return Ok(factorStatuses);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFactorStatus([FromBody] CreateFactorStatusDto factorStatusDto)
        {
            var createdFactorStatusId = await _factorStatusService.CreateFactorStatusAsync(factorStatusDto);
            return CreatedAtAction(nameof(GetFactorStatusById), new { factorStatusId = createdFactorStatusId }, factorStatusDto);
        }

        [HttpPut("{factorStatusId}")]
        public async Task<IActionResult> UpdateFactorStatus(int factorStatusId, [FromBody] UpdateFactorStatusDto factorStatusDto)
        {
            await _factorStatusService.UpdateFactorStatusAsync(factorStatusId, factorStatusDto);
            return NoContent();
        }

        [HttpDelete("{factorStatusId}")]
        public async Task<IActionResult> DeleteFactorStatus(int factorStatusId)
        {
            await _factorStatusService.DeleteFactorStatusAsync(factorStatusId);
            return NoContent();
        }
    }
}
