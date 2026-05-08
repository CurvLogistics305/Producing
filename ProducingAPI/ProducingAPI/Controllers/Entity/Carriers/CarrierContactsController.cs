using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierContact;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Carriers;

namespace ProducingAPI.Controllers.Entity.Carriers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarrierContactsController : ControllerBase
    {
        private readonly ICarrierContactService _service;

        public CarrierContactsController(ICarrierContactService service)
        {
            _service = service;
        }

        [HttpGet("{carrierContactId}")]
        public async Task<IActionResult> GetCarrierContactById(int carrierContactId)
        {
            try
            {
                var result = await _service.GetCarrierContactByIdAsync(carrierContactId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCarrierContacts()
        {
            var result = await _service.GetCarrierContactsByCarrierIdAsync(0);
            // Optional: If you want a real GET ALL method, add a repo method GetAllAsync().
            return Ok(result);
        }

        [HttpGet("by-carrier/{carrierId}")]
        public async Task<IActionResult> GetByCarrier(int carrierId)
        {
            var result = await _service.GetCarrierContactsByCarrierIdAsync(carrierId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCarrierContact([FromBody] CreateCarrierContactDto dto)
        {
            try
            {
                var id = await _service.CreateCarrierContactAsync(dto);
                return CreatedAtAction(nameof(GetCarrierContactById), new { carrierContactId = id }, dto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        [HttpPut("{carrierContactId}")]
        public async Task<IActionResult> UpdateCarrierContact(int carrierContactId, [FromBody] UpdateCarrierContactDto dto)
        {
            try
            {
                await _service.UpdateCarrierContactAsync(carrierContactId, dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message });
            }
        }

        [HttpDelete("{carrierContactId}")]
        public async Task<IActionResult> DeleteCarrierContact(int carrierContactId)
        {
            try
            {
                await _service.DeleteCarrierContactAsync(carrierContactId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }
    }
}
