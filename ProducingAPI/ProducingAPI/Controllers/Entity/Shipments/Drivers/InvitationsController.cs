using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Drivers.Invitation;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Drivers;

namespace ProducingAPI.Controllers.Entity.Shipments.Drivers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvitationsController : ControllerBase
    {
        private readonly IInvitationService _invitationService;

        public InvitationsController(IInvitationService invitationService)
        {
            _invitationService = invitationService;
        }

        [HttpGet("{invitationId}")]
        public async Task<IActionResult> GetInvitationById(int invitationId)
        {
            var invitation = await _invitationService.GetInvitationByIdAsync(invitationId);

            if (invitation == null)
                return NotFound();

            return Ok(invitation);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInvitations()
        {
            var invitations = await _invitationService.GetAllInvitationsAsync();
            return Ok(invitations);
        }

        [HttpPost]
        public async Task<IActionResult> CreateInvitation([FromBody] CreateInvitationDto invitationDto)
        {
            await _invitationService.CreateInvitationAsync(invitationDto);
            return CreatedAtAction(nameof(GetInvitationById), new { invitationId = invitationDto.Status }, invitationDto);
        }

        [HttpPut("{invitationId}")]
        public async Task<IActionResult> UpdateInvitation(int invitationId, [FromBody] UpdateInvitationDto invitationDto)
        {
            await _invitationService.UpdateInvitationAsync(invitationId, invitationDto);
            return NoContent();
        }

        [HttpDelete("{invitationId}")]
        public async Task<IActionResult> DeleteInvitation(int invitationId)
        {
            await _invitationService.DeleteInvitationAsync(invitationId);
            return NoContent();
        }
    }
}
