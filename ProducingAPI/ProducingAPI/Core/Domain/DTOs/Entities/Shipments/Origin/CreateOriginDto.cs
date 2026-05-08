namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Origin
{
    public class CreateOriginDto
    {
        public string Name { get; set; }
        public string TimeZone { get; set; }
        public int AddressId { get; set; }
    }
}
