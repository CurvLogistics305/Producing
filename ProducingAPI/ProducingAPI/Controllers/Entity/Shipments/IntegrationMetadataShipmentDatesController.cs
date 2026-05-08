using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.IntegrationMetadata.IntegrationMetadataShipmentDate;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class IntegrationMetadataShipmentDatesController(IIntegrationMetadataShipmentDateService integrationMetadataShipmentDatesService) : ControllerBase
    {
        private readonly IIntegrationMetadataShipmentDateService _integrationMetadataShipmentDatesService = integrationMetadataShipmentDatesService;

        [HttpGet]
        public async Task<IActionResult> GetAllIntegrationMetadataShipmentDates()
        {
            var integrationMetadataShipmentDates = await _integrationMetadataShipmentDatesService.GetAllIntegrationMetadaShipmentDatesAsync();
            return Ok(integrationMetadataShipmentDates);
        }

        [HttpGet("{integrationMetadataId}/{shipmentDateId}")]
        public async Task<IActionResult> GetIntegrationMetadataShipmentDateByIds(int integrationMetadataId, int shipmentDateId)
        {
            var integrationMetadataShipmentDate = await _integrationMetadataShipmentDatesService.GetIntegrationMetadaShipmentDateByIdsAsync(integrationMetadataId, shipmentDateId);

            if (integrationMetadataShipmentDate == null)
                return NotFound();

            return Ok(integrationMetadataShipmentDate);
        }

        [HttpPost]
        public async Task<IActionResult> CreateIntegrationMetadataShipmentDate([FromBody] CreateIntegrationMetadataShipmentDateDto createIntegrationMetadataShipmentDto)
        {
            var (IntegrationMetadataId, ShipmentDateId) = await _integrationMetadataShipmentDatesService.CreateIntegrationMetadataShipmentDateAsync(createIntegrationMetadataShipmentDto);

            return CreatedAtAction(
                nameof(GetIntegrationMetadataShipmentDateByIds),
                new
                {
                    integrationMetadataId = IntegrationMetadataId,
                    shipmentDateId = ShipmentDateId
                },
                createIntegrationMetadataShipmentDto);
        }

        [HttpDelete("{integrationMetadataId}/{shipmentDateId}")]
        public async Task<IActionResult> DeleteIntegrationMetadataShipmentDate(int integrationMetadataId, int shipmentDateId)
        {
            await _integrationMetadataShipmentDatesService.DeleteIntegrationMetadataShipmentDateAsync(integrationMetadataId, shipmentDateId);
            return NoContent();
        }
    }
}
