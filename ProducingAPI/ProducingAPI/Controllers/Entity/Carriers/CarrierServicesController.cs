using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierService;
using ProducingAPI.Core.Services.Entities.Interfaces.Carriers;

namespace ProducingAPI.Controllers.Entity.Carriers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarrierServicesController(ICarrierServiceService carrierServiceService) : ControllerBase
    {
        private readonly ICarrierServiceService _carrierServiceService = carrierServiceService;

        [HttpGet("{serviceId}")]
        public async Task<IActionResult> GetCarrierServiceById(string serviceId)
        {
            var carrierService = await _carrierServiceService.GetCarrierServiceByIdAsync(serviceId);

            if (carrierService == null)
                return NotFound();

            return Ok(carrierService);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCarrierServices()
        {
            var carrierServices = await _carrierServiceService.GetAllCarrierServicesAsync();
            return Ok(carrierServices);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCarrierService([FromBody] CreateCarrierServiceDto carrierServiceDto)
        {
            var createdCarrierServiceId = await _carrierServiceService.CreateCarrierServiceAsync(carrierServiceDto);
            return CreatedAtAction(nameof(GetCarrierServiceById), new { serviceId = createdCarrierServiceId }, carrierServiceDto);
        }

        [HttpPut("{serviceId}")]
        public async Task<IActionResult> UpdateCarrierService(string serviceId, [FromBody] UpdateCarrierServiceDto carrierServiceDto)
        {
            await _carrierServiceService.UpdateCarrierServiceAsync(serviceId, carrierServiceDto);
            return NoContent();
        }

        [HttpDelete("{serviceId}")]
        public async Task<IActionResult> DeleteCarrierService(string serviceId)
        {
            await _carrierServiceService.DeleteCarrierServiceAsync(serviceId);
            return NoContent();
        }
    }
}
