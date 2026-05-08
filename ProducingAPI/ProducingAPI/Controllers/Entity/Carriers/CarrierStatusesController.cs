using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierStatus;
using ProducingAPI.Core.Services.Entities.Interfaces.Carriers;

namespace ProducingAPI.Controllers.Entity.Carriers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarrierStatusesController(ICarrierStatusService carrierStatusService) : ControllerBase
    {
        private readonly ICarrierStatusService _carrierStatusService = carrierStatusService;

        [HttpGet]
        public async Task<IActionResult> GetAllCarrierStatuses()
        {
            var carrierStatuses = await _carrierStatusService.GetAllCarrierStatusesAsync();
            return Ok(carrierStatuses);
        }

        [HttpGet("{carrierStatusId}")]
        public async Task<IActionResult> GetCarrierStatusById(int carrierStatusId)
        {
            var carrierStatus = await _carrierStatusService.GetCarrierStatusByIdAsync(carrierStatusId);
            return carrierStatus == null ? NotFound() : Ok(carrierStatus);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCarrierStatus([FromBody] CreateCarrierStatusDto carrierStatusDto)
        {
            var createdCarrierStatusId = await _carrierStatusService.CreateCarrierStatusAsync(carrierStatusDto);
            var createdCarrierStatus = await _carrierStatusService.GetCarrierStatusByIdAsync(createdCarrierStatusId);

            return CreatedAtAction(nameof(GetCarrierStatusById), new { carrierStatusId = createdCarrierStatusId }, createdCarrierStatus);
        }

        [HttpPut("{carrierStatusId}")]
        public async Task<IActionResult> UpdateCarrierStatus(int carrierStatusId, [FromBody] UpdateCarrierStatusDto carrierStatusDto)
        {
            await _carrierStatusService.UpdateCarrierStatusAsync(carrierStatusId, carrierStatusDto);
            return NoContent();
        }

        [HttpDelete("{carrierStatusId}")]
        public async Task<IActionResult> DeleteCarrierStatus(int carrierStatusId)
        {
            await _carrierStatusService.DeleteCarrierStatusAsync(carrierStatusId);
            return NoContent();
        }
    }
}
