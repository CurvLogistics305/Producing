using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes
{
    public class Route
    {
        [Key]
        public int RouteId { get; set; }
        public int GlobalLocationId { get; set; }

        public string StopType { get; set; }

        public int AddressId { get; set; }
        [ForeignKey("AddressId")]
        public Address Address { get; set; }

        public int Sequence { get; set; }
        public string State { get; set; }
        public string AppointmentNo { get; set; }

        public int AppointmentId { get; set; }
        [ForeignKey("AppointmentId")]
        public Appointment Appointment { get; set; }

        public int OriginalAppointmentId { get; set; }
        [ForeignKey("OriginalAppointmentId")]
        public Appointment OriginalAppointment { get; set; }

        public int ShipmentAttributeId { get; set; }
        [ForeignKey("ShipmentAttributeId")]
        public ShipmentAttribute ShipmentAttribute { get; set; }

        public ICollection<OrderRoute> OrderRoutes { get; set; }
    }
}
