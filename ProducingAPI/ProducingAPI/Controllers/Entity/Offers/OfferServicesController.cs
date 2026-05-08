using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Offer.OfferService;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers;

namespace ProducingAPI.Controllers.Entity.Offers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfferServiceController : ControllerBase
    {
        private readonly IOfferServiceService _offerServiceService;

        public OfferServiceController(IOfferServiceService offerServiceService)
        {
            _offerServiceService = offerServiceService;
        }

        [HttpGet("{serviceId}")]
        public async Task<IActionResult> GetOfferServiceById(int serviceId)
        {
            var offerService = await _offerServiceService.GetOfferServiceByIdAsync(serviceId);

            if (offerService == null)
                return NotFound();

            return Ok(offerService);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOfferServices()
        {
            var offerServices = await _offerServiceService.GetAllOfferServicesAsync();
            return Ok(offerServices);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOfferService([FromBody] CreateOfferServiceDto offerServiceDto)
        {
            var createdOfferServiceId = await _offerServiceService.CreateOfferServiceAsync(offerServiceDto);
            return CreatedAtAction(nameof(GetOfferServiceById), new { serviceId = createdOfferServiceId }, offerServiceDto);
        }

        [HttpPut("{serviceId}")]
        public async Task<IActionResult> UpdateOfferService(int serviceId, [FromBody] UpdateOfferServiceDto offerServiceDto)
        {
            await _offerServiceService.UpdateOfferServiceAsync(serviceId, offerServiceDto);
            return NoContent();
        }

        [HttpDelete("{serviceId}")]
        public async Task<IActionResult> DeleteOfferService(int serviceId)
        {
            await _offerServiceService.DeleteOfferServiceAsync(serviceId);
            return NoContent();
        }
    }
}
