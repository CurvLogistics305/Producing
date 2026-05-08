using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Asset.License;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset;

namespace ProducingAPI.Controllers.Entity.Asset
{
    [Route("api/[controller]")]
    [ApiController]
    public class LicensesController : ControllerBase
    {
        private readonly ILicenseService _licenseService;

        public LicensesController(ILicenseService licenseService)
        {
            _licenseService = licenseService;
        }

        // GET: api/Licenses
        [HttpGet]
        public async Task<IActionResult> GetAllLicenses()
        {
            var licenses = await _licenseService.GetAllLicensesAsync();
            return Ok(licenses);
        }

        // GET: api/Licenses/{licenseId}
        [HttpGet("{licenseId}")]
        public async Task<IActionResult> GetLicenseById(int licenseId)
        {
            try
            {
                var license = await _licenseService.GetLicenseByIdAsync(licenseId);
                return Ok(license);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: api/Licenses
        [HttpPost]
        public async Task<IActionResult> CreateLicense([FromBody] CreateLicenseDto licenseDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdLicenseId = await _licenseService.CreateLicenseAsync(licenseDto);
                return CreatedAtAction(nameof(GetLicenseById), new { licenseId = createdLicenseId }, licenseDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Licenses/{licenseId}
        [HttpPut("{licenseId}")]
        public async Task<IActionResult> UpdateLicense(int licenseId, [FromBody] UpdateLicenseDto licenseDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _licenseService.UpdateLicenseAsync(licenseId, licenseDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // DELETE: api/Licenses/{licenseId}
        [HttpDelete("{licenseId}")]
        public async Task<IActionResult> DeleteLicense(int licenseId)
        {
            try
            {
                await _licenseService.DeleteLicenseAsync(licenseId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
