namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.ShipmentStartDate
{
    public class UpdateShipmentStartDateDto
    {
        public string Type { get; set; }

        public DateTime Date { get; set; }

        public string TimeZone { get; set; }
    }
}
