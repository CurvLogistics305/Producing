using ProducingAPI.Core.Domain.DTOs.Entities.Payments.PaymentStatus;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments
{
    public interface IPaymentStatusService
    {
        Task<int> CreatePaymentStatusAsync(CreatePaymentStatusDto paymentStatusDto);
        Task DeletePaymentStatusAsync(int paymentStatusId);
        Task<List<GetPaymentStatusDto>> GetAllPaymentStatusesAsync();
        Task<GetPaymentStatusDto> GetPaymentStatusByIdAsync(int paymentStatusId);
        Task UpdatePaymentStatusAsync(int paymentStatusId, UpdatePaymentStatusDto paymentStatusDto);
    }
}
