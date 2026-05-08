using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.IntegrationMetadata;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class IntegrationMetadatasController : ControllerBase
    {
        private readonly IIntegrationMetadataService _integrationMetadataService;

        public IntegrationMetadatasController(IIntegrationMetadataService integrationMetadataService)
        {
            _integrationMetadataService = integrationMetadataService;
        }

        [HttpGet("{integrationMetadataId}")]
        public async Task<IActionResult> GetIntegrationMetadataById(int integrationMetadataId)
        {
            try
            {
                var integrationMetadata = await _integrationMetadataService.GetIntegrationMetadataByIdAsync(integrationMetadataId);
                return Ok(integrationMetadata);
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllIntegrationMetadatas()
        {
            var integrationMetadatas = await _integrationMetadataService.GetAllIntegrationMetadatasAsync();
            return Ok(integrationMetadatas);
        }

        [HttpPost]
        public async Task<IActionResult> CreateIntegrationMetadata([FromBody] CreateIntegrationMetadataDto integrationMetadataDto)
        {
            var createdIntegrationMetadataId = await _integrationMetadataService.CreateIntegrationMetadataAsync(integrationMetadataDto);
            return CreatedAtAction(nameof(GetIntegrationMetadataById), new { integrationMetadataId = createdIntegrationMetadataId }, integrationMetadataDto);
        }

        [HttpPut("{integrationMetadataId}")]
        public async Task<IActionResult> UpdateIntegrationMetadata(int integrationMetadataId, [FromBody] UpdateIntegrationMetadataDto integrationMetadataDto)
        {
            try
            {
                await _integrationMetadataService.UpdateIntegrationMetadataAsync(integrationMetadataId, integrationMetadataDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }

        [HttpDelete("{integrationMetadataId}")]
        public async Task<IActionResult> DeleteIntegrationMetadata(int integrationMetadataId)
        {
            try
            {
                await _integrationMetadataService.DeleteIntegrationMetadataAsync(integrationMetadataId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { ex.Message });
            }
        }
    }
}
