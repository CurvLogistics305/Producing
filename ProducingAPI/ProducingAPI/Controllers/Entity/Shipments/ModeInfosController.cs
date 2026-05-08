using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ModeInfo;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModeInfosController : ControllerBase
    {
        private readonly IModeInfoService _modeInfoService;

        public ModeInfosController(IModeInfoService modeInfoService)
        {
            _modeInfoService = modeInfoService;
        }

        [HttpGet("{modeInfoId}")]
        public async Task<IActionResult> GetModeInfoById(int modeInfoId)
        {
            var modeInfo = await _modeInfoService.GetModeInfoByIdAsync(modeInfoId);

            if (modeInfo == null)
                return NotFound();

            return Ok(modeInfo);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllModeInfos()
        {
            var modeInfos = await _modeInfoService.GetAllModeInfosAsync();
            return Ok(modeInfos);
        }

        [HttpPost]
        public async Task<IActionResult> CreateModeInfo([FromBody] CreateModeInfoDto modeInfoDto)
        {
            var createdModeInfoId = await _modeInfoService.CreateModeInfoAsync(modeInfoDto);
            return CreatedAtAction(nameof(GetModeInfoById), new { modeInfoId = createdModeInfoId }, modeInfoDto);
        }

        [HttpPut("{modeInfoId}")]
        public async Task<IActionResult> UpdateModeInfo(int modeInfoId, [FromBody] UpdateModeInfoDto modeInfoDto)
        {
            await _modeInfoService.UpdateModeInfoAsync(modeInfoId, modeInfoDto);
            return NoContent();
        }

        [HttpDelete("{modeInfoId}")]
        public async Task<IActionResult> DeleteModeInfo(int modeInfoId)
        {
            await _modeInfoService.DeleteModeInfoAsync(modeInfoId);
            return NoContent();
        }
    }
}
