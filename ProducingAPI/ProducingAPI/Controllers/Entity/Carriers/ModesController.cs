using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.Mode;
using ProducingAPI.Core.Services.Entities.Interfaces.Carriers;

namespace ProducingAPI.Controllers.Entity.Carriers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ModesController(IModeService modeService) : ControllerBase
    {
        private readonly IModeService _modeService = modeService;

        [HttpGet("{modeId}")]
        public async Task<IActionResult> GetModeById(int modeId)
        {
            var mode = await _modeService.GetModeByIdAsync(modeId);

            if (mode == null)
                return NotFound();

            return Ok(mode);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllModes()
        {
            var modes = await _modeService.GetAllModesAsync();
            return Ok(modes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMode([FromBody] CreateModeDto modeDto)
        {
            var createdModeId = await _modeService.CreateModeAsync(modeDto);
            return CreatedAtAction(nameof(GetModeById), new { modeId = createdModeId }, modeDto);
        }

        [HttpPut("{modeId}")]
        public async Task<IActionResult> UpdateMode(int modeId, [FromBody] UpdateModeDto modeDto)
        {
            await _modeService.UpdateModeAsync(modeId, modeDto);
            return NoContent();
        }

        [HttpDelete("{modeId}")]
        public async Task<IActionResult> DeleteMode(int modeId)
        {
            await _modeService.DeleteModeAsync(modeId);
            return NoContent();
        }
    }
}
