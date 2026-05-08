using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo;

namespace ProducingAPI.Core.Services.Validators
{
    public enum OwnerType
    {
        Customer = 1,
        Carrier = 2,
        ContactInfo = 3
    }

    public interface IEntityOwnershipValidator
    {
        Task ValidateAddressOwnershipAsync(int addressId, OwnerType expectedOwner, int ownerId);
        Task ValidateEmailOwnershipAsync(int emailId, OwnerType expectedOwner, int ownerId);
        Task ValidatePhoneOwnershipAsync(int phoneId, OwnerType expectedOwner, int ownerId);
    }

    public class EntityOwnershipValidator : IEntityOwnershipValidator
    {
        private readonly IAddressRepository _addressRepository;
        private readonly IEmailRepository _emailRepository;
        private readonly IPhoneRepository _phoneRepository;

        public EntityOwnershipValidator(
            IAddressRepository addressRepository,
            IEmailRepository emailRepository,
            IPhoneRepository phoneRepository)
        {
            _addressRepository = addressRepository;
            _emailRepository = emailRepository;
            _phoneRepository = phoneRepository;
        }

        public async Task ValidateAddressOwnershipAsync(int addressId, OwnerType expectedOwner, int ownerId)
        {
            var entity = await _addressRepository.GetByIdAsync(addressId)
                ?? throw new Exception($"Address {addressId} not found");

            bool isValid = expectedOwner switch
            {
                OwnerType.Customer => entity.CustomerId == ownerId,
                OwnerType.Carrier => entity.CarrierId == ownerId,
                OwnerType.ContactInfo => entity.ContactInfoId == ownerId,
                _ => false
            };

            if (!isValid)
                throw new Exception($"Address {addressId} does not belong to {expectedOwner} {ownerId}");
        }

        public async Task ValidateEmailOwnershipAsync(int emailId, OwnerType expectedOwner, int ownerId)
        {
            var entity = await _emailRepository.GetByIdAsync(emailId)
                ?? throw new Exception($"Email {emailId} not found");

            bool isValid = expectedOwner switch
            {
                OwnerType.Customer => entity.CustomerId == ownerId,
                OwnerType.Carrier => entity.CarrierId == ownerId,
                OwnerType.ContactInfo => entity.ContactInfoId == ownerId,
                _ => false
            };

            if (!isValid)
                throw new Exception($"Email {emailId} does not belong to {expectedOwner} {ownerId}");
        }

        public async Task ValidatePhoneOwnershipAsync(int phoneId, OwnerType expectedOwner, int ownerId)
        {
            var entity = await _phoneRepository.GetByIdAsync(phoneId)
                ?? throw new Exception($"Phone {phoneId} not found");

            bool isValid = expectedOwner switch
            {
                OwnerType.Customer => entity.CustomerId == ownerId,
                OwnerType.Carrier => entity.CarrierId == ownerId,
                OwnerType.ContactInfo => entity.ContactInfoId == ownerId,
                _ => false
            };

            if (!isValid)
                throw new Exception($"Phone {phoneId} does not belong to {expectedOwner} {ownerId}");
        }
    }
}
