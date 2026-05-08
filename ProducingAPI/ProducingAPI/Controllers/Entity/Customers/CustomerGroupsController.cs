using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerGroup;
using ProducingAPI.Core.Services.Entities.Interfaces.Customers;

namespace ProducingAPI.Controllers.Entity.Customers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerGroupsController(ICustomerGroupService customerGroupService) : ControllerBase
    {
        private readonly ICustomerGroupService _customerGroupService = customerGroupService;

        [HttpGet("{customerId}/{groupId}")]
        public async Task<IActionResult> GetCustomerGroup(int customerId, int groupId)
        {
            var customerGroup = await _customerGroupService.GetCustomerGroupAsync(customerId, groupId);

            if (customerGroup == null)
                return NotFound();

            return Ok(customerGroup);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCustomerGroups()
        {
            var customerGroups = await _customerGroupService.GetAllCustomerGroupsAsync();
            return Ok(customerGroups);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomerGroup([FromBody] CreateCustomerGroupDto customerGroupDto)
        {
            var createdCustomerGroup = await _customerGroupService.CreateCustomerGroupAsync(customerGroupDto);
            return CreatedAtAction(nameof(GetCustomerGroup), new { customerId = createdCustomerGroup.CustomerId, groupId = createdCustomerGroup.GroupId }, createdCustomerGroup);
        }

        [HttpPut("{customerId}/{groupId}")]
        public async Task<IActionResult> UpdateCustomerGroup(int customerId, int groupId, [FromBody] UpdateCustomerGroupDto customerGroupDto)
        {
            await _customerGroupService.UpdateCustomerGroupAsync(customerId, groupId, customerGroupDto);
            return NoContent();
        }

        [HttpDelete("{customerId}/{groupId}")]
        public async Task<IActionResult> DeleteCustomerGroup(int customerId, int groupId)
        {
            await _customerGroupService.DeleteCustomerGroupAsync(customerId, groupId);
            return NoContent();
        }

        [HttpGet("by-customer/{customerId}")]
        public async Task<IActionResult> GetGroupsByCustomerId(int customerId)
        {
            var groups = await _customerGroupService.GetGroupsByCustomerIdAsync(customerId);
            return Ok(groups);
        }

        [HttpGet("by-group/{groupId}")]
        public async Task<IActionResult> GetCustomersByGroupId(int groupId)
        {
            var customers = await _customerGroupService.GetCustomersByGroupIdAsync(groupId);
            return Ok(customers);
        }
    }
}
