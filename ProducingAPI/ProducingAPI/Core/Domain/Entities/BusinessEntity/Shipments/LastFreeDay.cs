using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class LastFreeDay
    {
        [Key]
        public int LastFreeDayId { get; set; }
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
        public bool HasTime { get; set; }
    }
}
