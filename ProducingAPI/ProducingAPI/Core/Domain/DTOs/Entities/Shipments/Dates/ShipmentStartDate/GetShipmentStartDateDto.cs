namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.ShipmentStartDate
{
    public class GetShipmentStartDateDto
    {
        public int ShipmentStartDateId { get; set; }
        public string Type { get; set; }
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
    }
}
