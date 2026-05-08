using ProducingAPI.Core.Domain.DTOs.Entities.Payments.PaymentStatus;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Payments
{
    public class PaymentStatusService(IPaymentStatusRepository paymentStatusRepository) : IPaymentStatusService
    {
        private readonly IPaymentStatusRepository _paymentStatusRepository = paymentStatusRepository;

        public async Task<GetPaymentStatusDto> GetPaymentStatusByIdAsync(int paymentStatusId)
        {
            var paymentStatus = await _paymentStatusRepository.GetByIdAsync(paymentStatusId) ?? throw new Exception("Payment Status not found");

            return new GetPaymentStatusDto
            {
                PaymentStatusId = paymentStatus.PaymentStatusId,
                Name = paymentStatus.Name
            };
        }

        public async Task<List<GetPaymentStatusDto>> GetAllPaymentStatusesAsync()
        {
            var paymentStatuses = await _paymentStatusRepository.GetAllAsync();

            return [.. paymentStatuses.Select(ps => new GetPaymentStatusDto
            {
                PaymentStatusId = ps.PaymentStatusId,
                Name = ps.Name
            })];
        }

        public async Task<int> CreatePaymentStatusAsync(CreatePaymentStatusDto paymentStatusDto)
        {
            var paymentStatus = new PaymentStatus
            {
                Name = paymentStatusDto.Name
            };

            await _paymentStatusRepository.AddAsync(paymentStatus);

            return paymentStatus.PaymentStatusId;
        }

        public async Task UpdatePaymentStatusAsync(int paymentStatusId, UpdatePaymentStatusDto paymentStatusDto)
        {
            var paymentStatus = await _paymentStatusRepository.GetByIdAsync(paymentStatusId) ?? throw new Exception("OrderStatus not found");

            paymentStatus.Name = paymentStatusDto.Name;

            await _paymentStatusRepository.UpdateAsync(paymentStatus);
        }

        public async Task DeletePaymentStatusAsync(int paymentStatusId)
        {
            await _paymentStatusRepository.DeleteAsync(paymentStatusId);
        }
    }
}
