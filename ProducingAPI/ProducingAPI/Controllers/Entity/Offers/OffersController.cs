using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Offer;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers;

namespace ProducingAPI.Controllers.Entity.Offers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OffersController : ControllerBase
    {
        private readonly IOfferService _offerService;

        public OffersController(IOfferService offerService)
        {
            _offerService = offerService;
        }

        [HttpGet("{offerId}")]
        public async Task<IActionResult> GetOfferById(int offerId)
        {
            var offer = await _offerService.GetOfferByIdAsync(offerId);

            if (offer == null)
                return NotFound();

            return Ok(offer);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOffers()
        {
            var offers = await _offerService.GetAllOffersAsync();
            return Ok(offers);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOffer([FromBody] CreateOfferDto offerDto)
        {
            var createdOfferId = await _offerService.CreateOfferAsync(offerDto);
            return CreatedAtAction(nameof(GetOfferById), new { offerId = offerDto.CustomId }, offerDto);
        }

        [HttpPut("{offerId}")]
        public async Task<IActionResult> UpdateOffer(int offerId, [FromBody] UpdateOfferDto offerDto)
        {
            await _offerService.UpdateOfferAsync(offerId, offerDto);
            return NoContent();
        }

        [HttpDelete("{offerId}")]
        public async Task<IActionResult> DeleteOffer(int offerId)
        {
            await _offerService.DeleteOfferAsync(offerId);
            return NoContent();
        }
    }
}
