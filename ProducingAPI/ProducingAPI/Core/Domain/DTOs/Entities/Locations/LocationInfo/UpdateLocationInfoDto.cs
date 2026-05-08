namespace ProducingAPI.Core.Domain.DTOs.Entities.Locations.LocationInfo
{
    public class UpdateLocationInfoDto
    {
        public int LocationId { get; set; }
        public int? AppointmentId { get; set; }
    }
}
