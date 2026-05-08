namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Detination
{
    public class CreateDestinationDto
    {
        public string Name { get; set; }
        public string Location { get; set; }
        public string TimeZone { get; set; }
        public int LastFreeDayId { get; set; }
        public int ShipmentDateId { get; set; }
        public int AddressId { get; set; }
    }
}
