using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;
using ProducingAPI.Core.Services.Validators;

namespace ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo
{
    public interface IPhoneService
    {
        Task<GetPhoneDto> GetPhoneByIdAsync(int phoneId);
        Task<int> CreatePhoneAsync(CreatePhoneDto phoneDto);
        Task UpdatePhoneAsync(int phoneId, UpdatePhoneDto phoneDto);
        Task DeletePhoneAsync(int phoneId);

        //Aux
        Task<List<GetPhoneDto>> GetPhonesByContactInfoIdAsync(int contactInfoId);
        Task<List<GetPhoneDto>> GetPhonesByCustomerIdAsync(int customerId);
        Task<List<GetPhoneDto>> GetPhonesByCarrierIdAsync(int carrierId);

        Task AssignToCustomerAsync(int phoneId, int customerId);
        Task AssignToCarrierAsync(int phoneId, int carrierId);

        Task ValidateOwnershipAsync(int addressId, OwnerType ownerType, int ownerId);
    }
}
