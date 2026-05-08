using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.IntegrationMetadata.IntegrationMetadataShipmentDate;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.IntegrationMetadata
{
    public class GetIntegrationMetadataDto
    {
        public int IntegrationMetadataId { get; set; }
        public string Type { get; set; }
        public string CurrentLocation { get; set; }
        public string Status { get; set; }
        public string YardLocation { get; set; }
        public string ContainerTerminal { get; set; }
        public int DestinationId { get; set; }  // Injected Destination DTO
        public List<GetIntegrationMetadataShipmentDateDto> IntegrationMetadataShipmentDates { get; set; } // List of related shipment dates
    }
}
