using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Tasks.Link;
using ProducingAPI.Core.Services.Entities.Interfaces.Tasks;

namespace ProducingAPI.Controllers.Entity.Tasks
{
    [Route("api/[controller]")]
    [ApiController]
    public class LinksController : ControllerBase
    {
        private readonly ILinkService _linkService;

        public LinksController(ILinkService linkService)
        {
            _linkService = linkService;
        }

        [HttpGet("{linkId}")]
        public async Task<IActionResult> GetLinkById(int linkId)
        {
            var link = await _linkService.GetLinkByIdAsync(linkId);

            if (link == null)
                return NotFound();

            return Ok(link);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLinks()
        {
            var links = await _linkService.GetAllLinksAsync();
            return Ok(links);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLink([FromBody] CreateLinkDto linkDto)
        {
            var createdLinkId = await _linkService.CreateLinkAsync(linkDto);
            return CreatedAtAction(nameof(GetLinkById), new { linkId = createdLinkId }, linkDto);
        }

        [HttpPut("{linkId}")]
        public async Task<IActionResult> UpdateLink(int linkId, [FromBody] UpdateLinkDto linkDto)
        {
            await _linkService.UpdateLinkAsync(linkId, linkDto);
            return NoContent();
        }

        [HttpDelete("{linkId}")]
        public async Task<IActionResult> DeleteLink(int linkId)
        {
            await _linkService.DeleteLinkAsync(linkId);
            return NoContent();
        }
    }
}
