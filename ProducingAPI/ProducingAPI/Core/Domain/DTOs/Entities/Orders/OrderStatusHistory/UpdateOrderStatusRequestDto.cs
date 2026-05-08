namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatusHistory
{
    public class UpdateOrderStatusRequestDto
    {
        public int NewStatusId { get; set; }
        public string UpdatedByUserId { get; set; } // actor
        public string? Comment { get; set; }
    }
}
