using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates
{
    public class AppointmentService
    {
        [Key]
        public int AppointmentServiceId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
