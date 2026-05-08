using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.HoldCode;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory;

namespace ProducingAPI.Controllers.Entity.Products.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class HoldCodesController : ControllerBase
    {
        private readonly IHoldCodeService _holdCodeService;

        public HoldCodesController(IHoldCodeService holdCodeService)
        {
            _holdCodeService = holdCodeService;
        }

        [HttpGet("{holdCodeId}")]
        public async Task<IActionResult> GetHoldCodeById(int holdCodeId)
        {
            var holdCode = await _holdCodeService.GetHoldCodeByIdAsync(holdCodeId);

            if (holdCode == null)
                return NotFound();

            return Ok(holdCode);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHoldCodes()
        {
            var holdCodes = await _holdCodeService.GetAllHoldCodesAsync();
            return Ok(holdCodes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateHoldCode([FromBody] CreateHoldCodeDto holdCodeDto)
        {
            var createdHoldCodeId = await _holdCodeService.CreateHoldCodeAsync(holdCodeDto);
            return CreatedAtAction(nameof(GetHoldCodeById), new { holdCodeId = createdHoldCodeId }, holdCodeDto);
        }

        [HttpPut("{holdCodeId}")]
        public async Task<IActionResult> UpdateHoldCode(int holdCodeId, [FromBody] UpdateHoldCodeDto holdCodeDto)
        {
            await _holdCodeService.UpdateHoldCodeAsync(holdCodeId, holdCodeDto);
            return NoContent();
        }

        [HttpDelete("{holdCodeId}")]
        public async Task<IActionResult> DeleteHoldCode(int holdCodeId)
        {
            await _holdCodeService.DeleteHoldCodeAsync(holdCodeId);
            return NoContent();
        }
    }
}
