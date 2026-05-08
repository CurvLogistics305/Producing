using ProducingAPI.Core.Domain.DTOs.Entities.Payments.PaymentMethod;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Payments
{
    public class PaymentMethodService(IPaymentMethodRepository paymentMethodRepository, IAddressService addressService) : IPaymentMethodService
    {
        private readonly IPaymentMethodRepository _paymentMethodRepository = paymentMethodRepository;
        private readonly IAddressService _addressService = addressService;

        public async Task<GetPaymentMethodDto> GetPaymentMethodByIdAsync(int paymentMethodId)
        {
            var paymentMethod = await _paymentMethodRepository.GetByIdAsync(paymentMethodId) ??
                throw new Exception("Payment method not found");

            return new GetPaymentMethodDto
            {
                PaymentMethodId = paymentMethod.PaymentMethodId,
                PaymentType = paymentMethod.PaymentType,
                PayTo = paymentMethod.PayTo,
                BankName = paymentMethod.BankName,
                RoutingNumber = paymentMethod.RoutingNumber,
                AccountNumber = paymentMethod.AccountNumber,
                Factor = paymentMethod.Factor,
                AccountType = paymentMethod.AccountType,
                AddressId = paymentMethod.AddressId,
                Currency = paymentMethod.Currency,
                Deleted = paymentMethod.Deleted
            };
        }

        public async Task<List<GetPaymentMethodDto>> GetAllPaymentMethodsAsync()
        {
            var paymentMethods = await _paymentMethodRepository.GetAllAsync();

            return paymentMethods.Select(p => new GetPaymentMethodDto
            {
                PaymentMethodId = p.PaymentMethodId,
                PaymentType = p.PaymentType,
                PayTo = p.PayTo,
                BankName = p.BankName,
                RoutingNumber = p.RoutingNumber,
                AccountNumber = p.AccountNumber,
                Factor = p.Factor,
                AccountType = p.AccountType,
                AddressId = p.AddressId,
                Currency = p.Currency,
                Deleted = p.Deleted
            }).ToList();
        }

        public async Task<int> CreatePaymentMethodAsync(CreatePaymentMethodDto paymentMethodDto)
        {
            _ = await _addressService.GetAddressByIdAsync(paymentMethodDto.AddressId) ??
                throw new Exception("Address not found");

            var paymentMethod = new PaymentMethod
            {
                PaymentType = paymentMethodDto.PaymentType,
                PayTo = paymentMethodDto.PayTo,
                BankName = paymentMethodDto.BankName,
                RoutingNumber = paymentMethodDto.RoutingNumber,
                AccountNumber = paymentMethodDto.AccountNumber,
                Factor = paymentMethodDto.Factor,
                AccountType = paymentMethodDto.AccountType,
                AddressId = paymentMethodDto.AddressId,
                Currency = paymentMethodDto.Currency
            };

            await _paymentMethodRepository.AddAsync(paymentMethod);

            return paymentMethod.PaymentMethodId;
        }

        public async Task UpdatePaymentMethodAsync(int paymentMethodId, UpdatePaymentMethodDto paymentMethodDto)
        {
            var paymentMethod = await _paymentMethodRepository.GetByIdAsync(paymentMethodId) ??
                throw new Exception("Payment method not found");

            _ = await _addressService.GetAddressByIdAsync(paymentMethodDto.AddressId) ??
                throw new Exception("Address not found");

            paymentMethod.PaymentType = paymentMethodDto.PaymentType;
            paymentMethod.PayTo = paymentMethodDto.PayTo;
            paymentMethod.BankName = paymentMethodDto.BankName;
            paymentMethod.RoutingNumber = paymentMethodDto.RoutingNumber;
            paymentMethod.AccountNumber = paymentMethodDto.AccountNumber;
            paymentMethod.Factor = paymentMethodDto.Factor;
            paymentMethod.AccountType = paymentMethodDto.AccountType;
            paymentMethod.AddressId = paymentMethodDto.AddressId;
            paymentMethod.Currency = paymentMethodDto.Currency;
            paymentMethod.Deleted = paymentMethodDto.Deleted;

            await _paymentMethodRepository.UpdateAsync(paymentMethod);
        }

        public async Task DeletePaymentMethodAsync(int paymentMethodId)
        {
            await _paymentMethodRepository.DeleteAsync(paymentMethodId);
        }
    }
}
