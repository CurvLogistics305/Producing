namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShare
{
    public class GetUserOrderShareDto
    {
        public int OrderId { get; set; }
        public string UserId { get; set; }

        public string? OrderCustomId { get; set; }
        public int? PONumber { get; set; } //LEGACY PO
    }
}
