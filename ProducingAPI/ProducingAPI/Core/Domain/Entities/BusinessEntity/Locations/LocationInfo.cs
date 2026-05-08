using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations
{
    public class LocationInfo
    {
        [Key]
        public int LocationInfoId { get; set; }

        public int LocationId { get; set; }
        [ForeignKey("LocationId")]
        public Location Location { get; set; }

        public int? AppointmentId { get; set; }
        //[ForeignKey("AppointmentId")]
        public Appointment? Appointment { get; set; }
    }
}
