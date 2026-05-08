using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatus;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatusHistory;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportContracts_SQL;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Orders
{
    public class OrderStatusHistoryService(IOrderStatusHistoryRepository orderStatusHistoryRepository,
            //IOrderService orderService,
            IOrderStatusService orderStatusService) : IOrderStatusHistoryService
    {
        private readonly IOrderStatusHistoryRepository _orderStatusHistoryRepository = orderStatusHistoryRepository;
        //private readonly IOrderService _orderService = orderService;
        private readonly IOrderStatusService _orderStatusService = orderStatusService;

        public async Task<GetOrderStatusHistoryDto> GetOrderStatusHistoryByIdAsync(int id)
        {
            var osh = await _orderStatusHistoryRepository.GetByIdAsync(id)
                ?? throw new Exception("Order Status History not found");

            var status = await _orderStatusService.GetOrderStatusByIdAsync(osh.OrderStatusId);

            return new GetOrderStatusHistoryDto
            {
                OrderStatusHistoryId = osh.OrderStatusHistoryId,
                OrderId = osh.OrderId,
                OrderStatusId = osh.OrderStatusId,
                OrderStatus = status,
                CreatedDate = osh.CreatedDate,
                CreatedById = osh.CreatedById
            };
        }

        public async Task<int> CreateOrderStatusHistoryAsync(CreateOrderStatusHistoryDto dto)
        {
            _ = await _orderStatusService.GetOrderStatusByIdAsync(dto.OrderStatusId)
                ?? throw new Exception("Order Status not found");

            var entity = new OrderStatusHistory
            {
                OrderId = dto.OrderId,
                OrderStatusId = dto.OrderStatusId,
                Comment = dto.Comment,

                CreatedById = dto.UpdatedByUserId,
                UpdatedById = dto.UpdatedByUserId
            };

            await _orderStatusHistoryRepository.AddAsync(entity);

            return entity.OrderStatusHistoryId;
        }

        public async Task UpdateOrderStatusHistoryAsync(int orderStatusHistoryId, UpdateOrderStatusHistoryDto orderStatusHistoryDto)
        {
            var osh = await _orderStatusHistoryRepository.GetByIdAsync(orderStatusHistoryId) ?? throw new Exception("Order Status History not found");

            //osh.OrderId = orderStatusHistoryDto.OrderId;
            //osh.OrderStatusId = orderStatusHistoryDto.OrderStatusId;
        
            osh.Comment = orderStatusHistoryDto.Comment;

            osh.UpdatedById = orderStatusHistoryDto.UpdatedByUserId;

            await _orderStatusHistoryRepository.UpdateAsync(osh);
        }

        public async Task DeleteOrderStatusHistoryAsync(int orderStatusHistoryId)
        {
            await _orderStatusHistoryRepository.DeleteAsync(orderStatusHistoryId);
        }

        public async Task<List<GetOrderStatusHistoryDto>> GetOrderStatusHistoryByOrderIdAsync(int orderId)
        {
            var histories = await _orderStatusHistoryRepository
                .GetOrderStatusHistoriesByOrderIdAsync(orderId);

            return [.. histories.Select(osh => new GetOrderStatusHistoryDto
            {
                OrderStatusHistoryId = osh.OrderStatusHistoryId,
                OrderId = osh.OrderId,

                OrderStatusId = osh.OrderStatusId,
                OrderStatus = new GetOrderStatusDto
                {
                    OrderStatusId = osh.OrderStatus.OrderStatusId,
                    Name = osh.OrderStatus.Name
                },

                Comment = osh.Comment,

                CreatedDate = osh.CreatedDate,
                LastUpdatedOn = osh.LastUpdatedOn,

                CreatedById = osh.CreatedById,
                UpdatedById = osh.UpdatedById,

                CreatedBy = osh.CreatedBy == null ? null : new GetUserDto
                {
                    UserId = osh.CreatedById,
                    FirstName = osh.CreatedBy.FirstName,
                    LastName = osh.CreatedBy.LastName,
                    Email = osh.CreatedBy.Email,
                    Title = osh.CreatedBy.Title,
                    AvatarUrl = osh.CreatedBy.AvatarUrl
                },

                UpdatedBy = osh.UpdatedBy == null ? null : new GetUserDto
                {
                    UserId = osh.UpdatedById,
                    FirstName = osh.UpdatedBy.FirstName,
                    LastName = osh.UpdatedBy.LastName,
                    Email = osh.UpdatedBy.Email,
                    Title = osh.UpdatedBy.Title,
                    AvatarUrl = osh.UpdatedBy.AvatarUrl
                },
            })];
        }
    }
}
