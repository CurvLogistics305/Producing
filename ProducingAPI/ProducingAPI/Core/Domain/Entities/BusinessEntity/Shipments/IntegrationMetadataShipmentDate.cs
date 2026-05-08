using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class IntegrationMetadataShipmentDate
    {
        public int IntegrationMetadataId { get; set; }
        public IntegrationMetadata IntegrationMetadata { get; set; }

        public int ShipmentDateId { get; set; }
        public ShipmentStartDate ShipmentDate { get; set; }
    }
}
