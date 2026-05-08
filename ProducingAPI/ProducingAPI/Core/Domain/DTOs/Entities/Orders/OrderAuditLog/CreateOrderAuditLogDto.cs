using ProducingAPI.Core.Domain.Enums;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderAuditLog
{
    public class CreateOrderAuditLogDto
    {
        public int OrderId { get; set; }
        public string UserId { get; set; }
        public OrderAuditEventType EventType { get; set; }
        public string? EntityLabel { get; set; }
        public int? EntityId { get; set; }
        public string? FieldName { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? Description { get; set; }
    }
}
