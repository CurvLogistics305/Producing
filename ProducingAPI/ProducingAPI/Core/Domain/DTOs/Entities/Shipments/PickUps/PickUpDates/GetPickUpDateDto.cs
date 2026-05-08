namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps.PickUpDates
{
    public class GetPickUpDateDto
    {
        public int PickUpDateId { get; set; }
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
        public bool HasTime { get; set; }
        public int PickUpId { get; set; }
        //public GetPickUpDto PickUp { get; set; }  // Injected PickUp DTO
    }
}
