using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderType;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Orders
{
    public class OrderTypeService(IOrderTypeRepository orderTypeRepository) : IOrderTypeService
    {
        private readonly IOrderTypeRepository _orderTypeRepository = orderTypeRepository;

        public async Task<GetOrderTypeDto> GetOrderTypeByIdAsync(int orderTypeId)
        {
            var orderType = await _orderTypeRepository.GetByIdAsync(orderTypeId) ?? throw new Exception("OrderType not found");

            return new GetOrderTypeDto
            {
                OrderTypeId = orderType.OrderTypeId,
                Name = orderType.Name
            };
        }

        public async Task<List<GetOrderTypeDto>> GetAllOrderTypesAsync()
        {
            var orderTypes = await _orderTypeRepository.GetAllAsync();

            return [.. orderTypes.Select(ot => new GetOrderTypeDto
            {
                OrderTypeId = ot.OrderTypeId,
                Name = ot.Name
            })];
        }

        public async Task<int> CreateOrderTypeAsync(CreateOrderTypeDto orderTypeDto)
        {
            var orderType = new OrderType
            {
                Name = orderTypeDto.Name
            };

            await _orderTypeRepository.AddAsync(orderType);

            return orderType.OrderTypeId;
        }

        public async Task UpdateOrderTypeAsync(int orderTypeId, UpdateOrderTypeDto orderTypeDto)
        {
            var orderType = await _orderTypeRepository.GetByIdAsync(orderTypeId) ?? throw new Exception("OrderType not found");

            orderType.Name = orderTypeDto.Name;

            await _orderTypeRepository.UpdateAsync(orderType);
        }

        public async Task DeleteOrderTypeAsync(int orderTypeId)
        {
            await _orderTypeRepository.DeleteAsync(orderTypeId);
        }
    }
}
