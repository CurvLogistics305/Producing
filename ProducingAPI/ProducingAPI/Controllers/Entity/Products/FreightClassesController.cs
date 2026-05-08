using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.FreightClass;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;

namespace ProducingAPI.Controllers.Entity.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class FreightClassesController(IFreightClassService freightClassService) : ControllerBase
    {
        private readonly IFreightClassService _freightClassService = freightClassService;

        [HttpGet("{freightClassId}")]
        public async Task<IActionResult> GetFreightClassById(int freightClassId)
        {
            var freightClass = await _freightClassService.GetFreightClassByIdAsync(freightClassId);

            if (freightClass == null)
                return NotFound();

            return Ok(freightClass);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFreightClasses()
        {
            var freightClasses = await _freightClassService.GetAllFreightClassesAsync();
            return Ok(freightClasses);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFreightClass([FromBody] CreateFreightClassDto freightClassDto)
        {
            var createdFreightClassId = await _freightClassService.CreateFreightClassAsync(freightClassDto);
            var createdFreightClass = await _freightClassService.GetFreightClassByIdAsync(createdFreightClassId);
            return CreatedAtAction(nameof(GetFreightClassById), new { freightClassId = createdFreightClassId }, createdFreightClass);
        }

        [HttpPut("{freightClassId}")]
        public async Task<IActionResult> UpdateFreightClass(int freightClassId, [FromBody] UpdateFreightClassDto freightClassDto)
        {
            await _freightClassService.UpdateFreightClassAsync(freightClassId, freightClassDto);
            return NoContent();
        }

        [HttpDelete("{freightClassId}")]
        public async Task<IActionResult> DeleteFreightClass(int freightClassId)
        {
            await _freightClassService.DeleteFreightClassAsync(freightClassId);
            return NoContent();
        }
    }
}
