using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Insurances.BusinessClaims;
using ProducingAPI.Core.Services.Entities.Interfaces.Insurances;

namespace ProducingAPI.Controllers.Entity.Insurances
{
    [Route("api/[controller]")]
    [ApiController]
    public class BusinessClaimsController(IBusinessClaimService businessClaimService) : ControllerBase
    {
        private readonly IBusinessClaimService _businessClaimService = businessClaimService;

        [HttpGet("{claimId}")]
        public async Task<IActionResult> GetBusinessClaimById(int claimId)
        {
            var businessClaim = await _businessClaimService.GetBusinessClaimByIdAsync(claimId);

            if (businessClaim == null)
                return NotFound();

            return Ok(businessClaim);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBusinessClaims()
        {
            var businessClaims = await _businessClaimService.GetAllBusinessClaimsAsync();
            return Ok(businessClaims ?? []);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBusinessClaim([FromBody] CreateBusinessClaimDto businessClaimDto)
        {
            var createdBusinessClaimId = await _businessClaimService.CreateBusinessClaimAsync(businessClaimDto);
            var createdBusinessClaim = await _businessClaimService.GetBusinessClaimByIdAsync(createdBusinessClaimId);

            if (createdBusinessClaim == null)
                return NotFound("Business claim was created but could not be retrieved.");

            return CreatedAtAction(nameof(GetBusinessClaimById), new { claimId = createdBusinessClaimId }, createdBusinessClaim);
        }

        [HttpPut("{claimId}")]
        public async Task<IActionResult> UpdateBusinessClaim(int claimId, [FromBody] UpdateBusinessClaimDto businessClaimDto)
        {
            await _businessClaimService.UpdateBusinessClaimAsync(claimId, businessClaimDto);
            return NoContent();
        }

        [HttpDelete("{claimId}")]
        public async Task<IActionResult> DeleteBusinessClaim(int claimId)
        {
            await _businessClaimService.DeleteBusinessClaimAsync(claimId);
            return NoContent();
        }
    }
}
