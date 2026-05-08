using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }
        public string ConfirmationNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string TimeZone { get; set; }
        public bool HasTime { get; set; }

        //public int? AppointmentAttributeId { get; set; }
        //[ForeignKey("AppointmentAttributeId")]
        //public AppointmentAttribute AppointmentAttribute { get; set; }
    }
}
