namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatusHistory
{
    public class CreateOrderStatusHistoryDto
    {
        public int OrderId { get; set; }
        public int OrderStatusId { get; set; }
        public string UpdatedByUserId { get; set; }

        public string? Comment { get; set; }
    }
}
