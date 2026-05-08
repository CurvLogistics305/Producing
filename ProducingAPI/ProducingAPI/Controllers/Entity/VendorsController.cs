using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Vendor;
using ProducingAPI.Core.Services.Entities.Interfaces;

namespace ProducingAPI.Controllers.Entity
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorsController(IVendorService vendorService) : ControllerBase
    {
        private readonly IVendorService _vendorService = vendorService;

        [HttpGet("{vendorId}")]
        public async Task<IActionResult> GetVendorById(int vendorId)
        {
            var vendor = await _vendorService.GetVendorByIdAsync(vendorId);

            if (vendor == null)
                return NotFound();

            return Ok(vendor);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllVendors()
        {
            var vendors = await _vendorService.GetAllVendorsAsync();
            return Ok(vendors);
        }

        [HttpPost]
        public async Task<IActionResult> CreateVendor([FromBody] CreateVendorDto vendorDto)
        {
            var createdVendorId = await _vendorService.CreateVendorAsync(vendorDto);
            var createdVendor = await _vendorService.GetVendorByIdAsync(createdVendorId);
            return CreatedAtAction(nameof(GetVendorById), new { vendorId = createdVendorId }, createdVendor);
        }

        [HttpPut("{vendorId}")]
        public async Task<IActionResult> UpdateVendor(int vendorId, [FromBody] UpdateVendorDto vendorDto)
        {
            await _vendorService.UpdateVendorAsync(vendorId, vendorDto);
            return NoContent();
        }

        [HttpDelete("{vendorId}")]
        public async Task<IActionResult> DeleteVendor(int vendorId)
        {
            await _vendorService.DeleteVendorAsync(vendorId);
            return NoContent();
        }
    }
}
