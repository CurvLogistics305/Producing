namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.ShipmentEndDate
{
    public class CreateShipmentEndDateDto
    {
        public int Flex { get; set; }
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
    }
}
