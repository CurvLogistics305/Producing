namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.IntegrationMetadata
{
    public class CreateIntegrationMetadataDto
    {
        public string Type { get; set; }

        public string CurrentLocation { get; set; }

        public string Status { get; set; }
        public string YardLocation { get; set; }
        public string ContainerTerminal { get; set; }

        public int DestinationId { get; set; }

        // List of ShipmentDate IDs associated with this IntegrationMetadata
        public List<int> ShipmentDateIds { get; set; }
    }
}
