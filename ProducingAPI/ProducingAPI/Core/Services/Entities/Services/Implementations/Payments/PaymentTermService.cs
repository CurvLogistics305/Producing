using ProducingAPI.Core.Domain.DTOs.Entities.Payments.PaymentTerm;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Payments
{
    public class PaymentTermService(IPaymentTermRepository paymentTermRepository, IPaymentMethodService paymentMethodService) : IPaymentTermService
    {
        private readonly IPaymentTermRepository _paymentTermRepository = paymentTermRepository;
        private readonly IPaymentMethodService _paymentMethodService = paymentMethodService;

        public async Task<GetPaymentTermDto> GetPaymentTermByIdAsync(int paymentTermId)
        {
            var paymentTerm = await _paymentTermRepository.GetByIdAsync(paymentTermId) ??
                throw new Exception("Payment term not found");

            return new GetPaymentTermDto
            {
                PaymentTermId = paymentTerm.PaymentTermId,
                Name = paymentTerm.Name,
                Terms = paymentTerm.Terms,
                PaymentTermType = paymentTerm.PaymentTermType,
                Default = paymentTerm.Default,
                PaymentMethodId = paymentTerm.PaymentMethodId,
                DaysToPay = paymentTerm.DaysToPay,
                Category = paymentTerm.Category,
                Active = paymentTerm.Active,
                Deleted = paymentTerm.Deleted
            };
        }

        public async Task<List<GetPaymentTermDto>> GetAllPaymentTermsAsync()
        {
            var paymentTerms = await _paymentTermRepository.GetAllAsync();

            return paymentTerms.Select(pt => new GetPaymentTermDto
            {
                PaymentTermId = pt.PaymentTermId,
                Name = pt.Name,
                Terms = pt.Terms,
                PaymentTermType = pt.PaymentTermType,
                Default = pt.Default,
                PaymentMethodId = pt.PaymentMethodId,
                DaysToPay = pt.DaysToPay,
                Category = pt.Category,
                Active = pt.Active,
                Deleted = pt.Deleted
            }).ToList();
        }

        public async Task<int> CreatePaymentTermAsync(CreatePaymentTermDto paymentTermDto)
        {
            _ = await _paymentMethodService.GetPaymentMethodByIdAsync(paymentTermDto.PaymentMethodId) ??
                throw new Exception("Payment method not found");

            var paymentTerm = new PaymentTerm
            {
                Name = paymentTermDto.Name,
                Terms = paymentTermDto.Terms,
                PaymentTermType = paymentTermDto.PaymentTermType,
                Default = paymentTermDto.Default,
                PaymentMethodId = paymentTermDto.PaymentMethodId,
                DaysToPay = paymentTermDto.DaysToPay,
                Category = paymentTermDto.Category,
                Active = paymentTermDto.Active
            };

            await _paymentTermRepository.AddAsync(paymentTerm);

            return paymentTerm.PaymentTermId;
        }

        public async Task UpdatePaymentTermAsync(int paymentTermId, UpdatePaymentTermDto paymentTermDto)
        {
            var paymentTerm = await _paymentTermRepository.GetByIdAsync(paymentTermId) ??
                throw new Exception("Payment term not found");

            _ = await _paymentMethodService.GetPaymentMethodByIdAsync(paymentTermDto.PaymentMethodId) ??
                throw new Exception("Payment method not found");

            paymentTerm.Name = paymentTermDto.Name;
            paymentTerm.Terms = paymentTermDto.Terms;
            paymentTerm.PaymentTermType = paymentTermDto.PaymentTermType;
            paymentTerm.Default = paymentTermDto.Default;
            paymentTerm.PaymentMethodId = paymentTermDto.PaymentMethodId;
            paymentTerm.DaysToPay = paymentTermDto.DaysToPay;
            paymentTerm.Category = paymentTermDto.Category;
            paymentTerm.Active = paymentTermDto.Active;
            paymentTerm.Deleted = paymentTermDto.Deleted;

            await _paymentTermRepository.UpdateAsync(paymentTerm);
        }

        public async Task DeletePaymentTermAsync(int paymentTermId)
        {
            await _paymentTermRepository.DeleteAsync(paymentTermId);
        }
    }
}
