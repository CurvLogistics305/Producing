namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries.DeliveryLocations
{
    public class GetDeliveryLocationDto
    {
        public int DeliveryLocationId { get; set; }
        public int GlobalShipLocationId { get; set; }
        public string Name { get; set; }
        public int LocationId { get; set; }
        //public GetLocationDto Location { get; set; }  // Injected Location DTO
        public ICollection<int> ProductDeliveryLocationIds { get; set; }  // Injected ProductDeliveryLocation DTO
    }
}
