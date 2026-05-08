using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo.QueryParameters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;

namespace ProducingAPI.Controllers.Entity.ContactInfo
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactInfosController(IContactInfoService contactInfoService) : ControllerBase
    {
        private readonly IContactInfoService _contactInfoService = contactInfoService;

        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedContactInfos([FromQuery] ContactInfoQueryParameters parameters)
        {
            var result = await _contactInfoService.GetContactInfosPaginatedAsync(parameters);
            return Ok(result);
        }

        //NOTE: SUSPECT TO BE REMOVED
        [HttpGet]
        public async Task<IActionResult> GetAllContactInfos()
        {
            var contactInfos = await _contactInfoService.GetAllContactInfosAsync();
            return Ok(contactInfos);
        }

        [HttpGet("{contactInfoId}")]
        public async Task<IActionResult> GetContactInfoById(int contactInfoId)
        {
            var contactInfo = await _contactInfoService.GetContactInfoByIdAsync(contactInfoId);

            if (contactInfo == null)
                return NotFound();

            return Ok(contactInfo);
        }

        [HttpPost]
        public async Task<IActionResult> CreateContactInfo([FromBody] CreateContactInfoDto contactInfoDto)
        {
            var createdContactInfoId = await _contactInfoService.CreateContactInfoAsync(contactInfoDto);
            //return CreatedAtAction(nameof(GetContactInfoById), new { contactInfoId = createdContactInfoId }, contactInfoDto);
            return CreatedAtAction(nameof(GetContactInfoById), new { contactInfoId = createdContactInfoId }, new { createdContactInfoId });
        }

        [HttpPut("{contactInfoId}")]
        public async Task<IActionResult> UpdateContactInfo(int contactInfoId, [FromBody] UpdateContactInfoDto contactInfoDto)
        {
            await _contactInfoService.UpdateContactInfoAsync(contactInfoId, contactInfoDto);
            return NoContent();
        }

        [HttpDelete("{contactInfoId}")]
        public async Task<IActionResult> DeleteContactInfo(int contactInfoId)
        {
            await _contactInfoService.DeleteContactInfoAsync(contactInfoId);
            return NoContent();
        }
    }
}
