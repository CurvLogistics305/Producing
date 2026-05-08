namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.IntegrationMetadata.IntegrationMetadataShipmentDate
{
    public class GetIntegrationMetadataShipmentDateDto
    {
        public int IntegrationMetadataId { get; set; }
        public int ShipmentDateId { get; set; }
        //public GetIntegrationMetadataDto IntegrationMetadata { get; set; } // Injected IntegrationMetadata DTO
        //public GetShipmentDateDto ShipmentDate { get; set; } // Injected ShipmentDate DTO
    }
}
