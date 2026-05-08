using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditSupplierReference;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit;

namespace ProducingAPI.Controllers.Entity.Customers.CustomerCredit
{
    [Route("api/[controller]")]
    [ApiController]
    public class CreditSupplierReferencesController(ICreditSupplierReferenceService supplierService) : ControllerBase
    {
        private readonly ICreditSupplierReferenceService _supplierService = supplierService;

        // GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            try
            {
                var result = await _supplierService.GetByIdAsync(id);
                return Ok(result);
            }
            catch
            {
                return NotFound(new { message = "Supplier reference not found" });
            }
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCreditSupplierReferenceDto dto)
        {
            try
            {
                var id = await _supplierService.CreateAsync(dto);
                return CreatedAtAction(nameof(Get), new { id }, id);
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        // UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCreditSupplierReferenceDto dto)
        {
            try
            {
                await _supplierService.UpdateAsync(id, dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _supplierService.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
