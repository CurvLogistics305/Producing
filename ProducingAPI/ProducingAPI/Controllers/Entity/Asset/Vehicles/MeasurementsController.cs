using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.Measurement;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles;

namespace ProducingAPI.Controllers.Entity.Asset.Vehicles
{
    [Route("api/[controller]")]
    [ApiController]
    public class MeasurementsController : ControllerBase
    {
        private readonly IMeasurementService _measurementService;

        public MeasurementsController(IMeasurementService measurementService)
        {
            _measurementService = measurementService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMeasurements()
        {
            var measurements = await _measurementService.GetAllMeasurementsAsync();
            return Ok(measurements);
        }

        [HttpGet("{measurementId}")]
        public async Task<IActionResult> GetMeasurementById(int measurementId)
        {
            var measurement = await _measurementService.GetMeasurementByIdAsync(measurementId);
            return Ok(measurement);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMeasurement([FromBody] CreateMeasurementDto measurementDto)
        {
            var createdMeasurementId = await _measurementService.CreateMeasurementAsync(measurementDto);
            return CreatedAtAction(nameof(GetMeasurementById), new { measurementId = createdMeasurementId }, measurementDto);
        }

        [HttpPut("{measurementId}")]
        public async Task<IActionResult> UpdateMeasurement(int measurementId, [FromBody] UpdateMeasurementDto measurementDto)
        {
            await _measurementService.UpdateMeasurementAsync(measurementId, measurementDto);
            return NoContent();
        }

        [HttpDelete("{measurementId}")]
        public async Task<IActionResult> DeleteMeasurement(int measurementId)
        {
            await _measurementService.DeleteMeasurementAsync(measurementId);
            return NoContent();
        }
    }
}
