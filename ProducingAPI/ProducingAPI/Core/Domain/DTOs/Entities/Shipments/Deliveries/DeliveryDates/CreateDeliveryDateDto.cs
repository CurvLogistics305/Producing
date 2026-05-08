namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries.DeliveryDates
{
    public class CreateDeliveryDateDto
    {
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
        public bool HasTime { get; set; }
        public int DeliveryId { get; set; }
    }
}
