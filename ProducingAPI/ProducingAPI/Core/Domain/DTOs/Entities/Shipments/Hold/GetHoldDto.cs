namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Hold
{
    public class GetHoldDto
    {
        public string HoldId { get; set; }
        public string SourceId { get; set; }
        public double AmountDue { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public string Currency { get; set; }
        public int CreatedAtShipmentDateId { get; set; } //ShipmentDate => Created at
        //public GetShipmentDateDto CreatedAt { get; set; }  // Injected ShipmentDate DTO

        public int ResolvedAtShipmentDateId { get; set; } //ShipmentDate => Resolved at
        //public GetShipmentDateDto ResolvedAt { get; set; }  // Injected ShipmentDate DTO
    }
}
