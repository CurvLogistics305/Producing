using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates
{
    public class AppointmentRange
    {
        [Key]
        public int AppointmentRangeId { get; set; }

        public int FromShipmentDateId { get; set; }
        [ForeignKey("FromShipmentDateId")]
        public ShipmentStartDate From { get; set; }

        public int ToShipmentDateId { get; set; }
        [ForeignKey("ToShipmentDateId")]
        public ShipmentStartDate To { get; set; }
    }
}
