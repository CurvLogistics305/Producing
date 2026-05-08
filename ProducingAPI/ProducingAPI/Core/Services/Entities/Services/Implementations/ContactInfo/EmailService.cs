using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Validators;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.ContactInfo
{
    public class EmailService(IEmailRepository emailRepository,
        IEntityOwnershipValidator entityOwnershipValidator) : IEmailService
    {
        private readonly IEmailRepository _emailRepository = emailRepository;
        private readonly IEntityOwnershipValidator _entityOwnershipValidator = entityOwnershipValidator;

        public async Task<GetEmailDto> GetEmailByIdAsync(int emailId)
        {
            var email = await _emailRepository.GetByIdAsync(emailId);
            return email == null
                ? throw new Exception("Email not found")
                : new GetEmailDto
                {
                    EmailId = email.EmailId,
                    EmailAddress = email.EmailAddress,
                    Type = email.Type,
                    IsPrimary = email.IsPrimary,

                    ContactInfoId = email.ContactInfoId,
                    CustomerId = email.CustomerId,
                    CarrierId = email.CarrierId,

                    CreatedDate = email.CreatedDate,
                };
        }

        public async Task<int> CreateEmailAsync(CreateEmailDto emailDto)
        {
            var email = new Email
            {
                EmailAddress = emailDto.EmailAddress,
                Type = emailDto.Type,
                IsPrimary = emailDto.IsPrimary,

                ContactInfoId = emailDto.ContactInfoId,
                CustomerId = emailDto.CustomerId,
                CarrierId = emailDto.CarrierId,

                CreatedDate = DateTime.UtcNow
            };

            await _emailRepository.AddAsync(email);

            return email.EmailId;
        }

        public async System.Threading.Tasks.Task UpdateEmailAsync(int emailId, UpdateEmailDto emailDto)
        {
            var email = await _emailRepository.GetByIdAsync(emailId);

            if (email != null)
            {
                email.EmailAddress = emailDto.EmailAddress;
                email.Type = emailDto.Type;
                email.IsPrimary = emailDto.IsPrimary;

                //email.ContactInfoId = emailDto.ContactInfoId;
                //email.CustomerId = emailDto.CustomerId;
                //email.CarrierId = emailDto.CarrierId;

                await _emailRepository.UpdateAsync(email);
            }
        }

        public async System.Threading.Tasks.Task DeleteEmailAsync(int emailId)
        {
            await _emailRepository.DeleteAsync(emailId);
        }

        public async Task<List<GetEmailDto>> GetEmailsByContactInfoIdAsync(int contactInfoId)
        {
            var emails = await _emailRepository.GetEmailsByContactInfoIdAsync(contactInfoId);

            return [.. emails.Select(email => new GetEmailDto
            {
                EmailId = email.EmailId,
                EmailAddress = email.EmailAddress,
                Type = email.Type,
                IsPrimary = email.IsPrimary,

                ContactInfoId = email.ContactInfoId,
                CustomerId = email.CustomerId,
                CarrierId = email.CarrierId,

                CreatedDate = email.CreatedDate
            })];
        }

        public async Task<List<GetEmailDto>> GetEmailsByCustomerIdAsync(int customerId)
        {
            var list = await _emailRepository.GetEmailsByCustomerIdAsync(customerId);

            return [.. list.Select(e => new GetEmailDto
            {
                EmailId = e.EmailId,
                EmailAddress = e.EmailAddress,
                Type = e.Type,
                IsPrimary = e.IsPrimary,
                ContactInfoId = e.ContactInfoId ?? 0,
                CustomerId = e.CustomerId,
                CreatedDate = e.CreatedDate
            })];
        }

        public async Task<List<GetEmailDto>> GetEmailsByCarrierIdAsync(int carrierId)
        {
            var list = await _emailRepository.GetEmailsByCarrierIdAsync(carrierId);

            return [.. list.Select(e => new GetEmailDto
            {
                EmailId = e.EmailId,
                EmailAddress = e.EmailAddress,
                Type = e.Type,
                IsPrimary = e.IsPrimary,
                ContactInfoId = e.ContactInfoId ?? 0,
                CarrierId = e.CarrierId,
                CreatedDate = e.CreatedDate
            })];
        }

        public async System.Threading.Tasks.Task AssignToCustomerAsync(int emailId, int customerId)
        {
            var email = await _emailRepository.GetByIdAsync(emailId)
                ?? throw new Exception("Email not found");

            email.CustomerId = customerId;
            email.ContactInfoId = null;

            await _emailRepository.UpdateAsync(email);
        }

        public async System.Threading.Tasks.Task AssignToCarrierAsync(int emailId, int carrierId)
        {
            var email = await _emailRepository.GetByIdAsync(emailId)
                ?? throw new Exception("Email not found");

            email.CarrierId = carrierId;
            email.ContactInfoId = null;

            await _emailRepository.UpdateAsync(email);
        }

        public System.Threading.Tasks.Task ValidateOwnershipAsync(int emailId, OwnerType ownerType, int ownerId) => _entityOwnershipValidator.ValidateEmailOwnershipAsync(emailId, ownerType, ownerId);
    }
}
