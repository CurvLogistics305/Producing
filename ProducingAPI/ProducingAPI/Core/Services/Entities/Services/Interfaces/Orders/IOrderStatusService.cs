using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatus;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders
{
    public interface IOrderStatusService
    {
        Task<List<GetOrderStatusDto>> GetAllOrderStatusesAsync();
        Task<GetOrderStatusDto> GetOrderStatusByIdAsync(int orderStatusId);
        Task<int> CreateOrderStatusAsync(CreateOrderStatusDto orderStatusDto);
        Task UpdateOrderStatusAsync(int orderStatusId, UpdateOrderStatusDto orderStatusDto);
        Task DeleteOrderStatusAsync(int orderStatusId);

        //Seeder
        Task SeedDefaultOrderStatusesAsync();
    }
}
