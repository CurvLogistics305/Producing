using ProducingAPI.Core.Domain.DTOs.Entities.Payments.PaymentMethod;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments
{
    public interface IPaymentMethodService
    {
        Task<List<GetPaymentMethodDto>> GetAllPaymentMethodsAsync();
        Task<GetPaymentMethodDto> GetPaymentMethodByIdAsync(int paymentMethodId);
        Task<int> CreatePaymentMethodAsync(CreatePaymentMethodDto paymentMethodDto);
        Task UpdatePaymentMethodAsync(int paymentMethodId, UpdatePaymentMethodDto paymentMethodDto);
        Task DeletePaymentMethodAsync(int paymentMethodId);
    }
}
