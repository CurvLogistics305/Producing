using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.PackageVolume;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;

namespace ProducingAPI.Controllers.Entity.Products.Packages
{
    [Route("api/[controller]")]
    [ApiController]
    public class PackageVolumesController : ControllerBase
    {
        private readonly IPackageVolumeService _packageVolumeService;

        public PackageVolumesController(IPackageVolumeService packageVolumeService)
        {
            _packageVolumeService = packageVolumeService;
        }

        [HttpGet("{packageVolumeId}")]
        public async Task<IActionResult> GetPackageVolumeById(int packageVolumeId)
        {
            var packageVolume = await _packageVolumeService.GetPackageVolumeByIdAsync(packageVolumeId);

            if (packageVolume == null)
                return NotFound();

            return Ok(packageVolume);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPackageVolumes()
        {
            var packageVolumes = await _packageVolumeService.GetAllPackageVolumesAsync();
            return Ok(packageVolumes);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePackageVolume([FromBody] CreatePackageVolumeDto packageVolumeDto)
        {
            var createdPackageVolumeId = await _packageVolumeService.CreatePackageVolumeAsync(packageVolumeDto);
            return CreatedAtAction(nameof(GetPackageVolumeById), new { packageVolumeId = createdPackageVolumeId }, packageVolumeDto);
        }

        [HttpPut("{packageVolumeId}")]
        public async Task<IActionResult> UpdatePackageVolume(int packageVolumeId, [FromBody] UpdatePackageVolumeDto packageVolumeDto)
        {
            await _packageVolumeService.UpdatePackageVolumeAsync(packageVolumeId, packageVolumeDto);
            return NoContent();
        }

        [HttpDelete("{packageVolumeId}")]
        public async Task<IActionResult> DeletePackageVolume(int packageVolumeId)
        {
            await _packageVolumeService.DeletePackageVolumeAsync(packageVolumeId);
            return NoContent();
        }
    }
}
