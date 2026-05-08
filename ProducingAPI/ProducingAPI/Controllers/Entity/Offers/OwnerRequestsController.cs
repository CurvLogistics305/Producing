using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Offer.OwnerRequest;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers;

namespace ProducingAPI.Controllers.Entity.Offers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OwnerRequestsController : ControllerBase
    {
        private readonly IOwnerRequestService _ownerRequestService;

        public OwnerRequestsController(IOwnerRequestService ownerRequestService)
        {
            _ownerRequestService = ownerRequestService;
        }

        [HttpGet("{ownerRequestId}")]
        public async Task<IActionResult> GetOwnerRequestById(int ownerRequestId)
        {
            var ownerRequest = await _ownerRequestService.GetOwnerRequestByIdAsync(ownerRequestId);

            if (ownerRequest == null)
                return NotFound();

            return Ok(ownerRequest);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOwnerRequests()
        {
            var ownerRequests = await _ownerRequestService.GetAllOwnerRequestsAsync();
            return Ok(ownerRequests);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOwnerRequest([FromBody] CreateOwnerRequestDto ownerRequestDto)
        {
            var createdOwnerRequestId = await _ownerRequestService.CreateOwnerRequestAsync(ownerRequestDto);
            return CreatedAtAction(nameof(GetOwnerRequestById), new { ownerRequestId = createdOwnerRequestId }, ownerRequestDto);
        }

        [HttpPut("{ownerRequestId}")]
        public async Task<IActionResult> UpdateOwnerRequest(int ownerRequestId, [FromBody] UpdateOwnerRequestDto ownerRequestDto)
        {
            await _ownerRequestService.UpdateOwnerRequestAsync(ownerRequestId, ownerRequestDto);
            return NoContent();
        }

        [HttpDelete("{ownerRequestId}")]
        public async Task<IActionResult> DeleteOwnerRequest(int ownerRequestId)
        {
            await _ownerRequestService.DeleteOwnerRequestAsync(ownerRequestId);
            return NoContent();
        }
    }
}
