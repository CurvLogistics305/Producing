using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RateRangeType;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;

namespace ProducingAPI.Controllers.Entity.Shipments.Routes
{
    [ApiController]
    [Route("api/[controller]")]
    public class RateRangeTypesController : ControllerBase
    {
        private readonly IRateRangeTypeService _rateRangeTypeService;

        public RateRangeTypesController(IRateRangeTypeService rateRangeTypeService)
        {
            _rateRangeTypeService = rateRangeTypeService;
        }

        [HttpGet("{rateRangeTypeId}")]
        public async Task<IActionResult> GetRateRangeTypeById(int rateRangeTypeId)
        {
            var rateRangeType = await _rateRangeTypeService.GetRateRangeTypeByIdAsync(rateRangeTypeId);

            if (rateRangeType == null)
                return NotFound();

            return Ok(rateRangeType);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRateRangeTypes()
        {
            var rateRangeTypes = await _rateRangeTypeService.GetAllRateRangeTypesAsync();
            return Ok(rateRangeTypes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRateRangeType([FromBody] CreateRateRangeTypeDto rateRangeTypeDto)
        {
            var createdRateRangeTypeId = await _rateRangeTypeService.CreateRateRangeTypeAsync(rateRangeTypeDto);
            return CreatedAtAction(nameof(GetRateRangeTypeById), new { rateRangeTypeId = createdRateRangeTypeId }, rateRangeTypeDto);
        }

        [HttpPut("{rateRangeTypeId}")]
        public async Task<IActionResult> UpdateRateRangeType(int rateRangeTypeId, [FromBody] UpdateRateRangeTypeDto rateRangeTypeDto)
        {
            await _rateRangeTypeService.UpdateRateRangeTypeAsync(rateRangeTypeId, rateRangeTypeDto);
            return NoContent();
        }

        [HttpDelete("{rateRangeTypeId}")]
        public async Task<IActionResult> DeleteRateRangeType(int rateRangeTypeId)
        {
            await _rateRangeTypeService.DeleteRateRangeTypeAsync(rateRangeTypeId);
            return NoContent();
        }
    }
}
