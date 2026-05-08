using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class ShipmentAttribute
    {
        [Key]
        public int ShipmentAttributeId { get; set; }

        public int ArrivalShipmentDateId { get; set; }
        [ForeignKey("ArrivalShipmentDateId")]
        public ShipmentStartDate Arrival { get; set; }

        public int DepartedShipmentDateId { get; set; }
        [ForeignKey("DepartedShipmentDateId")]
        public ShipmentStartDate Departed { get; set; }
    }
}
