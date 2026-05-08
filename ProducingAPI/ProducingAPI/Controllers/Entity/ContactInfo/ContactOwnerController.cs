using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactOwner;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;

namespace ProducingAPI.Controllers.Entity.ContactInfo
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactOwnerController(IContactOwnerService contactOwnerService) : ControllerBase
    {
        private readonly IContactOwnerService _contactOwnerService = contactOwnerService;

        [HttpGet("{contactOwnerId}")]
        public async Task<IActionResult> GetContactOwnerById(int contactOwnerId)
        {
            var contactOwner = await _contactOwnerService.GetContactOwnerByIdAsync(contactOwnerId);

            if (contactOwner == null)
                return NotFound();

            return Ok(contactOwner);
        }

        [HttpPost]
        public async Task<IActionResult> CreateContactOwner([FromBody] CreateContactOwnerDto contactOwnerDto)
        {
            await _contactOwnerService.CreateContactOwnerAsync(contactOwnerDto);
            return CreatedAtAction(nameof(GetContactOwnerById), new { contactOwnerId = contactOwnerDto.Name }, contactOwnerDto);
        }

        [HttpPut("{contactOwnerId}")]
        public async Task<IActionResult> UpdateContactOwner(int contactOwnerId, [FromBody] UpdateContactOwnerDto contactOwnerDto)
        {
            await _contactOwnerService.UpdateContactOwnerAsync(contactOwnerId, contactOwnerDto);
            return NoContent();
        }

        [HttpDelete("{contactOwnerId}")]
        public async Task<IActionResult> DeleteContactOwner(int contactOwnerId)
        {
            await _contactOwnerService.DeleteContactOwnerAsync(contactOwnerId);
            return NoContent();
        }
    }
}
