using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
using ProducingAPI.Core.Services.Validators;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo
{
    public interface IEmailService
    {
        Task<GetEmailDto> GetEmailByIdAsync(int emailId);
        Task<int> CreateEmailAsync(CreateEmailDto emailDto);
        Task UpdateEmailAsync(int emailId, UpdateEmailDto emailDto);
        Task DeleteEmailAsync(int emailId);

        //Aux
        Task<List<GetEmailDto>> GetEmailsByContactInfoIdAsync(int contactInfoId);
        Task<List<GetEmailDto>> GetEmailsByCustomerIdAsync(int customerId);
        Task<List<GetEmailDto>> GetEmailsByCarrierIdAsync(int carrierId);

        Task AssignToCustomerAsync(int emailId, int customerId);
        Task AssignToCarrierAsync(int emailId, int carrierId);

        Task ValidateOwnershipAsync(int addressId, OwnerType ownerType, int ownerId);
    }
}
