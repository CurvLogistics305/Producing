namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShare
{
    public class CreateOrderSharesDto
    {
        public int OrderId { get; set; }
        public List<string> UserIds { get; set; } = [];
    }
}
