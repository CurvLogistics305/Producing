using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CustomerCreditStatus;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit;

namespace ProducingAPI.Controllers.Entity.Customers.CustomerCredit
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerCreditStatusesController(ICustomerCreditStatusService customerCreditStatusService) : ControllerBase
    {
        private readonly ICustomerCreditStatusService _customerCreditStatusService = customerCreditStatusService;

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _customerCreditStatusService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await _customerCreditStatusService.GetByIdAsync(id));

        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerCreditStatusDto dto)
        {
            var createdCustomerCreditStatusId = await _customerCreditStatusService.CreateAsync(dto);
            var createdCustomerCreditStatus = await _customerCreditStatusService.GetByIdAsync(createdCustomerCreditStatusId);

            return CreatedAtAction(nameof(GetById), new { customerCreditStatusId = createdCustomerCreditStatusId }, createdCustomerCreditStatus);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateCustomerCreditStatusDto dto)
        {
            await _customerCreditStatusService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _customerCreditStatusService.DeleteAsync(id);
            return NoContent();
        }
    }
}
