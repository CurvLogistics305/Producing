using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerRole;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;

namespace ProducingAPI.Controllers.Entity.Customers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerRolesController(ICustomerRoleService customerRoleService) : ControllerBase
    {
        private readonly ICustomerRoleService _customerRoleService = customerRoleService;

        [HttpGet("{customerRoleId}")]
        public async Task<IActionResult> GetCustomerRoleById(int customerRoleId)
        {
            try
            {
                var role = await _customerRoleService.GetCustomerRoleByIdAsync(customerRoleId);
                return Ok(role);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCustomerRoles()
        {
            var roles = await _customerRoleService.GetAllCustomerRolesAsync();
            return Ok(roles);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomerRole([FromBody] CreateCustomerRoleDto dto)
        {
            var createdId = await _customerRoleService.CreateCustomerRoleAsync(dto);
            var createdRole = await _customerRoleService.GetCustomerRoleByIdAsync(createdId);

            return CreatedAtAction(nameof(GetCustomerRoleById), new { customerRoleId = createdId }, createdRole);
        }

        [HttpPut("{customerRoleId}")]
        public async Task<IActionResult> UpdateCustomerRole(int customerRoleId, [FromBody] UpdateCustomerRoleDto dto)
        {
            await _customerRoleService.UpdateCustomerRoleAsync(customerRoleId, dto);
            return NoContent();
        }

        [HttpDelete("{customerRoleId}")]
        public async Task<IActionResult> DeleteCustomerRole(int customerRoleId)
        {
            await _customerRoleService.DeleteCustomerRoleAsync(customerRoleId);
            return NoContent();
        }
    }
}
