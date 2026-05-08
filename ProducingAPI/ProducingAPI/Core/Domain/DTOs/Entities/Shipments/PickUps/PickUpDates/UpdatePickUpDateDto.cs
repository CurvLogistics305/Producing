namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps.PickUpDates
{
    public class UpdatePickUpDateDto
    {
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
        public bool HasTime { get; set; }
        public int PickUpId { get; set; }
    }
}
