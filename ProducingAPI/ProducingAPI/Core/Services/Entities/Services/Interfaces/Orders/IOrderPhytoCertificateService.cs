using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderPhytoCertificate;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders
{
    public interface IOrderPhytoCertificateService
    {
        Task<GetOrderPhytoCertificateDto?> GetByOrderIdAsync(int orderId);
        Task<int> CreateAsync(CreateOrderPhytoCertificateDto dto);
        Task UpdateAsync(int certificateId, UpdateOrderPhytoCertificateDto dto);
    }
}
