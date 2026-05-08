namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders
{
    public class LegacyPoAvailabilityDto
    {
        public int LegacyPo { get; set; }
        public bool IsAvailable { get; set; }
        public int? ExistingOrderId { get; set; }
        public string? ExistingCustomId { get; set; }
        public int? ExistingPoNumber { get; set; }
    }
}
