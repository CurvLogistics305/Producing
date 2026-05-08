using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCustomerRole;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;

namespace ProducingAPI.Controllers.Entity.Customers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerCustomerRolesController(ICustomerCustomerRoleService service) : ControllerBase
    {
        private readonly ICustomerCustomerRoleService _customerCustomerRoleService = service;

        // GET api/customerCustomerRoles/customer/5
        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetRoleIdsByCustomerId(int customerId)
        {
            var roleIds = await _customerCustomerRoleService.GetRoleIdsByCustomerIdAsync(customerId);
            return Ok(roleIds);
        }

        // GET api/customerCustomerRoles/role/3
        [HttpGet("role/{roleId}")]
        public async Task<IActionResult> GetCustomerIdsByRoleId(int roleId)
        {
            var customerIds = await _customerCustomerRoleService.GetCustomerIdsByRoleIdAsync(roleId);
            return Ok(customerIds);
        }

        // POST api/customerCustomerRoles
        [HttpPost]
        public async Task<IActionResult> AddRoleToCustomer([FromBody] AssignCustomerRoleDto dto)
        {
            try
            {
                await _customerCustomerRoleService.AddRoleToCustomerAsync(dto.CustomerId, dto.CustomerRoleId);
                return Created("", null);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST api/customerCustomerRoles/bulk
        [HttpPost("bulk")]
        public async Task<IActionResult> AddRolesToCustomer([FromBody] BulkAssignCustomerRolesDto dto)
        {
            try
            {
                await _customerCustomerRoleService.AddRolesToCustomerAsync(dto.CustomerId, dto.RoleIds);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE api/customerCustomerRoles/5/3
        [HttpDelete("{customerId}/{roleId}")]
        public async Task<IActionResult> RemoveRoleFromCustomer(int customerId, int roleId)
        {
            try
            {
                await _customerCustomerRoleService.RemoveRoleFromCustomerAsync(customerId, roleId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // PUT api/customerCustomerRoles/replace/5
        [HttpPut("replace/{customerId}")]
        public async Task<IActionResult> ReplaceCustomerRoles(int customerId, [FromBody] List<int> roleIds)
        {
            try
            {
                await _customerCustomerRoleService.ReplaceCustomerRolesAsync(customerId, roleIds);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
