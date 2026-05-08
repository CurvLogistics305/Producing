using ProducingAPI.Core.Domain.DTOs.Entities.Payments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Payments;

namespace ProducingAPI.Infrastructure.Extensions.Helpers
{
    public class PaymentHelper(IPaymentRepository paymentRepository)
    {
        private readonly IPaymentRepository _paymentRepository = paymentRepository;

        public async Task<GetPaymentDto> GetPaymentDtoByEntityAsync(Payment payment)
        {
            return await Task.FromResult(new GetPaymentDto
            {
                PaymentId = payment.PaymentId,
                OrderProductId = payment.OrderProductId,
                Amount = payment.Amount,
                CheckNumber = payment.CheckNumber,
                PaidDate = payment.PaidDate,
                Notes = payment.Notes,
                CreatedAt = payment.CreatedAt
            });
        }

        public async Task<List<GetPaymentDto>> GetAllPaymentDtosAsync(IEnumerable<Payment> payments)
        {
            var result = new List<GetPaymentDto>();
            foreach (var p in payments)
                result.Add(await GetPaymentDtoByEntityAsync(p));
            return result;
        }

        public async Task<List<GetPaymentDto>> GetPaymentsByOrderProductId(int orderProductId)
        {
            var payments = await _paymentRepository.GetByOrderProductIdAsync(orderProductId);
            return await GetAllPaymentDtosAsync(payments);
        }

        // Kept for InvoiceHelper compatibility — payments are now linked to OrderProducts, not Invoices
        public Task<List<GetPaymentDto>> GetPaymentsByInvoiceId(int invoiceId)
        {
            return Task.FromResult(new List<GetPaymentDto>());
        }
    }
}
