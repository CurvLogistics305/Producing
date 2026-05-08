using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CommissionUser;
using ProducingAPI.Core.Services.Entities.Interfaces.Customers;

namespace ProducingAPI.Controllers.Entity.Customers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommissionUsersController(ICommissionUserService commissionUserService) : ControllerBase
    {
        private readonly ICommissionUserService _commissionUserService = commissionUserService;

        [HttpGet("{commissionUserId}")]
        public async Task<IActionResult> GetCommissionUserById(int commissionUserId)
        {
            var commissionUser = await _commissionUserService.GetCommissionUserByIdAsync(commissionUserId);

            if (commissionUser == null)
                return NotFound();

            return Ok(commissionUser);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCommissionUsers()
        {
            var commissionUsers = await _commissionUserService.GetAllCommissionUsersAsync();
            return Ok(commissionUsers);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCommissionUser([FromBody] CreateCommissionUserDto commissionUserDto)
        {
            var createdCommissionUserId = await _commissionUserService.CreateCommissionUserAsync(commissionUserDto);
            return CreatedAtAction(nameof(GetCommissionUserById), new { commissionUserId = createdCommissionUserId }, commissionUserDto);
        }

        [HttpPut("{commissionUserId}")]
        public async Task<IActionResult> UpdateCommissionUser(int commissionUserId, [FromBody] UpdateCommissionUserDto commissionUserDto)
        {
            await _commissionUserService.UpdateCommissionUserAsync(commissionUserId, commissionUserDto);
            return NoContent();
        }

        [HttpDelete("{commissionUserId}")]
        public async Task<IActionResult> DeleteCommissionUser(int commissionUserId)
        {
            await _commissionUserService.DeleteCommissionUserAsync(commissionUserId);
            return NoContent();
        }
    }
}
