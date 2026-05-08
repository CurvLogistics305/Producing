namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries.DeliveryLocations
{
    public class UpdateDeliveryLocationDto
    {
        public int GlobalShipLocationId { get; set; }

        public string Name { get; set; }

        public int LocationId { get; set; }
    }
}
