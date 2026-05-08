namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentRange
{
    public class CreateAppointmentRangeDto
    {
        public int FromShipmentDateId { get; set; }
        public int ToShipmentDateId { get; set; }
    }
}
