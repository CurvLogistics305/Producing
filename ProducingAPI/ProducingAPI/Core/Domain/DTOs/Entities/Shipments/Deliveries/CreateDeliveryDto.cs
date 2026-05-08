namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries
{
    public class CreateDeliveryDto
    {
        public int? LocationId { get; set; }

        public DateTime? PlannedDateTime { get; set; }
        public DateTime? ActualArrival { get; set; }
    }
}
