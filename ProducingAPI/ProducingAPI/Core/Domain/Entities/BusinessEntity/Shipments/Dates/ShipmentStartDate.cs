using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates
{
    public class ShipmentStartDate
    {
        [Key]
        public int ShipmentStartDateId { get; set; }
        public string Type { get; set; }
        public DateTime Date { get; set; }
        public string TimeZone { get; set; }

        public ICollection<IntegrationMetadataShipmentDate> IntegrationMetadataShipmentDates { get; set; }
    }
}
