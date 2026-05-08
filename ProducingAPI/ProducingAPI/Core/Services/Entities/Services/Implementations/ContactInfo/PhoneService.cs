using Intuit.Ipp.Data;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Validators;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.ContactInfo
{
    public class PhoneService(IPhoneRepository phoneRepository,
        IEntityOwnershipValidator entityOwnershipValidator) : IPhoneService
    {
        private readonly IPhoneRepository _phoneRepository = phoneRepository;
        private readonly IEntityOwnershipValidator _entityOwnershipValidator = entityOwnershipValidator;

        public async Task<GetPhoneDto> GetPhoneByIdAsync(int phoneId)
        {
            var phone = await _phoneRepository.GetByIdAsync(phoneId);
            return phone == null
                ? throw new Exception("Phone not found")
                : new GetPhoneDto
                {
                    PhoneId = phone.PhoneId,
                    Number = phone.Number,
                    Extension = phone.Extension,
                    Type = phone.Type,
                    IsPrimary = phone.IsPrimary,
                    Deleted = phone.Deleted,
                    CountryId = phone.CountryId,

                    ContactInfoId = phone.ContactInfoId,
                    CustomerId = phone.CustomerId,
                    CarrierId = phone.CarrierId,

                    CreatedDate = phone.CreatedDate
                };
        }

        public async Task<int> CreatePhoneAsync(CreatePhoneDto phoneDto)
        {
            var phone = new Phone
            {
                Number = phoneDto.Number,
                Extension = phoneDto.Extension,
                Type = phoneDto.Type,
                IsPrimary = phoneDto.IsPrimary,
                Deleted = false,
                CountryId = phoneDto.CountryId,

                ContactInfoId = phoneDto.ContactInfoId,
                CustomerId = phoneDto.CustomerId,
                CarrierId = phoneDto.CarrierId,

                CreatedDate = DateTime.UtcNow
            };

            await _phoneRepository.AddAsync(phone);

            return phone.PhoneId;
        }

        public async System.Threading.Tasks.Task UpdatePhoneAsync(int phoneId, UpdatePhoneDto phoneDto)
        {
            var phone = await _phoneRepository.GetByIdAsync(phoneId);

            if (phone != null)
            {
                phone.Number = phoneDto.Number;
                phone.Extension = phoneDto.Extension;
                phone.Type = phoneDto.Type;
                phone.IsPrimary = phoneDto.IsPrimary;
                phone.Deleted = phoneDto.Deleted;
                phone.CountryId = phoneDto.CountryId;

                //phone.ContactInfoId = phoneDto.ContactInfoId;
                //phone.CustomerId = phoneDto.CustomerId;
                //phone.CarrierId = phoneDto.CarrierId;

                await _phoneRepository.UpdateAsync(phone);
            }
        }

        public async System.Threading.Tasks.Task DeletePhoneAsync(int phoneId)
        {
            await _phoneRepository.DeleteAsync(phoneId);
        }

        public async Task<List<GetPhoneDto>> GetPhonesByContactInfoIdAsync(int contactInfoId)
        {
            var phones = await _phoneRepository.GetPhonesByContactInfoIdAsync(contactInfoId);

            return [.. phones.Select(phone => new GetPhoneDto
            {
                PhoneId = phone.PhoneId,
                Number = phone.Number,
                Extension = phone.Extension,
                Type = phone.Type,
                IsPrimary = phone.IsPrimary,
                Deleted = phone.Deleted,
                CountryId = phone.CountryId,

                ContactInfoId = phone.ContactInfoId,
                CustomerId = phone.CustomerId,
                CarrierId = phone.CarrierId,

                CreatedDate = phone.CreatedDate
            })];
        }

        public async Task<List<GetPhoneDto>> GetPhonesByCustomerIdAsync(int customerId)
        {
            var list = await _phoneRepository.GetPhonesByCustomerIdAsync(customerId);

            return [.. list.Select(p => new GetPhoneDto
            {
                PhoneId = p.PhoneId,
                Number = p.Number,
                Extension = p.Extension,
                Type = p.Type,
                IsPrimary = p.IsPrimary,
                Deleted = p.Deleted,
                CountryId = p.CountryId,
                ContactInfoId = p.ContactInfoId ?? 0,
                CustomerId = p.CustomerId,
                CreatedDate = p.CreatedDate
            })];
        }

        public async Task<List<GetPhoneDto>> GetPhonesByCarrierIdAsync(int carrierId)
        {
            var list = await _phoneRepository.GetPhonesByCarrierIdAsync(carrierId);

            return [.. list.Select(p => new GetPhoneDto
            {
                PhoneId = p.PhoneId,
                Number = p.Number,
                Extension = p.Extension,
                Type = p.Type,
                IsPrimary = p.IsPrimary,
                Deleted = p.Deleted,
                CountryId = p.CountryId,
                ContactInfoId = p.ContactInfoId ?? 0,
                CarrierId = p.CarrierId,
                CreatedDate = p.CreatedDate
            })];
        }

        public async System.Threading.Tasks.Task AssignToCustomerAsync(int phoneId, int customerId)
        {
            var phone = await _phoneRepository.GetByIdAsync(phoneId)
                ?? throw new Exception("Phone not found");

            phone.CustomerId = customerId;
            phone.ContactInfoId = null;

            await _phoneRepository.UpdateAsync(phone);
        }

        public async System.Threading.Tasks.Task AssignToCarrierAsync(int phoneId, int carrierId)
        {
            var phone = await _phoneRepository.GetByIdAsync(phoneId)
                ?? throw new Exception("Phone not found");

            phone.CarrierId = carrierId;
            phone.ContactInfoId = null;

            await _phoneRepository.UpdateAsync(phone);
        }

        public System.Threading.Tasks.Task ValidateOwnershipAsync(int phoneId, OwnerType ownerType, int ownerId) => _entityOwnershipValidator.ValidatePhoneOwnershipAsync(phoneId, ownerType, ownerId);
    }
}
