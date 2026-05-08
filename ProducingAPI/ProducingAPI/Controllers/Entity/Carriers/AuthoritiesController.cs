using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.Authority;
using ProducingAPI.Core.Services.Entities.Interfaces.Carriers;

namespace ProducingAPI.Controllers.Entity.Carriers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthoritiesController(IAuthorityService authorityService) : ControllerBase
    {
        private readonly IAuthorityService _authorityService = authorityService;

        [HttpGet("{authorityId}")]
        public async Task<IActionResult> GetAuthorityById(int authorityId)
        {
            var authority = await _authorityService.GetAuthorityByIdAsync(authorityId);

            if (authority == null)
                return NotFound();

            return Ok(authority);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAuthorities()
        {
            var authorities = await _authorityService.GetAllAuthoritiesAsync();
            return Ok(authorities ?? []);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAuthority([FromBody] CreateAuthorityDto authorityDto)
        {
            var createdAuthorityId = await _authorityService.CreateAuthorityAsync(authorityDto);
            return CreatedAtAction(nameof(GetAuthorityById), new { authorityId = createdAuthorityId }, authorityDto);
        }

        [HttpPut("{authorityId}")]
        public async Task<IActionResult> UpdateAuthority(int authorityId, [FromBody] UpdateAuthorityDto authorityDto)
        {
            await _authorityService.UpdateAuthorityAsync(authorityId, authorityDto);
            return NoContent();
        }

        [HttpDelete("{authorityId}")]
        public async Task<IActionResult> DeleteAuthority(int authorityId)
        {
            await _authorityService.DeleteAuthorityAsync(authorityId);
            return NoContent();
        }
    }
}
