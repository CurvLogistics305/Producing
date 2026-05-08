using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;

namespace ProducingAPI.Controllers.Entity.ContactInfo
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhonesController(IPhoneService phoneService) : ControllerBase
    {
        private readonly IPhoneService _phoneService = phoneService;

        [HttpGet("{phoneId}")]
        public async Task<IActionResult> GetPhoneById(int phoneId)
        {
            var phone = await _phoneService.GetPhoneByIdAsync(phoneId);

            if (phone == null)
                return NotFound();

            return Ok(phone);
        }

        //[HttpPost]
        //public async Task<IActionResult> CreatePhone([FromBody] CreatePhoneDto phoneDto)
        //{
        //    var createdPhoneId = await _phoneService.CreatePhoneAsync(phoneDto);
        //    return CreatedAtAction(nameof(GetPhoneById), new { phoneId = createdPhoneId }, phoneDto);
        //}
        [HttpPost]
        public async Task<IActionResult> CreatePhone([FromBody] CreatePhoneDto phoneDto)
        {
            var createdPhoneId = await _phoneService.CreatePhoneAsync(phoneDto);

            // Fetch the created phone
            var createdPhone = await _phoneService.GetPhoneByIdAsync(createdPhoneId);

            if (createdPhone == null)
                return NotFound("Created phone not found.");

            return CreatedAtAction(nameof(GetPhoneById), new { phoneId = createdPhoneId }, createdPhone);
        }

        [HttpPut("{phoneId}")]
        public async Task<IActionResult> UpdatePhone(int phoneId, [FromBody] UpdatePhoneDto phoneDto)
        {
            await _phoneService.UpdatePhoneAsync(phoneId, phoneDto);
            return NoContent();
        }

        [HttpDelete("{phoneId}")]
        public async Task<IActionResult> DeletePhone(int phoneId)
        {
            await _phoneService.DeletePhoneAsync(phoneId);
            return NoContent();
        }

        [HttpGet("by-contact-info/{contactInfoId}")]
        public async Task<IActionResult> GetPhonesByContactInfoId(int contactInfoId)
        {
            var phones = await _phoneService.GetPhonesByContactInfoIdAsync(contactInfoId);

            if (phones == null || phones.Count == 0)
                return Ok(new List<GetPhoneDto>());

            return Ok(phones);
        }
    }
}
