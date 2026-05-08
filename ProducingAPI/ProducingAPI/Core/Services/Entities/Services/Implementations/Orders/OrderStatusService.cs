using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatus;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Orders
{
    public class OrderStatusService(IOrderStatusRepository orderStatusRepository) : IOrderStatusService
    {
        private readonly IOrderStatusRepository _orderStatusRepository = orderStatusRepository;

        public async Task<GetOrderStatusDto> GetOrderStatusByIdAsync(int orderStatusId)
        {
            var orderStatus = await _orderStatusRepository.GetByIdAsync(orderStatusId) ?? throw new Exception("OrderStatus not found");

            return new GetOrderStatusDto
            {
                OrderStatusId = orderStatus.OrderStatusId,
                Name = orderStatus.Name
            };
        }

        public async Task<List<GetOrderStatusDto>> GetAllOrderStatusesAsync()
        {
            var orderStatuses = await _orderStatusRepository.GetAllAsync();

            return [.. orderStatuses.Select(os => new GetOrderStatusDto
            {
                OrderStatusId = os.OrderStatusId,
                Name = os.Name
            })];
        }

        public async Task<int> CreateOrderStatusAsync(CreateOrderStatusDto orderStatusDto)
        {
            var orderStatus = new OrderStatus
            {
                Name = orderStatusDto.Name
            };

            await _orderStatusRepository.AddAsync(orderStatus);

            return orderStatus.OrderStatusId;
        }

        public async Task UpdateOrderStatusAsync(int orderStatusId, UpdateOrderStatusDto orderStatusDto)
        {
            var orderStatus = await _orderStatusRepository.GetByIdAsync(orderStatusId) ?? throw new Exception("OrderStatus not found");

            orderStatus.Name = orderStatusDto.Name;

            await _orderStatusRepository.UpdateAsync(orderStatus);
        }

        public async Task DeleteOrderStatusAsync(int orderStatusId)
        {
            await _orderStatusRepository.DeleteAsync(orderStatusId);
        }

        //Seed default order statuses
        //'Order', 'Pre-Stage', 'In-Transit', 'Shipped', 'Hold', 'Posted'
        public async Task SeedDefaultOrderStatusesAsync()
        {
            var requiredOrderStatuses = new List<OrderStatus>
            {
                new OrderStatus { Name = "Order" },
                new OrderStatus { Name = "Pre-Stage" },
                new OrderStatus { Name = "Shipped" },
                new OrderStatus { Name = "Delivered" },
                new OrderStatus { Name = "Hold" },
                new OrderStatus { Name = "Posted" },
                new OrderStatus { Name = "Voided" },
                new OrderStatus { Name = "Cancelled" }
            };

            foreach (var s in requiredOrderStatuses)
            {
                var exists = await _orderStatusRepository.ExistsAsync(x => x.Name == s.Name);
                if (!exists)
                    await _orderStatusRepository.AddAsync(s);
            }
        }
    }
}
