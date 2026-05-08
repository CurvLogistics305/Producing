namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentAttribute
{
    public class GetShipmentAttributeDto
    {
        public int ShipmentAttributeId { get; set; }
        public int ArrivalShipmentDateId { get; set; }
        //public GetShipmentDateDto Arrival { get; set; }  // Injected ShipmentDate DTO for Arrival
        public int DepartedShipmentDateId { get; set; }
        //public GetShipmentDateDto Departed { get; set; }  // Injected ShipmentDate DTO for Departed
    }
}
