using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.QueryParameters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit;

namespace ProducingAPI.Controllers.Entity.Customers.CustomerCredit
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerCreditApplicationsController(ICustomerCreditApplicationService customerCreditApplicationService) : ControllerBase
    {
        private readonly ICustomerCreditApplicationService _customerCreditApplicationService = customerCreditApplicationService;

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] CreditApplicationQueryParameters parameters)
        {
            var result = await _customerCreditApplicationService.GetPagedAsync(parameters);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var dto = await _customerCreditApplicationService.GetByIdAsync(id);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerCreditApplicationDto dto)
        {
            try
            {
                var createdId = await _customerCreditApplicationService.CreateAsync(dto);
                return CreatedAtAction(nameof(Get), new { id = createdId }, createdId);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerCreditApplicationDto dto)
        {
            try
            {
                await _customerCreditApplicationService.UpdateAsync(id, dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateCreditApplicationStatusDto dto)
        {
            try
            {
                await _customerCreditApplicationService.UpdateStatusAsync(id, dto.StatusId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _customerCreditApplicationService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
