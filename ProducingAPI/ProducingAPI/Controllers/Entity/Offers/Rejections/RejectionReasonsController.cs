using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Offer.Rejection.RejectionReason;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers.Rejections;

namespace ProducingAPI.Controllers.Entity.Offers.Rejections
{
    [Route("api/[controller]")]
    [ApiController]
    public class RejectionReasonController : ControllerBase
    {
        private readonly IRejectionReasonService _rejectionReasonService;

        public RejectionReasonController(IRejectionReasonService rejectionReasonService)
        {
            _rejectionReasonService = rejectionReasonService;
        }

        [HttpGet("{rejectionReasonId}")]
        public async Task<IActionResult> GetRejectionReasonById(int rejectionReasonId)
        {
            var rejectionReason = await _rejectionReasonService.GetRejectionReasonByIdAsync(rejectionReasonId);

            if (rejectionReason == null)
                return NotFound();

            return Ok(rejectionReason);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRejectionReasons()
        {
            var rejectionReasons = await _rejectionReasonService.GetAllRejectionReasonsAsync();
            return Ok(rejectionReasons);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRejectionReason([FromBody] CreateRejectionReasonDto rejectionReasonDto)
        {
            var createdRejectionReasonId = await _rejectionReasonService.CreateRejectionReasonAsync(rejectionReasonDto);
            return CreatedAtAction(nameof(GetRejectionReasonById), new { rejectionReasonId = createdRejectionReasonId }, rejectionReasonDto);
        }

        [HttpPut("{rejectionReasonId}")]
        public async Task<IActionResult> UpdateRejectionReason(int rejectionReasonId, [FromBody] UpdateRejectionReasonDto rejectionReasonDto)
        {
            await _rejectionReasonService.UpdateRejectionReasonAsync(rejectionReasonId, rejectionReasonDto);
            return NoContent();
        }

        [HttpDelete("{rejectionReasonId}")]
        public async Task<IActionResult> DeleteRejectionReason(int rejectionReasonId)
        {
            await _rejectionReasonService.DeleteRejectionReasonAsync(rejectionReasonId);
            return NoContent();
        }
    }
}
