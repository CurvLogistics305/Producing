using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Tag;
using ProducingAPI.Core.Services.Entities.Interfaces;

namespace ProducingAPI.Controllers.Entity
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagsController(ITagService tagService)
        {
            _tagService = tagService;
        }

        [HttpGet("{tagId}")]
        public async Task<IActionResult> GetTagById(int tagId)
        {
            var tag = await _tagService.GetTagByIdAsync(tagId);

            if (tag == null)
                return NotFound();

            return Ok(tag);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTags()
        {
            var tags = await _tagService.GetAllTagsAsync();
            return Ok(tags);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTag([FromBody] CreateTagDto tagDto)
        {
            var createdTagId = await _tagService.CreateTagAsync(tagDto);
            return CreatedAtAction(nameof(GetTagById), new { tagId = createdTagId }, tagDto);
        }

        [HttpPut("{tagId}")]
        public async Task<IActionResult> UpdateTag(int tagId, [FromBody] UpdateTagDto tagDto)
        {
            await _tagService.UpdateTagAsync(tagId, tagDto);
            return NoContent();
        }

        [HttpDelete("{tagId}")]
        public async Task<IActionResult> DeleteTag(int tagId)
        {
            await _tagService.DeleteTagAsync(tagId);
            return NoContent();
        }
    }
}