using ProducingAPI.Core.Domain.DTOs.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Payments
{
    public interface IPaymentService
    {
        Task<List<GetPaymentDto>> GetAllPaymentsAsync();
        Task<GetPaymentDto> GetPaymentByIdAsync(int paymentId);
        Task<List<GetPaymentDto>> GetPaymentsByOrderProductIdAsync(int orderProductId);
        Task<int> CreatePaymentAsync(CreatePaymentDto paymentDto);
        Task UpdatePaymentAsync(int paymentId, UpdatePaymentDto paymentDto);
        Task DeletePaymentAsync(int paymentId);
    }
}
