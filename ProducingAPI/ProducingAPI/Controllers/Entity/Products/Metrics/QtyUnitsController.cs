using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.QtyUnit;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;

namespace ProducingAPI.Controllers.Entity.Products.Metrics
{
    [Route("api/[controller]")]
    [ApiController]
    public class QtyUnitsController(IQtyUnitService qtyUnitService) : ControllerBase
    {
        private readonly IQtyUnitService _qtyUnitService = qtyUnitService;

        [HttpGet("{qtyUnitId}")]
        public async Task<IActionResult> GetQtyUnitById(int qtyUnitId)
        {
            var qtyUnit = await _qtyUnitService.GetQtyUnitByIdAsync(qtyUnitId);

            if (qtyUnit == null)
                return NotFound();

            return Ok(qtyUnit);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllQtyUnits()
        {
            var qtyUnits = await _qtyUnitService.GetAllQtyUnitsAsync();
            return Ok(qtyUnits);
        }

        [HttpPost]
        public async Task<IActionResult> CreateQtyUnit([FromBody] CreateQtyUnitDto qtyUnitDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdQtyUnitId = await _qtyUnitService.CreateQtyUnitAsync(qtyUnitDto);
            var qtyUnit = await _qtyUnitService.GetQtyUnitByIdAsync(createdQtyUnitId);
            return CreatedAtAction(nameof(GetQtyUnitById), new { qtyUnitId = createdQtyUnitId }, qtyUnit);
        }

        [HttpPut("{qtyUnitId}")]
        public async Task<IActionResult> UpdateQtyUnit(int qtyUnitId, [FromBody] UpdateQtyUnitDto qtyUnitDto)
        {
            await _qtyUnitService.UpdateQtyUnitAsync(qtyUnitId, qtyUnitDto);
            return NoContent();
        }

        [HttpDelete("{qtyUnitId}")]
        public async Task<IActionResult> DeleteQtyUnit(int qtyUnitId)
        {
            await _qtyUnitService.DeleteQtyUnitAsync(qtyUnitId);
            return NoContent();
        }
    }
}
