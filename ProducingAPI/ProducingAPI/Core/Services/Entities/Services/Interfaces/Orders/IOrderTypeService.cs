using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderType;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Orders
{
    public interface IOrderTypeService
    {
        Task<List<GetOrderTypeDto>> GetAllOrderTypesAsync();
        Task<GetOrderTypeDto> GetOrderTypeByIdAsync(int orderTypeId);
        Task<int> CreateOrderTypeAsync(CreateOrderTypeDto orderTypeDto);
        Task UpdateOrderTypeAsync(int orderTypeId, UpdateOrderTypeDto orderTypeDto);
        Task DeleteOrderTypeAsync(int orderTypeId);
    }
}
