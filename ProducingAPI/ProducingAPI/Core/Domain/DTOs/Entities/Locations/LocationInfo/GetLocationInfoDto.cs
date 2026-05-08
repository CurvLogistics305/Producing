namespace ProducingAPI.Core.Domain.DTOs.Entities.Locations.LocationInfo
{
    public class GetLocationInfoDto
    {
        public int LocationInfoId { get; set; }

        public int LocationId { get; set; }
        public GetLocationDto? Location { get; set; }

        public int? AppointmentId { get; set; }
    }
}
