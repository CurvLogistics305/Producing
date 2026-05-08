using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShare;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Orders
{
    public class OrderShareService(
        IOrderShareRepository orderShareRepository,
        IOrderService orderService,
        IUserService userService
    ) : IOrderShareService
    {
        private readonly IOrderShareRepository _orderShareRepository = orderShareRepository;
        private readonly IOrderService _orderService = orderService;
        private readonly IUserService _userService = userService;

        // -------------------------
        // GET
        // -------------------------

        public async Task<List<GetOrderShareDto>> GetByOrderIdAsync(int orderId)
        {
            var shares = await _orderShareRepository.GetByOrderIdAsync(orderId);

            return shares.Select(s => new GetOrderShareDto
            {
                Id = s.Id,
                OrderId = s.OrderId,
                UserId = s.UserId,
                User = s.User != null
                    ? new GetUserDto
                    {
                        UserId = s.User.UserId,
                        FirstName = s.User.FirstName,
                        LastName = s.User.LastName,
                        Email = s.User.Email,
                        Title = s.User.Title,
                        AvatarUrl = s.User.AvatarUrl
                    }
                    : null
            }).ToList();
        }

        public async Task<List<GetOrderShareDto>> GetByUserIdAsync(string userId)
        {
            var shares = await _orderShareRepository.GetByUserIdAsync(userId);

            return shares.Select(s => new GetOrderShareDto
            {
                Id = s.Id,
                OrderId = s.OrderId,
                UserId = s.UserId
            }).ToList();
        }

        // -------------------------
        // CREATE / REPLACE
        // -------------------------

        public async Task AddOrderSharesAsync(CreateOrderSharesDto dto)
        {
            // Validate input
            if (dto.UserIds == null || dto.UserIds.Count == 0)
                throw new ArgumentException("No users provided");

            // Validate order exists
            _ = await _orderService.GetOrderByIdAsync(dto.OrderId)
                ?? throw new Exception("Order not found");

            // Remove duplicates (important safety)
            var distinctUserIds = dto.UserIds.Distinct().ToList();

            var entities = distinctUserIds.Select(userId => new OrderShare
            {
                OrderId = dto.OrderId,
                UserId = userId
            }).ToList();

            await _orderShareRepository.CreateOrderSharesAsync(entities);
        }

        public async Task ReplaceOrderSharesAsync(CreateOrderSharesDto dto)
        {
            // Validate order exists
            _ = await _orderService.GetOrderByIdAsync(dto.OrderId)
                ?? throw new Exception("Order not found");

            var distinctUserIds = (dto.UserIds ?? [])
                .Where(userId => !string.IsNullOrWhiteSpace(userId))
                .Distinct()
                .ToList();

            var entities = distinctUserIds.Select(userId => new OrderShare
            {
                OrderId = dto.OrderId,
                UserId = userId
            }).ToList();

            //  SINGLE CALL → ATOMIC
            await _orderShareRepository.ReplaceOrderSharesAsync(dto.OrderId, entities);
        }

        // -------------------------
        // DELETE
        // -------------------------

        public async Task DeleteByOrderIdAsync(int orderId)
        {
            await _orderShareRepository.DeleteByOrderIdAsync(orderId);
        }
    }
}
