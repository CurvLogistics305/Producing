using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.Contributor;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContributorsController : ControllerBase
    {
        private readonly IContributorService _contributorService;

        public ContributorsController(IContributorService contributorService)
        {
            _contributorService = contributorService;
        }

        [HttpGet("{contributorId}")]
        public async Task<IActionResult> GetContributorById(int contributorId)
        {
            var contributor = await _contributorService.GetContributorByIdAsync(contributorId);

            if (contributor == null)
                return NotFound();

            return Ok(contributor);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllContributors()
        {
            var contributors = await _contributorService.GetAllContributorsAsync();
            return Ok(contributors);
        }

        [HttpPost]
        public async Task<IActionResult> CreateContributor([FromBody] CreateContributorDto contributorDto)
        {
            var createdContributorId = await _contributorService.CreateContributorAsync(contributorDto);
            return CreatedAtAction(nameof(GetContributorById), new { contributorId = createdContributorId }, contributorDto);
        }

        [HttpPut("{contributorId}")]
        public async Task<IActionResult> UpdateContributor(int contributorId, [FromBody] UpdateContributorDto contributorDto)
        {
            await _contributorService.UpdateContributorAsync(contributorId, contributorDto);
            return NoContent();
        }

        [HttpDelete("{contributorId}")]
        public async Task<IActionResult> DeleteContributor(int contributorId)
        {
            await _contributorService.DeleteContributorAsync(contributorId);
            return NoContent();
        }
    }
}
