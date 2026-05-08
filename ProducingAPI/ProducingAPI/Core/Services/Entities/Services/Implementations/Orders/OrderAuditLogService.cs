using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderAuditLog;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Orders
{
    public class OrderAuditLogService(IOrderAuditLogRepository repository) : IOrderAuditLogService
    {
        private readonly IOrderAuditLogRepository _repository = repository;

        public async Task<List<GetOrderAuditLogDto>> GetByOrderIdAsync(int orderId)
        {
            var logs = await _repository.GetByOrderIdAsync(orderId);

            return [.. logs.Select(log => new GetOrderAuditLogDto
            {
                OrderAuditLogId = log.OrderAuditLogId,
                OrderId = log.OrderId,
                UserId = log.UserId,
                User = log.User == null ? null : new GetUserDto
                {
                    UserId = log.User.UserId,
                    FirstName = log.User.FirstName,
                    LastName = log.User.LastName,
                    Email = log.User.Email,
                    AvatarUrl = log.User.AvatarUrl
                },
                EventType = log.EventType,
                EntityLabel = log.EntityLabel,
                EntityId = log.EntityId,
                FieldName = log.FieldName,
                OldValue = log.OldValue,
                NewValue = log.NewValue,
                Description = log.Description,
                CreatedAt = log.CreatedAt
            })];
        }

        public async Task BatchCreateAsync(BatchCreateOrderAuditLogDto dto)
        {
            if (dto.Logs == null || dto.Logs.Count == 0) return;

            var entities = dto.Logs.Select(log => new OrderAuditLog
            {
                OrderId = log.OrderId,
                UserId = log.UserId,
                EventType = log.EventType,
                EntityLabel = log.EntityLabel,
                EntityId = log.EntityId,
                FieldName = log.FieldName,
                OldValue = log.OldValue,
                NewValue = log.NewValue,
                Description = log.Description,
                CreatedAt = DateTime.UtcNow
            });

            await _repository.AddRangeAsync(entities);
        }
    }
}
