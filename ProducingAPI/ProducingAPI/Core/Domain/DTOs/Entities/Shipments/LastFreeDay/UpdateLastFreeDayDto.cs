namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.LastFreeDay
{
    public class UpdateLastFreeDayDto
    {
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
        public bool HasTime { get; set; }
    }
}
