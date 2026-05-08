namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderAuditLog
{
    public class BatchCreateOrderAuditLogDto
    {
        public List<CreateOrderAuditLogDto> Logs { get; set; } = [];
    }
}
