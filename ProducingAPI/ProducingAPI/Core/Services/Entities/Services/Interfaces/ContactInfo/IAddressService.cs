using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
using ProducingAPI.Core.Services.Validators;

namespace ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo
{
    public interface IAddressService
    {
        Task<GetAddressDto> GetAddressByIdAsync(int addressId);
        Task<int> CreateAddressAsync(CreateAddressDto addressDto);
        Task UpdateAddressAsync(int addressId, UpdateAddressDto addressDto);
        Task DeleteAddressAsync(int addressId);

        //Aux
        Task<List<GetAddressDto>> GetAddressesByContactInfoIdAsync(int contactInfoId);
        Task<List<GetAddressDto>> GetAddressesByCustomerIdAsync(int customerId);
        Task<List<GetAddressDto>> GetAddressesByCarrierIdAsync(int carrierId);

        Task AssignToCustomerAsync(int addressId, int customerId);
        Task AssignToCarrierAsync(int addressId, int carrierId);

        Task ValidateOwnershipAsync(int addressId, OwnerType ownerType, int ownerId);
    }
}
