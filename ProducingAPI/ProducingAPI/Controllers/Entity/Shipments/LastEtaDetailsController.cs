using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.LastEtaDetail;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class LastEtaDetailsController : ControllerBase
    {
        private readonly ILastEtaDetailService _lastEtaDetailService;

        public LastEtaDetailsController(ILastEtaDetailService lastEtaDetailService)
        {
            _lastEtaDetailService = lastEtaDetailService;
        }

        [HttpGet("{lastEtaDetailId}")]
        public async Task<IActionResult> GetLastEtaDetailById(int lastEtaDetailId)
        {
            var lastEtaDetail = await _lastEtaDetailService.GetLastEtaDetailByIdAsync(lastEtaDetailId);

            if (lastEtaDetail == null)
                return NotFound();

            return Ok(lastEtaDetail);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLastEtaDetails()
        {
            var lastEtaDetails = await _lastEtaDetailService.GetAllLastEtaDetailsAsync();
            return Ok(lastEtaDetails);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLastEtaDetail([FromBody] CreateLastEtaDetailDto lastEtaDetailDto)
        {
            var createdLastEtaDetailId = await _lastEtaDetailService.CreateLastEtaDetailAsync(lastEtaDetailDto);
            return CreatedAtAction(nameof(GetLastEtaDetailById), new { lastEtaDetailId = createdLastEtaDetailId }, lastEtaDetailDto);
        }

        [HttpPut("{lastEtaDetailId}")]
        public async Task<IActionResult> UpdateLastEtaDetail(int lastEtaDetailId, [FromBody] UpdateLastEtaDetailDto lastEtaDetailDto)
        {
            await _lastEtaDetailService.UpdateLastEtaDetailAsync(lastEtaDetailId, lastEtaDetailDto);
            return NoContent();
        }

        [HttpDelete("{lastEtaDetailId}")]
        public async Task<IActionResult> DeleteLastEtaDetail(int lastEtaDetailId)
        {
            await _lastEtaDetailService.DeleteLastEtaDetailAsync(lastEtaDetailId);
            return NoContent();
        }
    }
}
