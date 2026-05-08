using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShare;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders
{
    public interface IOrderShareService
    {
        Task<List<GetOrderShareDto>> GetByOrderIdAsync(int orderId);

        Task<List<GetOrderShareDto>> GetByUserIdAsync(string userId);

        Task AddOrderSharesAsync(CreateOrderSharesDto dto);

        Task ReplaceOrderSharesAsync(CreateOrderSharesDto dto);

        Task DeleteByOrderIdAsync(int orderId);
    }
}
