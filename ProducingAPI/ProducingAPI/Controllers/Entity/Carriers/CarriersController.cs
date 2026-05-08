using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.QueryParameters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Carriers;

namespace ProducingAPI.Controllers.Entity.Carriers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarriersController(ICarrierService carrierService) : ControllerBase
    {
        private readonly ICarrierService _carrierService = carrierService;

        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedCarriers([FromQuery] CarrierQueryParameters parameters)
        {
            var result = await _carrierService.GetCarriersPaginatedAsync(parameters);
            return Ok(result);
        }

        //Suspect to be removed since GetAll logic is replaced by GetPaged
        [HttpGet]
        public async Task<IActionResult> GetAllCarriers()
        {
            var carrierServices = await _carrierService.GetAllCarriersAsync();
            return Ok(carrierServices);
        }

        [HttpGet("{carrierId}")]
        public async Task<IActionResult> GetCarrierById(int carrierId)
        {
            var carrier = await _carrierService.GetCarrierByIdAsync(carrierId);
            return carrier == null ? NotFound() : Ok(carrier);
        }

        //[HttpPost]
        //public async Task<IActionResult> CreateCarrier([FromBody] CreateCarrierDto carrierDto)
        //{
        //    var createdCarrierId = await _carrierService.CreateCarrierAsync(carrierDto);
        //    return CreatedAtAction(nameof(GetCarrierById), new { carrierId = createdCarrierId }, carrierDto);
        //}

        [HttpPut("{carrierId}")]
        public async Task<IActionResult> UpdateCarrier(int carrierId, [FromBody] UpdateCarrierDto carrierDto)
        {
            await _carrierService.UpdateCarrierAsync(carrierId, carrierDto);
            return NoContent();
        }

        [HttpDelete("{carrierId}")]
        public async Task<IActionResult> DeleteCarrier(int carrierId)
        {
            await _carrierService.DeleteCarrierAsync(carrierId);
            return NoContent();
        }

        [HttpPost("CreateCompleteCarrier")]
        public async Task<IActionResult> CreateCompleteCarrier([FromBody] CreateCompleteCarrierDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var carrierId = await _carrierService.CreateCompleteCarrierAsync(dto);
            var createdCarrier = await _carrierService.GetCarrierByIdAsync(carrierId);

            if (createdCarrier == null)
                return NotFound("Created Carrier not found.");

            return CreatedAtAction(nameof(GetCarrierById), new { carrierId }, createdCarrier);
        }
    }
}
//[HttpPost("CreateCompleteCarrier")]
//public async Task<IActionResult> CreateCompleteCarrier([FromBody] CreateCompleteCarrierDto dto)
//{
//    // Ensure DTO is valid
//    if (!ModelState.IsValid)
//        return BadRequest(ModelState);

//    try
//    {
//        // Pass the DTO to the service
//        var carrierId = await _carrierService.CreateCompleteCarrierAsync(dto);

//        // Fetch the created customer
//        var createdCarrier = await _carrierService.GetCarrierByIdAsync(carrierId);

//        if (createdCarrier == null)
//            return NotFound("Created Carrier not found.");

//        // Return the created customer ID and DTO
//        return CreatedAtAction(nameof(GetCarrierById), new { carrierId }, createdCarrier);
//    }
//    catch (Exception ex)
//    {
//        return BadRequest(new { message = ex.Message });
//    }
//}