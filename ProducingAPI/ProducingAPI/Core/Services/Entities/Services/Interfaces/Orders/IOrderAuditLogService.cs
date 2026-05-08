using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderAuditLog;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders
{
    public interface IOrderAuditLogService
    {
        Task<List<GetOrderAuditLogDto>> GetByOrderIdAsync(int orderId);
        Task BatchCreateAsync(BatchCreateOrderAuditLogDto dto);
    }
}
