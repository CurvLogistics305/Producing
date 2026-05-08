using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.TotalSegmentValue;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class TotalSegmentValuesController : ControllerBase
    {
        private readonly ITotalSegmentValueService _totalSegmentValueService;

        public TotalSegmentValuesController(ITotalSegmentValueService totalSegmentValueService)
        {
            _totalSegmentValueService = totalSegmentValueService;
        }

        [HttpGet("{totalSegmentValueId}")]
        public async Task<IActionResult> GetTotalSegmentValueById(int totalSegmentValueId)
        {
            var totalSegmentValue = await _totalSegmentValueService.GetTotalSegmentValueByIdAsync(totalSegmentValueId);

            if (totalSegmentValue == null)
                return NotFound();

            return Ok(totalSegmentValue);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTotalSegmentValues()
        {
            var totalSegmentValues = await _totalSegmentValueService.GetAllTotalSegmentValuesAsync();
            return Ok(totalSegmentValues);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTotalSegmentValue([FromBody] CreateTotalSegmentValueDto totalSegmentValueDto)
        {
            var createdTotalSegmentValueId = await _totalSegmentValueService.CreateTotalSegmentValueAsync(totalSegmentValueDto);
            return CreatedAtAction(nameof(GetTotalSegmentValueById), new { totalSegmentValueId = createdTotalSegmentValueId }, totalSegmentValueDto);
        }

        [HttpPut("{totalSegmentValueId}")]
        public async Task<IActionResult> UpdateTotalSegmentValue(int totalSegmentValueId, [FromBody] UpdateTotalSegmentValueDto totalSegmentValueDto)
        {
            await _totalSegmentValueService.UpdateTotalSegmentValueAsync(totalSegmentValueId, totalSegmentValueDto);
            return NoContent();
        }

        [HttpDelete("{totalSegmentValueId}")]
        public async Task<IActionResult> DeleteTotalSegmentValue(int totalSegmentValueId)
        {
            await _totalSegmentValueService.DeleteTotalSegmentValueAsync(totalSegmentValueId);
            return NoContent();
        }
    }
}
