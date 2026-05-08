namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries
{
    public class UpdateDeliveryDto
    {
        public int? LocationId { get; set; }

        public DateTime? PlannedDateTime { get; set; }
        public DateTime? ActualArrival { get; set; }
    }
}
