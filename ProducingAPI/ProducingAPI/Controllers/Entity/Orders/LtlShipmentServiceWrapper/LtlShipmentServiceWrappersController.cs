using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.LtlShipmentServiceWrapper;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders.LtlShipmentServiceWrapper;

namespace ProducingAPI.Controllers.Entity.Orders.LtlShipmentServiceWrapper
{
    [Route("api/[controller]")]
    [ApiController]
    public class LtlShipmentServiceWrappersController : ControllerBase
    {
        private readonly ILtlShipmentServiceWrapperService _ltlShipmentServiceWrapperService;

        public LtlShipmentServiceWrappersController(ILtlShipmentServiceWrapperService ltlShipmentServiceWrapperService)
        {
            _ltlShipmentServiceWrapperService = ltlShipmentServiceWrapperService;
        }

        [HttpGet("{ltlShipmentServiceWrapperId}")]
        public async Task<IActionResult> GetLtlShipmentServiceWrapperById(int ltlShipmentServiceWrapperId)
        {
            var ltlShipmentServiceWrapper = await _ltlShipmentServiceWrapperService.GetLtlShipmentServiceWrapperByIdAsync(ltlShipmentServiceWrapperId);

            if (ltlShipmentServiceWrapper == null)
                return NotFound();

            return Ok(ltlShipmentServiceWrapper);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLtlShipmentServiceWrappers()
        {
            var ltlShipmentServiceWrappers = await _ltlShipmentServiceWrapperService.GetAllLtlShipmentServiceWrappersAsync();
            return Ok(ltlShipmentServiceWrappers);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLtlShipmentServiceWrapper([FromBody] CreateLtlShipmentServiceWrapperDto ltlShipmentServiceWrapperDto)
        {
            var createdLtlSSWId = await _ltlShipmentServiceWrapperService.CreateLtlShipmentServiceWrapperAsync(ltlShipmentServiceWrapperDto);
            return CreatedAtAction(nameof(GetLtlShipmentServiceWrapperById), new { ltlShipmentServiceWrapperId = createdLtlSSWId }, ltlShipmentServiceWrapperDto);
        }

        [HttpPut("{ltlShipmentServiceWrapperId}")]
        public async Task<IActionResult> UpdateLtlShipmentServiceWrapper(int ltlShipmentServiceWrapperId, [FromBody] UpdateLtlShipmentServiceWrapperDto ltlShipmentServiceWrapperDto)
        {
            await _ltlShipmentServiceWrapperService.UpdateLtlShipmentServiceWrapperAsync(ltlShipmentServiceWrapperId, ltlShipmentServiceWrapperDto);
            return NoContent();
        }

        [HttpDelete("{ltlShipmentServiceWrapperId}")]
        public async Task<IActionResult> DeleteLtlShipmentServiceWrapper(int ltlShipmentServiceWrapperId)
        {
            await _ltlShipmentServiceWrapperService.DeleteLtlShipmentServiceWrapperAsync(ltlShipmentServiceWrapperId);
            return NoContent();
        }
    }
}