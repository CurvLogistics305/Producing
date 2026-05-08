using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerContact;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Services.Entities.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Customers;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Customers
{
    public class CustomerContactService(ICustomerContactRepository customerContactRepository, 
        IContactInfoService contactInfoService) : ICustomerContactService
    {
        private readonly ICustomerContactRepository _customerContactRepository = customerContactRepository;
        private readonly IContactInfoService _contactInfoService = contactInfoService;

        public async Task<GetCustomerContactDto> GetCustomerContactByIdAsync(int customerContactId)
        {
            var customerContact = await _customerContactRepository.GetByIdAsync(customerContactId) ??
                throw new Exception("CustomerContact not found");

            return new GetCustomerContactDto
            {
                CustomerContactId = customerContactId,
                Name = customerContact.Name,
                ContactInfoId = customerContact.ContactInfoId
            };
        }

        public async Task<List<GetCustomerContactDto>> GetAllCustomerContactsAsync()
        {
            var customerContacts = await _customerContactRepository.GetAllAsync();

            return [.. customerContacts.Select(cc => new GetCustomerContactDto
            {
                CustomerContactId = cc.CustomerContactId,
                Name = cc.Name,
                ContactInfoId = cc.ContactInfoId
            })];
        }

        public async Task<int> CreateCustomerContactAsync(CreateCustomerContactDto customerContactDto)
        {
            _ = await _contactInfoService.GetContactInfoByIdAsync(customerContactDto.ContactInfoId) ??
                throw new Exception("ContactInfo not found");

            var customerContact = new CustomerContact
            {
                Name = customerContactDto.Name,
                ContactInfoId = customerContactDto.ContactInfoId
            };

            await _customerContactRepository.AddAsync(customerContact);

            return customerContact.CustomerContactId;
        }

        public async Task UpdateCustomerContactAsync(int customerContactId, UpdateCustomerContactDto customerContactDto)
        {
            var customerContact = await _customerContactRepository.GetByIdAsync(customerContactId) ??
                throw new Exception("CustomerContact not found");

            _ = await _contactInfoService.GetContactInfoByIdAsync(customerContactDto.ContactInfoId) ??
                throw new Exception("ContactInfo not found");

            customerContact.Name = customerContactDto.Name;
            customerContact.ContactInfoId = customerContactDto.ContactInfoId;

            await _customerContactRepository.UpdateAsync(customerContact);
        }

        public async Task DeleteCustomerContactAsync(int customerContactId)
        {
            await _customerContactRepository.DeleteAsync(customerContactId);
        }

        public async Task<List<GetCustomerContactDto>> GetCustomerContactsByCustomerIdAsync(int customerId)
        {
            var contacts = await _customerContactRepository.GetByCustomerIdAsync(customerId);

            return [.. contacts.Select(cc => new GetCustomerContactDto
            {
                CustomerContactId = cc.CustomerContactId,
                Name = cc.Name,
                ContactInfoId = cc.ContactInfoId,
                ContactInfo = new GetContactInfoDto
                {
                    ContactInfoId = cc.ContactInfo.ContactInfoId,
                    Name = cc.ContactInfo.Name,
                    Title = cc.ContactInfo.Title,
                    NickName = cc.ContactInfo.NickName,
                    DateOfBirth = cc.ContactInfo.DateOfBirth
                }
            })];
        }
    }
}
