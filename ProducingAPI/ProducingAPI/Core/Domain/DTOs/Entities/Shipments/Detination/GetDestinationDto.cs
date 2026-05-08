namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Detination
{
    public class GetDestinationDto
    {
        public int DestinationId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string TimeZone { get; set; }
        public int LastFreeDayId { get; set; }  // Injected LastFreeDay DTO
        public int ShipmentDateId { get; set; }  // Injected ShipmentDate DTO a.k.a ETA
        public int AddressId { get; set; }  // Injected Address DTO
    }
}
