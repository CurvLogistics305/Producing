using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.QueryParameters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;

namespace ProducingAPI.Controllers.Entity.Customers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController(ICustomerService customerService) : ControllerBase
    {
        private readonly ICustomerService _customerService = customerService;

        [HttpGet("{customerId}")]
        public async Task<IActionResult> GetCustomerById(int customerId)
        {
            try
            {
                var customer = await _customerService.GetCustomerByIdAsync(customerId);
                return Ok(customer);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedCustomers([FromQuery] CustomerQueryParameters parameters)
        {
            var result = await _customerService.GetCustomersPaginatedAsync(parameters);
            return Ok(result);
        }

        [HttpGet("pagedShippers")]
        public async Task<IActionResult> GetPagedShippers([FromQuery] CustomerQueryParameters parameters)
        {
            var result = await _customerService.GetShippersAsync(parameters);
            return Ok(result);
        }

        [HttpGet("pagedGrowers")]
        public async Task<IActionResult> GetPagedGrowers([FromQuery] CustomerQueryParameters parameters)
        {
            var result = await _customerService.GetGrowersAsync(parameters);
            return Ok(result);
        }

        [HttpGet("by-roles")]
        public async Task<IActionResult> GetCustomersByRoles([FromQuery] int[] roles)
        {
            var customers = await _customerService.GetCustomersAsync(roles);
            return Ok(customers);
        }

        //NOTE: TO BE IGNORED
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _customerService.GetAllCustomersAsync();
            return Ok(customers);
        }

        [HttpPut("{customerId}")]
        public async Task<IActionResult> UpdateCustomer(int customerId, [FromBody] UpdateCustomerDto customerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _customerService.UpdateCustomerAsync(customerId, customerDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{customerId}")]
        public async Task<IActionResult> DeleteCustomer(int customerId)
        {
            try
            {
                await _customerService.DeleteCustomerAsync(customerId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPost("CreateCompleteCustomer")]
        public async Task<IActionResult> CreateCompleteCustomer([FromBody] CreateCompleteCustomerDto dto)
        {
            // Ensure DTO is valid
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Pass the DTO to the service
                var customerId = await _customerService.CreateCompleteCustomerAsync(dto);

                // Fetch the created customer
                var createdCustomer = await _customerService.GetCustomerByIdAsync(customerId);

                if (createdCustomer == null)
                    return NotFound("Created Customer not found.");

                // Return the created customer ID and DTO
                return CreatedAtAction(nameof(GetCustomerById), new { customerId }, createdCustomer);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{customerId}/all-emails")]
        public async Task<IActionResult> GetAllEmails(int customerId)
        {
            var emails = await _customerService.GetAllEmailsAsync(customerId);
            return Ok(emails);
        }

        //Customer Credit
        [HttpGet("{customerId}/balance")]
        public async Task<IActionResult> GetBalance(int customerId)
        {
            var balance = await _customerService.GetBalanceAsync(customerId);
            return Ok(balance);
        }

        [HttpGet("{customerId}/can-afford")]
        public async Task<IActionResult> CanAfford(
            int customerId,
            [FromQuery] decimal amount)
        {
            var result = await _customerService.CanAffordAsync(customerId, amount);
            return Ok(result);
        }
    }
}

//[HttpPost]
//public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerDto customerDto)
//{
//    if (!ModelState.IsValid)
//        return BadRequest(ModelState);

//    try
//    {
//        var createdCustomerId = await _customerService.CreateCustomerAsync(customerDto);
//        return CreatedAtAction(nameof(GetCustomerById), new { customerId = createdCustomerId }, customerDto);
//    }
//    catch (Exception ex)
//    {
//        return BadRequest(new { message = ex.Message });
//    }
//}