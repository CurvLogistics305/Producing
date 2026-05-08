using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.ContactInfo;
using ContactInfoEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation.ContactInfo;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.ContactInfo
{
    public class ContactInfoService(
        IContactInfoRepository contactInfoRepository) : IContactInfoService
    {
        private readonly IContactInfoRepository _contactInfoRepository = contactInfoRepository;

        public async Task<List<SearchItemDto>> SearchAsync(string query)
        {
            var contacts = await _contactInfoRepository.SearchAsync(query, 10);

            return [.. contacts.Select(c => new SearchItemDto
            {
                Id = c.ContactInfoId,

                // Main identity
                Label = !string.IsNullOrEmpty(c.Name)
                    ? c.Name
                    : c.NickName ?? "Unnamed Contact",

                // Context (VERY important UX)
                SubLabel =
                    c.Emails.FirstOrDefault() != null
                        ? c.Emails.First().EmailAddress
                        : c.Phones.FirstOrDefault() != null
                            ? c.Phones.First().Number
                            : c.Title,

                Type = "Contact",

                Route = $"/contacts/view/{c.ContactInfoId}"
            })];
        }

        public async Task<PaginatedResult<GetContactInfoDto>> GetContactInfosPaginatedAsync(ContactInfoQueryParameters parameters)
        {
            return await _contactInfoRepository.GetContactInfosPaginatedAsync(parameters);
        }

        //NOTE: TO BE IGNORED
        public async Task<List<GetContactInfoDto>> GetAllContactInfosAsync()
        {
            var contactInfos = await _contactInfoRepository.GetAllAsync();

            return [.. contactInfos.Select(c => new GetContactInfoDto
            {
                ContactInfoId = c.ContactInfoId,
                Name = c.Name,
                Title = c.Title,
                NickName = c.NickName,
                DateOfBirth = c.DateOfBirth,
                //No need to load these sub-properties in getAll
                AddressIds = [],//[.. c.Addresses.Select(a => a.AddressId)],
                EmailIds = [],//[.. c.Emails.Select(e => e.EmailId)],
                PhoneIds = [], //[.. c.Phones.Select(p => p.PhoneId)]
                CreatedById = c.CreatedById,
                CreatedDate = c.CreatedDate,
                UpdatedById = c.UpdatedById,
                LastUpdatedOn = c.LastUpdatedOn
            })];
        }

        public async Task<GetContactInfoDto> GetContactInfoByIdAsync(int contactInfoId)
        {
            var contactInfo = await _contactInfoRepository.GetContactInfoDetailsByIdAsync(contactInfoId) ??
                throw new Exception("ContactInfo not found");

            return contactInfo;
        }

        public async Task<ContactInfoEntity> GetContactInfoEntityByIdAsync(int contactInfoId)
        {
            return await _contactInfoRepository.GetByIdAsync(contactInfoId);
        }

        public async Task<int> CreateContactInfoAsync(CreateContactInfoDto contactInfoDto)
        {
            var contactInfo = new ContactInfoEntity
            {
                Name = contactInfoDto.Name,
                Title = contactInfoDto.Title,
                NickName = contactInfoDto.NickName,
                DateOfBirth = contactInfoDto.DateOfBirth?.Date,
                CreatedById = contactInfoDto.CreatedById
                // Related entities (addresses, emails, phones) are assumed to be handled by their own services
            };

            await _contactInfoRepository.AddAsync(contactInfo);

            return contactInfo.ContactInfoId;
        }

        public async Task UpdateContactInfoAsync(int contactInfoId, UpdateContactInfoDto contactInfoDto)
        {
            var contactInfo = await _contactInfoRepository.GetByIdAsync(contactInfoId) ??
                throw new Exception("ContactInfo not found");

            // Update only the fields in ContactInfo itself, not related entities
            contactInfo.Name = contactInfoDto.Name;
            contactInfo.Title = contactInfoDto.Title;
            contactInfo.NickName = contactInfoDto.NickName;
            contactInfo.DateOfBirth = contactInfoDto.DateOfBirth;

            contactInfo.UpdatedById = contactInfoDto.UpdatedById;

            // Update ContactInfo (related entities will be updated via their respective services)
            await _contactInfoRepository.UpdateAsync(contactInfo);
        }

        public async Task DeleteContactInfoAsync(int contactInfoId)
        {
            await _contactInfoRepository.DeleteAsync(contactInfoId);
        }
    }
}
