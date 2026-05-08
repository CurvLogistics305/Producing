using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.ShipmentStartDate;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentRange
{
    public class GetAppointmentRangeDto
    {
        public int AppointmentRangeId { get; set; }
        public GetShipmentStartDateDto From { get; set; }  // Injected ShipmentDate DTO
        public GetShipmentStartDateDto To { get; set; }  // Injected ShipmentDate DTO
    }
}
