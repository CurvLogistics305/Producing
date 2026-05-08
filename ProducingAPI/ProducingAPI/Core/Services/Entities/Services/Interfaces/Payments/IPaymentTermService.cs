using ProducingAPI.Core.Domain.DTOs.Entities.Payments.PaymentTerm;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments
{
    public interface IPaymentTermService
    {
        Task<List<GetPaymentTermDto>> GetAllPaymentTermsAsync();
        Task<GetPaymentTermDto> GetPaymentTermByIdAsync(int paymentTermId);
        Task<int> CreatePaymentTermAsync(CreatePaymentTermDto paymentTermDto);
        Task UpdatePaymentTermAsync(int paymentTermId, UpdatePaymentTermDto paymentTermDto);
        Task DeletePaymentTermAsync(int paymentTermId);
    }
}
