namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps
{
    public class GetPickUpDto
    {
        public int PickUpId { get; set; }
        public int? LocationId { get; set; }
        public DateTime? PlannedDateTime { get; set; }
        public DateTime? ActualArrival { get; set; }
    }
}
