using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Billing;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Payments
{
    public class BillingService(IBillingRepository billingRepository,
            IPaymentTermService paymentTermService,
            IAddressService addressService,
            IEmailService emailService,
            IPhoneService phoneService,
            ICustomerContactService customerContactService) : IBillingService
    {
        private readonly IBillingRepository _billingRepository = billingRepository;
        private readonly IPaymentTermService _paymentTermService = paymentTermService;
        private readonly IAddressService _addressService = addressService;
        private readonly IEmailService _emailService = emailService;
        private readonly IPhoneService _phoneService = phoneService;
        private readonly ICustomerContactService _customerContactService = customerContactService;

        public async Task<GetBillingDto> GetBillingByIdAsync(int billingId)
        {
            var billing = await _billingRepository.GetByIdAsync(billingId) ??
                throw new Exception("Billing not found");

            return new GetBillingDto
            {
                BillingId = billing.BillingId,
                FaxNumber = billing.FaxNumber,
                ToName = billing.ToName,
                CreditLimit = billing.CreditLimit,
                ThirdParty = billing.ThirdParty,
                CareOf = billing.CareOf,
                PaymentTermId = billing.PaymentTermId,
                BillingAddressId = billing.BillingAddressId,
                BillingEmailId = billing.BillingEmailId,
                BillingPhoneId = billing.BillingPhoneId,
                Instructions = billing.Instructions,
                CustomerPaysUnloading = billing.CustomerPaysUnloading,
                BillingContactId = billing.BillingContactId,
                Deleted = billing.Deleted,
                CustomerId = billing.CustomerId
            };
        }

        public async Task<List<GetBillingDto>> GetAllBillingsAsync()
        {
            var billings = await _billingRepository.GetAllAsync();

            return billings.Select(b => new GetBillingDto
            {
                BillingId = b.BillingId,
                FaxNumber = b.FaxNumber,
                ToName = b.ToName,
                CreditLimit = b.CreditLimit,
                ThirdParty = b.ThirdParty,
                CareOf = b.CareOf,
                PaymentTermId = b.PaymentTermId,
                BillingAddressId = b.BillingAddressId,
                BillingEmailId = b.BillingEmailId,
                BillingPhoneId = b.BillingPhoneId,
                Instructions = b.Instructions,
                CustomerPaysUnloading = b.CustomerPaysUnloading,
                BillingContactId = b.BillingContactId,
                Deleted = b.Deleted,
                CustomerId = b.CustomerId
            }).ToList();
        }

        public async Task<int> CreateBillingAsync(CreateBillingDto billingDto)
        {
            //var paymentTerm = await _paymentTermService.GetPaymentTermByIdAsync(billingDto.PaymentTermId);
            //var address = await _addressService.GetAddressByIdAsync(billingDto.BillingAddressId);
            //var email = await _emailService.GetEmailByIdAsync(billingDto.BillingEmailId);
            //var phone = await _phoneService.GetPhoneByIdAsync(billingDto.BillingPhoneId);
            //var contact = await _customerContactService.GetCustomerContactByIdAsync(billingDto.BillingContactId);

            //if (paymentTerm == null || address == null || email == null || phone == null || contact == null)
            //    throw new Exception("Related entity not found");

            var billing = new Billing
            {
                FaxNumber = billingDto.FaxNumber,
                ToName = billingDto.ToName,
                CreditLimit = billingDto.CreditLimit,
                ThirdParty = billingDto.ThirdParty,
                CareOf = billingDto.CareOf,
                PaymentTermId = billingDto.PaymentTermId,
                BillingAddressId = billingDto.BillingAddressId,
                BillingEmailId = billingDto.BillingEmailId,
                BillingPhoneId = billingDto.BillingPhoneId,
                Instructions = billingDto.Instructions,
                CustomerPaysUnloading = billingDto.CustomerPaysUnloading,
                BillingContactId = billingDto.BillingContactId,
                CustomerId = billingDto.CustomerId
            };

            await _billingRepository.AddAsync(billing);

            return billing.BillingId;
        }

        public async Task UpdateBillingAsync(int billingId, UpdateBillingDto billingDto)
        {
            var billing = await _billingRepository.GetByIdAsync(billingId) ??
                throw new Exception("Billing not found");

            var paymentTerm = await _paymentTermService.GetPaymentTermByIdAsync(billingDto.PaymentTermId);
            var address = await _addressService.GetAddressByIdAsync(billingDto.BillingAddressId);
            var email = await _emailService.GetEmailByIdAsync(billingDto.BillingEmailId);
            var phone = await _phoneService.GetPhoneByIdAsync(billingDto.BillingPhoneId);
            var contact = await _customerContactService.GetCustomerContactByIdAsync(billingDto.BillingContactId);

            if (paymentTerm == null || address == null || email == null || phone == null || contact == null)
                throw new Exception("Related entity not found");

            billing.FaxNumber = billingDto.FaxNumber;
            billing.ToName = billingDto.ToName;
            billing.CreditLimit = billingDto.CreditLimit;
            billing.ThirdParty = billingDto.ThirdParty;
            billing.CareOf = billingDto.CareOf;
            billing.PaymentTermId = billingDto.PaymentTermId;
            billing.BillingAddressId = billingDto.BillingAddressId;
            billing.BillingEmailId = billingDto.BillingEmailId;
            billing.BillingPhoneId = billingDto.BillingPhoneId;
            billing.Instructions = billingDto.Instructions;
            billing.CustomerPaysUnloading = billingDto.CustomerPaysUnloading;
            billing.BillingContactId = billingDto.BillingContactId;
            billing.CustomerId = billingDto.CustomerId;

            await _billingRepository.UpdateAsync(billing);
        }

        public async Task DeleteBillingAsync(int billingId)
        {
            await _billingRepository.DeleteAsync(billingId);
        }

        public async Task<ICollection<int>> GetBillingIdsByCustomerIdAsync(int customerId)
        {
            return await _billingRepository.GetBillingIdsByCustomerIdAsync(customerId);
        }

        public async Task<List<GetBillingDto>> GetBillingsByCustomerIdAsync(int customerId)
        {
            var billings = await _billingRepository.GetBillingsByCustomerIdAsync(customerId);

            return billings.Select(billing => new GetBillingDto
            {
                BillingId = billing.BillingId,
                FaxNumber = billing.FaxNumber,
                ToName = billing.ToName,
                CreditLimit = billing.CreditLimit,
                ThirdParty = billing.ThirdParty,
                CareOf = billing.CareOf,
                PaymentTermId = billing.PaymentTermId,
                BillingAddressId = billing.BillingAddressId,
                BillingEmailId = billing.BillingEmailId,
                BillingPhoneId = billing.BillingPhoneId,
                Instructions = billing.Instructions,
                CustomerPaysUnloading = billing.CustomerPaysUnloading,
                BillingContactId = billing.BillingContactId,
                Deleted = billing.Deleted,
                CustomerId = billing.CustomerId
            }).ToList();
        }
    }
}