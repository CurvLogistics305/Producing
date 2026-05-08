namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentStatus
{
    public class UpdateShipmentStatusDto
    {
        public string StatusCode { get; set; }
        public string Notes { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string NextLocationType { get; set; }
        public int GlobalLocationId { get; set; }
        public int RunningLateId { get; set; }
    }
}
