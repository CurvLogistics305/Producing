namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Hold
{
    public class UpdateHoldDto
    {
        public string HoldId { get; set; }
        public string SourceId { get; set; }
        public double AmountDue { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public string Currency { get; set; }
        public int CreatedAtShipmentDateId { get; set; }
        public int ResolvedAtShipmentDateId { get; set; }
    }
}
