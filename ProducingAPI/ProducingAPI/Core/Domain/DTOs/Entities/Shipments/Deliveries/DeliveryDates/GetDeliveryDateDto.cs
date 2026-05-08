namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries.DeliveryDates
{
    public class GetDeliveryDateDto
    {
        public int DeliveryDateId { get; set; }
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
        public bool HasTime { get; set; }
        public int DeliveryId { get; set; }
        //public GetDeliveryDto Delivery { get; set; }  // Injected Delivery DTO
    }
}
