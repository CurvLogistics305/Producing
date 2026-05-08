using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Factor;
using ProducingAPI.Core.Services.Entities.Interfaces.Factors;

namespace ProducingAPI.Controllers.Entity.Factors
{
    [Route("api/[controller]")]
    [ApiController]
    public class FactorsController : ControllerBase
    {
        private readonly IFactorService _factorService;

        public FactorsController(IFactorService factorService)
        {
            _factorService = factorService;
        }

        [HttpGet("{factorId}")]
        public async Task<IActionResult> GetFactorById(int factorId)
        {
            var factor = await _factorService.GetFactorByIdAsync(factorId);
            return Ok(factor);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFactors()
        {
            var factors = await _factorService.GetAllFactorsAsync();
            return Ok(factors);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFactor([FromBody] CreateFactorDto factorDto)
        {

            var createdFactorId = await _factorService.CreateFactorAsync(factorDto);
            return CreatedAtAction(nameof(GetFactorById), new { factorId = createdFactorId }, factorDto);
        }

        [HttpPut("{factorId}")]
        public async Task<IActionResult> UpdateFactor(int factorId, [FromBody] UpdateFactorDto factorDto)
        {
            await _factorService.UpdateFactorAsync(factorId, factorDto);
            return NoContent();
        }

        [HttpDelete("{factorId}")]
        public async Task<IActionResult> DeleteFactor(int factorId)
        {
            await _factorService.DeleteFactorAsync(factorId);
            return NoContent();
        }
    }
}
