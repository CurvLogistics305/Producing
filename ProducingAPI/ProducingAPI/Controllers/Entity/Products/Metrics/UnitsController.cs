using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Unit;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;

namespace ProducingAPI.Controllers.Entity.Products.Metrics
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitsController(IUnitService unitService) : ControllerBase
    {
        private readonly IUnitService _unitService = unitService;

        [HttpGet("{unitId}")]
        public async Task<IActionResult> GetUnitById(int unitId)
        {
            var unit = await _unitService.GetUnitByIdAsync(unitId);

            if (unit == null)
                return NotFound();

            return Ok(unit);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUnits()
        {
            var units = await _unitService.GetAllUnitsAsync();
            return Ok(units);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUnit([FromBody] CreateUnitDto unitDto)
        {
            var createdUnitId = await _unitService.CreateUnitAsync(unitDto);
            var createdUnit = await _unitService.GetUnitByIdAsync(createdUnitId);
            return CreatedAtAction(nameof(GetUnitById), new { unitId = createdUnitId }, createdUnit);
        }

        [HttpPut("{unitId}")]
        public async Task<IActionResult> UpdateUnit(int unitId, [FromBody] UpdateUnitDto unitDto)
        {
            await _unitService.UpdateUnitAsync(unitId, unitDto);
            return NoContent();
        }

        [HttpDelete("{unitId}")]
        public async Task<IActionResult> DeleteUnit(int unitId)
        {
            await _unitService.DeleteUnitAsync(unitId);
            return NoContent();
        }
    }
}
