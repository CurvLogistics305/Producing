using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Rejection;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Rejections;

namespace ProducingAPI.Controllers.Entity.Offers.Rejections
{
    [Route("api/[controller]")]
    [ApiController]
    public class RejectionsController(IRejectionService rejectionService) : ControllerBase
    {
        private readonly IRejectionService _rejectionService = rejectionService;

        [HttpGet("{rejectionId}")]
        public async Task<IActionResult> GetRejectionById(int rejectionId)
        {
            var rejection = await _rejectionService.GetRejectionByIdAsync(rejectionId);

            if (rejection == null)
                return NotFound();

            return Ok(rejection);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRejections()
        {
            var rejections = await _rejectionService.GetAllRejectionsAsync();
            return Ok(rejections);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRejection([FromBody] CreateRejectionDto rejectionDto)
        {
            var createdRejectionId = await _rejectionService.CreateRejectionAsync(rejectionDto);
            return CreatedAtAction(nameof(GetRejectionById), new { rejectionId = createdRejectionId }, rejectionDto);
        }

        [HttpPut("{rejectionId}")]
        public async Task<IActionResult> UpdateRejection(int rejectionId, [FromBody] UpdateRejectionDto rejectionDto)
        {
            await _rejectionService.UpdateRejectionAsync(rejectionId, rejectionDto);
            return NoContent();
        }

        [HttpDelete("{rejectionId}")]
        public async Task<IActionResult> DeleteRejection(int rejectionId)
        {
            await _rejectionService.DeleteRejectionAsync(rejectionId);
            return NoContent();
        }
    }
}
