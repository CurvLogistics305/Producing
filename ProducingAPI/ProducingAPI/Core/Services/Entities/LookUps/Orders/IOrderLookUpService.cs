using ProducingAPI.Core.Domain.DTOs.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.LookUps.Orders
{
    public interface IOrderLookupService
    {
        Task<GetOrderDto> GetOrderDtoByIdAsync(int orderId);// full DTO
        Task<bool> OrderExistsAsync(int orderId);// optional boolean
    }
}
