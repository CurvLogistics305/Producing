using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.Commission;
using ProducingAPI.Core.Services.Entities.Interfaces.Customers;

namespace ProducingAPI.Controllers.Entity.Customers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommissionsController : ControllerBase
    {
        private readonly ICommissionService _commissionService;

        public CommissionsController(ICommissionService commissionService)
        {
            _commissionService = commissionService;
        }

        [HttpGet("{commissionId}")]
        public async Task<IActionResult> GetCommissionById(int commissionId)
        {
            var commission = await _commissionService.GetCommissionByIdAsync(commissionId);

            if (commission == null)
                return NotFound();

            return Ok(commission);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCommissions()
        {
            var commissions = await _commissionService.GetAllCommissionsAsync();
            return Ok(commissions);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCommission([FromBody] CreateCommissionDto commissionDto)
        {
            var createdCommissionId = await _commissionService.CreateCommissionAsync(commissionDto);
            return CreatedAtAction(nameof(GetCommissionById), new { commissionId = createdCommissionId }, commissionDto);
        }

        [HttpPut("{commissionId}")]
        public async Task<IActionResult> UpdateCommission(int commissionId, [FromBody] UpdateCommissionDto commissionDto)
        {
            await _commissionService.UpdateCommissionAsync(commissionId, commissionDto);
            return NoContent();
        }

        [HttpDelete("{commissionId}")]
        public async Task<IActionResult> DeleteCommission(int commissionId)
        {
            await _commissionService.DeleteCommissionAsync(commissionId);
            return NoContent();
        }
    }
}
