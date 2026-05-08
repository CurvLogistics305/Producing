using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Package;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;

namespace ProducingAPI.Controllers.Entity.Products.Packages
{
    [ApiController]
    [Route("api/[controller]")]
    public class PackageController : ControllerBase
    {
        private readonly IPackageService _packageService;

        public PackageController(IPackageService packageService)
        {
            _packageService = packageService;
        }

        [HttpGet("{packageId}")]
        public async Task<IActionResult> GetPackageById(int packageId)
        {
            var package = await _packageService.GetPackageByIdAsync(packageId);

            if (package == null)
                return NotFound();

            return Ok(package);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPackages()
        {
            var packages = await _packageService.GetAllPackagesAsync(); // Ensure this method exists in the service
            return Ok(packages);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePackage([FromBody] CreatePackageDto packageDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdPackageId = await _packageService.CreatePackageAsync(packageDto);

            return CreatedAtAction(
                nameof(GetPackageById),
                new { createdPackageId },
                packageDto
            );
        }

        [HttpPut("{packageId}")]
        public async Task<IActionResult> UpdatePackage(int packageId, [FromBody] UpdatePackageDto packageDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _packageService.UpdatePackageAsync(packageId, packageDto);

            return NoContent();
        }

        [HttpDelete("{packageId}")]
        public async Task<IActionResult> DeletePackage(int packageId)
        {
            await _packageService.DeletePackageAsync(packageId);
            return NoContent();
        }
    }
}
