using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates
{
    public class PlannedAppointmentDate
    {
        [Key]
        public int PlannedAppointmentDateId { get; set; }

        public string SchedulingType { get; set; }

        public int AppointmentRangeId { get; set; }
        [ForeignKey("AppointmentRangeId")]
        public AppointmentRange AppointmentRange { get; set; }
    }
}
