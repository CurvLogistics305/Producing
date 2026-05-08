using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerContact;
using ProducingAPI.Core.Services.Entities.Interfaces.Customers;

namespace ProducingAPI.Controllers.Entity.Customers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerContactsController(ICustomerContactService customerContactService) : ControllerBase
    {
        private readonly ICustomerContactService _customerContactService = customerContactService;

        [HttpGet("{customerContactId}")]
        public async Task<IActionResult> GetCustomerContactById(int customerContactId)
        {
            try
            {
                var customerContact = await _customerContactService.GetCustomerContactByIdAsync(customerContactId);
                return Ok(customerContact);
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCustomerContacts()
        {
            var customerContacts = await _customerContactService.GetAllCustomerContactsAsync();
            return Ok(customerContacts);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomerContact([FromBody] CreateCustomerContactDto customerContactDto)
        {
            try
            {
                var createdCustomerContactId = await _customerContactService.CreateCustomerContactAsync(customerContactDto);
                return CreatedAtAction(nameof(GetCustomerContactById), new { customerContactId = createdCustomerContactId }, customerContactDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        [HttpPut("{customerContactId}")]
        public async Task<IActionResult> UpdateCustomerContact(int customerContactId, [FromBody] UpdateCustomerContactDto customerContactDto)
        {
            try
            {
                await _customerContactService.UpdateCustomerContactAsync(customerContactId, customerContactDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        [HttpDelete("{customerContactId}")]
        public async Task<IActionResult> DeleteCustomerContact(int customerContactId)
        {
            try
            {
                await _customerContactService.DeleteCustomerContactAsync(customerContactId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }
    }
}
