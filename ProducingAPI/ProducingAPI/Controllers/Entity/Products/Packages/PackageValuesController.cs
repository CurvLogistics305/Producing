using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.PackageValue;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;

namespace ProducingAPI.Controllers.Entity.Products.Packages
{
    [Route("api/[controller]")]
    [ApiController]
    public class PackageValuesController(IPackageValueService packageValueService) : ControllerBase
    {
        private readonly IPackageValueService _packageValueService = packageValueService;

        [HttpGet("{packageValueId}")]
        public async Task<IActionResult> GetPackageValueById(int packageValueId)
        {
            var packageValue = await _packageValueService.GetPackageValueByIdAsync(packageValueId);

            if (packageValue == null)
                return NotFound();

            return Ok(packageValue);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPackageValues()
        {
            var packageValues = await _packageValueService.GetAllPackageValuesAsync();
            return Ok(packageValues);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePackageValue([FromBody] CreatePackageValueDto packageValueDto)
        {
            var createdPackageValueId = await _packageValueService.CreatePackageValueAsync(packageValueDto);
            return CreatedAtAction(nameof(GetPackageValueById), new { packageValueId = createdPackageValueId }, packageValueDto);
        }

        [HttpPut("{packageValueId}")]
        public async Task<IActionResult> UpdatePackageValue(int packageValueId, [FromBody] UpdatePackageValueDto packageValueDto)
        {
            await _packageValueService.UpdatePackageValueAsync(packageValueId, packageValueDto);
            return NoContent();
        }

        [HttpDelete("{packageValueId}")]
        public async Task<IActionResult> DeletePackageValue(int packageValueId)
        {
            await _packageValueService.DeletePackageValueAsync(packageValueId);
            return NoContent();
        }
    }
}
