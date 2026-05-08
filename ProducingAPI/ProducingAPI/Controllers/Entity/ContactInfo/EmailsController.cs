using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;

namespace ProducingAPI.Controllers.Entity.ContactInfo
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailsController(IEmailService emailService) : ControllerBase
    {
        private readonly IEmailService _emailService = emailService;

        [HttpGet("{emailId}")]
        public async Task<IActionResult> GetEmailById(int emailId)
        {
            var email = await _emailService.GetEmailByIdAsync(emailId);

            if (email == null)
                return NotFound();

            return Ok(email);
        }

        //[HttpPost]
        //public async Task<IActionResult> CreateEmail([FromBody] CreateEmailDto emailDto)
        //{
        //    var createdEmailId = await _emailService.CreateEmailAsync(emailDto);
        //    return CreatedAtAction(nameof(GetEmailById), new { emailId = createdEmailId }, emailDto);
        //}
        [HttpPost]
        public async Task<IActionResult> CreateEmail([FromBody] CreateEmailDto emailDto)
        {
            var createdEmailId = await _emailService.CreateEmailAsync(emailDto);

            // Fetch the created email
            var createdEmail = await _emailService.GetEmailByIdAsync(createdEmailId);

            if (createdEmail == null)
                return NotFound("Created email not found.");

            return CreatedAtAction(nameof(GetEmailById), new { emailId = createdEmailId }, createdEmail);
        }

        [HttpPut("{emailId}")]
        public async Task<IActionResult> UpdateEmail(int emailId, [FromBody] UpdateEmailDto emailDto)
        {
            await _emailService.UpdateEmailAsync(emailId, emailDto);
            return NoContent();
        }

        [HttpDelete("{emailId}")]
        public async Task<IActionResult> DeleteEmail(int emailId)
        {
            await _emailService.DeleteEmailAsync(emailId);
            return NoContent();
        }

        [HttpGet("by-contact-info/{contactInfoId}")]
        public async Task<IActionResult> GetEmailsByContactInfoId(int contactInfoId)
        {
            var emails = await _emailService.GetEmailsByContactInfoIdAsync(contactInfoId);

            if (emails == null || emails.Count == 0)
                return Ok(new List<GetEmailDto>());
            //return NotFound();

            return Ok(emails);
        }
    }
}