namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.LastFreeDay
{
    public class GetLastFreeDayDto
    {
        public int LastFreeDayId { get; set; }
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
        public bool HasTime { get; set; }
    }
}
