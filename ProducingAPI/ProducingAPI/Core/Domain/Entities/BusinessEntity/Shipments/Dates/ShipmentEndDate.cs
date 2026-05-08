using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates
{
    public class ShipmentEndDate
    {
        [Key]
        public int ShipmentEndDateId { get; set; }
        public int Flex { get; set; }
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }
    }
}
