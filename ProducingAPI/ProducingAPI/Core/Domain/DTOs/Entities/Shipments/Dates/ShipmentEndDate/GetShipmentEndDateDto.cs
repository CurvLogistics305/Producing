namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.ShipmentEndDate
{
    public class GetShipmentEndDateDto
    {
        public int ShipmentEndDateId { get; set; }
        public int Flex { get; set; }
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
    }
}
