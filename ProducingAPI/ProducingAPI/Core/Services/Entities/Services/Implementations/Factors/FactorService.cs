using ProducingAPI.Core.Domain.DTOs.Entities.Factor;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Factors;
using ProducingAPI.Core.Services.Entities.Interfaces.Accounts;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Interfaces.Factors;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Factors;

namespace ProducingAPI.Core.Services.Entities.Implementations.Factors
{
    //NOTE: urgjente testo
    public class FactorService(
            IFactorRepository factorRepository,
            IFactorStatusService factorStatusService,
            ICustomerContactService customerContactService,
            IAccountService accountService,
            IContactOwnerService contactOwnerService) : IFactorService
    {
        private readonly IFactorRepository _factorRepository = factorRepository;
        private readonly IFactorStatusService _factorStatusService = factorStatusService;
        private readonly ICustomerContactService _customerContactService = customerContactService;
        private readonly IAccountService _accountService = accountService;
        private readonly IContactOwnerService _contactOwnerService = contactOwnerService;

        public async Task<GetFactorDto> GetFactorByIdAsync(int factorId)
        {
            var factor = await _factorRepository.GetByIdAsync(factorId) ??
                throw new Exception("Factor not found");

            return new GetFactorDto
            {
                FactorId = factor.FactorId,
                Name = factor.Name,
                FactorStatusId = factor.FactorStatusId,
                ContactId = factor.ContactId,
                ParentAccountId = factor.ParentAccountId,
                ContactOwnerId = factor.ContactOwnerId,
                PaymentMethodIds = factor.PaymentMethods.Select(pm => pm.PaymentMethodId).ToList(),
                AddressIds = factor.Addresses.Select(a => a.AddressId).ToList(),
                EmailIds = factor.Emails.Select(e => e.EmailId).ToList(),
                PhoneIds = factor.Phones.Select(p => p.PhoneId).ToList()
            };
        }

        public async Task<List<GetFactorDto>> GetAllFactorsAsync()
        {
            var factors = await _factorRepository.GetAllAsync();

            return factors.Select(factor => new GetFactorDto
            {
                FactorId = factor.FactorId,
                Name = factor.Name,
                FactorStatusId = factor.FactorStatusId,
                ContactId = factor.ContactId,
                ParentAccountId = factor.ParentAccountId,
                ContactOwnerId = factor.ContactOwnerId,
                PaymentMethodIds = factor.PaymentMethods.Select(pm => pm.PaymentMethodId).ToList(),
                AddressIds = factor.Addresses.Select(a => a.AddressId).ToList(),
                EmailIds = factor.Emails.Select(e => e.EmailId).ToList(),
                PhoneIds = factor.Phones.Select(p => p.PhoneId).ToList()
            }).ToList();
        }

        public async Task<int> CreateFactorAsync(CreateFactorDto factorDto)
        {
            var factor = new Factor
            {
                Name = factorDto.Name,
                FactorStatusId = factorDto.FactorStatusId,
                ContactId = factorDto.ContactId,
                ParentAccountId = factorDto.ParentAccountId,
                ContactOwnerId = factorDto.ContactOwnerId
            };

            await _factorRepository.AddAsync(factor);

            return factor.FactorId;
        }

        public async Task UpdateFactorAsync(int factorId, UpdateFactorDto factorDto)
        {
            var factor = await _factorRepository.GetByIdAsync(factorId) ??
                throw new Exception("Factor not found");

            factor.Name = factorDto.Name;
            factor.FactorStatusId = factorDto.FactorStatusId;
            factor.ContactId = factorDto.ContactId;
            factor.ParentAccountId = factorDto.ParentAccountId;
            factor.ContactOwnerId = factorDto.ContactOwnerId;

            await _factorRepository.UpdateAsync(factor);
        }

        public async Task DeleteFactorAsync(int factorId)
        {
            await _factorRepository.DeleteAsync(factorId);
        }
    }
}
