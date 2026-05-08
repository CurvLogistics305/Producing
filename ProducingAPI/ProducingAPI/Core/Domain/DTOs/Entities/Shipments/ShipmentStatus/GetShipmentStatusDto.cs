namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentStatus
{
    public class GetShipmentStatusDto
    {
        public int ShipmentStatusId { get; set; }
        public string StatusCode { get; set; }
        public string Notes { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string NextLocationType { get; set; }
        public int GlobalLocationId { get; set; }
        public int RunningLateId { get; set; }  // Injected RunningLate DTO

        //NOTE: SPO DIHET
        public ICollection<int> LocationIds { get; set; }  // Injected Location DTO
        public ICollection<int> ShipmentDateIds { get; set; }  // Injected ShipmentDate DTO
    }
}
