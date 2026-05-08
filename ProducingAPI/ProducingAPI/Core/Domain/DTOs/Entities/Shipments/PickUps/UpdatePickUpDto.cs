namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps
{
    public class UpdatePickUpDto
    {
        public int LocationId { get; set; }

        public DateTime? PlannedDateTime { get; set; }
        public DateTime? ActualArrival { get; set; }
    }
}
