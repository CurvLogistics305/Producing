using ProducingAPI.Core.Domain.DTOs.Entities.Payments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Payments;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Payments
{
    public class PaymentService(IPaymentRepository paymentRepository) : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository = paymentRepository;

        public async Task<GetPaymentDto> GetPaymentByIdAsync(int paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId)
                ?? throw new Exception("Payment not found");
            return MapToDto(payment);
        }

        public async Task<List<GetPaymentDto>> GetAllPaymentsAsync()
        {
            var payments = await _paymentRepository.GetAllAsync();
            return [.. payments.Select(MapToDto)];
        }

        public async Task<List<GetPaymentDto>> GetPaymentsByOrderProductIdAsync(int orderProductId)
        {
            var payments = await _paymentRepository.GetByOrderProductIdAsync(orderProductId);
            return [.. payments.Select(MapToDto)];
        }

        public async Task<int> CreatePaymentAsync(CreatePaymentDto dto)
        {
            var payment = new Payment
            {
                OrderProductId = dto.OrderProductId,
                Amount = dto.Amount,
                CheckNumber = dto.CheckNumber,
                PaidDate = dto.PaidDate,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            await _paymentRepository.AddPaymentAsync(payment);
            return payment.PaymentId;
        }

        public async Task UpdatePaymentAsync(int paymentId, UpdatePaymentDto dto)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId)
                ?? throw new Exception("Payment not found");

            payment.Amount = dto.Amount;
            payment.CheckNumber = dto.CheckNumber;
            payment.PaidDate = dto.PaidDate;
            payment.Notes = dto.Notes;

            await _paymentRepository.UpdateAsync(payment);
        }

        public async Task DeletePaymentAsync(int paymentId)
        {
            await _paymentRepository.DeleteAsync(paymentId);
        }

        private static GetPaymentDto MapToDto(Payment p) => new()
        {
            PaymentId = p.PaymentId,
            OrderProductId = p.OrderProductId,
            OrderId = p.OrderId,
            Amount = p.Amount,
            CheckNumber = p.CheckNumber,
            PaidDate = p.PaidDate,
            Notes = p.Notes,
            CreatedAt = p.CreatedAt
        };
    }
}
