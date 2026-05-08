using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Validators;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.ContactInfo
{
    public class AddressService(IAddressRepository addressRepository,
        IEntityOwnershipValidator entityOwnershipValidator) : IAddressService
    {
        private readonly IAddressRepository _addressRepository = addressRepository;
        private readonly IEntityOwnershipValidator _entityOwnershipValidator = entityOwnershipValidator;

        public async Task<GetAddressDto> GetAddressByIdAsync(int addressId)
        {
            var address = await _addressRepository.GetByIdAsync(addressId);
            return address == null
                ? throw new Exception("ProductAttribute not found")
                : new GetAddressDto
                {
                    AddressId = address.AddressId,
                    Line1 = address.Line1,
                    Line2 = address.Line2,
                    City = address.City,
                    State = address.State,
                    Zip = address.Zip,
                    Lon = address.Lon,
                    Lat = address.Lat,
                    Type = address.Type,
                    IsPrimary = address.IsPrimary,
                    Deleted = address.Deleted,
                    CountryId = address.CountryId,

                    ContactInfoId = address.ContactInfoId,
                    CustomerId = address.CustomerId,
                    CarrierId = address.CarrierId,

                    CreatedDate = address.CreatedDate
                };
        }

        public async Task<int> CreateAddressAsync(CreateAddressDto addressDto)
        {
            try
            {
                var address = new Address
                {
                    Line1 = addressDto.Line1,
                    Line2 = addressDto.Line2,
                    City = addressDto.City,
                    State = addressDto.State,
                    Zip = addressDto.Zip,
                    Lon = addressDto.Lon,
                    Lat = addressDto.Lat,
                    Type = addressDto.Type,
                    IsPrimary = addressDto.IsPrimary,
                    CountryId = addressDto.CountryId,

                    ContactInfoId = addressDto.ContactInfoId,
                    CustomerId = addressDto.CustomerId,
                    CarrierId = addressDto.CarrierId,

                    CreatedDate = DateTime.UtcNow
                };

                await _addressRepository.AddAsync(address);

                return address.AddressId;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task UpdateAddressAsync(int addressId, UpdateAddressDto addressDto)
        {
            var address = await _addressRepository.GetByIdAsync(addressId);

            if (address != null)
            {
                address.Line1 = addressDto.Line1;
                address.Line2 = addressDto.Line2;
                address.City = addressDto.City;
                address.State = addressDto.State;
                address.Zip = addressDto.Zip;
                address.Lon = addressDto.Lon;
                address.Lat = addressDto.Lat;
                address.Type = addressDto.Type;
                address.IsPrimary = addressDto.IsPrimary;
                address.CountryId = addressDto.CountryId;

                //address.ContactInfoId = addressDto.ContactInfoId;
                //address.CustomerId = addressDto.CustomerId;
                //address.CarrierId = addressDto.CarrierId;

                await _addressRepository.UpdateAsync(address);
            }
        }

        public async Task DeleteAddressAsync(int addressId)
        {
            await _addressRepository.DeleteAsync(addressId);
        }

        public async Task<List<GetAddressDto>> GetAddressesByContactInfoIdAsync(int contactInfoId)
        {
            var addresses = await _addressRepository.GetAddressesByContactInfoIdAsync(contactInfoId);

            return [.. addresses.Select(address => new GetAddressDto
            {
                AddressId = address.AddressId,
                Line1 = address.Line1,
                Line2 = address.Line2,
                City = address.City,
                State = address.State,
                Zip = address.Zip,
                Lon = address.Lon,
                Lat = address.Lat,
                Type = address.Type,
                IsPrimary = address.IsPrimary,
                Deleted = address.Deleted,
                CountryId = address.CountryId,

                ContactInfoId = address.ContactInfoId,
                CustomerId = address.CustomerId,
                CarrierId = address.CarrierId,

                CreatedDate = address.CreatedDate
            })];
        }

        public async Task<List<GetAddressDto>> GetAddressesByCustomerIdAsync(int customerId)
        {
            var list = await _addressRepository.GetAddressesByCustomerIdAsync(customerId);

            return [.. list.Select(a => new GetAddressDto
            {
                AddressId = a.AddressId,
                Line1 = a.Line1,
                Line2 = a.Line2,
                City = a.City,
                State = a.State,
                Zip = a.Zip,
                Lon = a.Lon,
                Lat = a.Lat,
                Type = a.Type,
                IsPrimary = a.IsPrimary,
                Deleted = a.Deleted,
                CountryId = a.CountryId,
                ContactInfoId = a.ContactInfoId ?? 0,
                CustomerId = a.CustomerId,
                CreatedDate = a.CreatedDate,
                BillingIds = []
            })];
        }

        public async Task<List<GetAddressDto>> GetAddressesByCarrierIdAsync(int carrierId)
        {
            var list = await _addressRepository.GetAddressesByCarrierIdAsync(carrierId);

            return [.. list.Select(a => new GetAddressDto
            {
                AddressId = a.AddressId,
                Line1 = a.Line1,
                Line2 = a.Line2,
                City = a.City,
                State = a.State,
                Zip = a.Zip,
                Lon = a.Lon,
                Lat = a.Lat,
                Type = a.Type,
                IsPrimary = a.IsPrimary,
                Deleted = a.Deleted,
                CountryId = a.CountryId,
                ContactInfoId = a.ContactInfoId ?? 0,
                CarrierId = a.CarrierId,
                CreatedDate = a.CreatedDate,
                BillingIds = []
            })];
        }

        public async Task AssignToCustomerAsync(int addressId, int customerId)
        {
            var address = await _addressRepository.GetByIdAsync(addressId)
                ?? throw new Exception("Address not found");

            address.CustomerId = customerId;
            address.ContactInfoId = null;

            await _addressRepository.UpdateAsync(address);
        }

        public async Task AssignToCarrierAsync(int addressId, int carrierId)
        {
            var address = await _addressRepository.GetByIdAsync(addressId)
                ?? throw new Exception("Address not found");

            address.CarrierId = carrierId;
            address.ContactInfoId = null;

            await _addressRepository.UpdateAsync(address);
        }

        public Task ValidateOwnershipAsync(int addressId, OwnerType ownerType, int ownerId) => _entityOwnershipValidator.ValidateAddressOwnershipAsync(addressId, ownerType, ownerId);
    }
}
//NOTE: mos duhet me shtu metod per Billingat e adreses