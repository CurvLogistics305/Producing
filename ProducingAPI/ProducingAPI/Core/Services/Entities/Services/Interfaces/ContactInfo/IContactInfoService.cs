using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ContactInfoEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation.ContactInfo;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo
{
    public interface IContactInfoService
    {
        Task<List<SearchItemDto>> SearchAsync(string query);
        Task<PaginatedResult<GetContactInfoDto>> GetContactInfosPaginatedAsync(ContactInfoQueryParameters parameters);
        Task<List<GetContactInfoDto>> GetAllContactInfosAsync(); //NOTE: TO BE IGNORED
        Task<GetContactInfoDto> GetContactInfoByIdAsync(int contactInfoId);
        Task<int> CreateContactInfoAsync(CreateContactInfoDto contactInfoDto);
        Task UpdateContactInfoAsync(int contactInfoId, UpdateContactInfoDto contactInfoDto);
        Task DeleteContactInfoAsync(int contactInfoId);

        Task<ContactInfoEntity> GetContactInfoEntityByIdAsync(int contactInfoId);
    }
}
