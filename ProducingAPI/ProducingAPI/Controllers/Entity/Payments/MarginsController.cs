using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Margin;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;

namespace ProducingAPI.Controllers.Entity.Payments
{
    [Route("api/[controller]")]
    [ApiController]
    public class MarginsController : ControllerBase
    {
        private readonly IMarginService _marginService;

        public MarginsController(IMarginService marginService)
        {
            _marginService = marginService;
        }

        [HttpGet("{marginId}")]
        public async Task<IActionResult> GetMarginById(int marginId)
        {
            var margin = await _marginService.GetMarginByIdAsync(marginId);

            if (margin == null)
                return NotFound();

            return Ok(margin);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMargins()
        {
            var margins = await _marginService.GetAllMarginsAsync();
            return Ok(margins);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMargin([FromBody] CreateMarginDto marginDto)
        {
            var createdMarginId = await _marginService.CreateMarginAsync(marginDto);
            return CreatedAtAction(nameof(GetMarginById), new { marginId = createdMarginId }, marginDto);
        }

        [HttpPut("{marginId}")]
        public async Task<IActionResult> UpdateMargin(int marginId, [FromBody] UpdateMarginDto marginDto)
        {
            await _marginService.UpdateMarginAsync(marginId, marginDto);
            return NoContent();
        }

        [HttpDelete("{marginId}")]
        public async Task<IActionResult> DeleteMargin(int marginId)
        {
            await _marginService.DeleteMarginAsync(marginId);
            return NoContent();
        }
    }
}
