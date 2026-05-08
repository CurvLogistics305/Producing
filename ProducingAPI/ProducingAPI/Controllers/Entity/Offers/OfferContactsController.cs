using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Offer.OfferContact;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers;

namespace ProducingAPI.Controllers.Entity.Offers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfferContactsController(IOfferContactService offerContactService) : ControllerBase
    {
        private readonly IOfferContactService _offerContactService = offerContactService;

        [HttpGet("{offerContactId}")]
        public async Task<IActionResult> GetOfferContactById(int offerContactId)
        {
            var offerContact = await _offerContactService.GetOfferContactByIdAsync(offerContactId);

            if (offerContact == null)
                return NotFound();

            return Ok(offerContact);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOfferContacts()
        {
            var offerContacts = await _offerContactService.GetAllOfferContactsAsync();
            return Ok(offerContacts);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOfferContact([FromBody] CreateOfferContactDto offerContactDto)
        {
            var createdOfferContactId = await _offerContactService.CreateOfferContactAsync(offerContactDto);
            return CreatedAtAction(nameof(GetOfferContactById), new { offerContactId = createdOfferContactId }, offerContactDto);
        }

        [HttpPut("{offerContactId}")]
        public async Task<IActionResult> UpdateOfferContact(int offerContactId, [FromBody] UpdateOfferContactDto offerContactDto)
        {
            await _offerContactService.UpdateOfferContactAsync(offerContactId, offerContactDto);
            return NoContent();
        }

        [HttpDelete("{offerContactId}")]
        public async Task<IActionResult> DeleteOfferContact(int offerContactId)
        {
            await _offerContactService.DeleteOfferContactAsync(offerContactId);
            return NoContent();
        }
    }
}
