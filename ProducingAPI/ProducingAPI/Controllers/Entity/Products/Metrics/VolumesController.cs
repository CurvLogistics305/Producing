using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Volume;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;

namespace ProducingAPI.Controllers.Entity.Products.Metrics
{
    [Route("api/[controller]")]
    [ApiController]
    public class VolumesController(IVolumeService volumeService) : ControllerBase
    {
        private readonly IVolumeService _volumeService = volumeService;

        [HttpGet("{volumeId}")]
        public async Task<IActionResult> GetVolumeById(int volumeId)
        {
            var volume = await _volumeService.GetVolumeByIdAsync(volumeId);

            if (volume == null)
                return NotFound();

            return Ok(volume);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllVolumes()
        {
            var volumes = await _volumeService.GetAllVolumesAsync();
            return Ok(volumes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateVolume([FromBody] CreateVolumeDto volumeDto)
        {
            var createdVolumeId = await _volumeService.CreateVolumeAsync(volumeDto);
            var createdVolume = await _volumeService.GetVolumeByIdAsync(createdVolumeId);
            return CreatedAtAction(nameof(GetVolumeById), new { volumeId = createdVolumeId }, createdVolume);
        }

        [HttpPut("{volumeId}")]
        public async Task<IActionResult> UpdateVolume(int volumeId, [FromBody] UpdateVolumeDto volumeDto)
        {
            await _volumeService.UpdateVolumeAsync(volumeId, volumeDto);
            return NoContent();
        }

        [HttpDelete("{volumeId}")]
        public async Task<IActionResult> DeleteVolume(int volumeId)
        {
            await _volumeService.DeleteVolumeAsync(volumeId);
            return NoContent();
        }
    }
}
