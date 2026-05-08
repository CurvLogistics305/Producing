using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerStatus;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;

namespace ProducingAPI.Controllers.Entity.Customers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerStatusesController(ICustomerStatusService customerStatusService) : ControllerBase
    {
        private readonly ICustomerStatusService _customerStatusService = customerStatusService;

        [HttpGet("{customerStatusId}")]
        public async Task<IActionResult> GetCustomerStatusById(int customerStatusId)
        {
            var customerStatus = await _customerStatusService.GetCustomerStatusByIdAsync(customerStatusId);

            if (customerStatus == null)
                return NotFound();

            return Ok(customerStatus);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCustomerStatuses()
        {
            var customerStatuses = await _customerStatusService.GetAllCustomerStatusesAsync();
            return Ok(customerStatuses);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomerStatus([FromBody] CreateCustomerStatusDto dto)
        {
            var createdCustomerStatusId = await _customerStatusService.CreateCustomerStatusAsync(dto);
            var createdCustomerStatus = await _customerStatusService.GetCustomerStatusByIdAsync(createdCustomerStatusId);

            return CreatedAtAction(nameof(GetCustomerStatusById), new { customerStatusId = createdCustomerStatusId }, createdCustomerStatus);
        }

        [HttpPut("{customerStatusId}")]
        public async Task<IActionResult> UpdateCustomerStatus(int customerStatusId, [FromBody] UpdateCustomerStatusDto customerStatusDto)
        {
            await _customerStatusService.UpdateCustomerStatusAsync(customerStatusId, customerStatusDto);
            return NoContent();
        }

        [HttpDelete("{customerStatusId}")]
        public async Task<IActionResult> DeleteCustomerStatus(int customerStatusId)
        {
            await _customerStatusService.DeleteCustomerStatusAsync(customerStatusId);
            return NoContent();
        }
    }
}
