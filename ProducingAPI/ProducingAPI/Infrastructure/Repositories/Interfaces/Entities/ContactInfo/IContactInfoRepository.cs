using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using ContactInfoEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation.ContactInfo;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.ContactInfo
{
    public interface IContactInfoRepository : IBaseRepository<ContactInfoEntity>
    {
        Task<List<ContactInfoEntity>> SearchAsync(string query, int take = 5);
        Task<PaginatedResult<GetContactInfoDto>> GetContactInfosPaginatedAsync(ContactInfoQueryParameters parameters);
        Task<GetContactInfoDto?> GetContactInfoDetailsByIdAsync(int contactInfoId);
        // Additional methods specific to ContactInfo can be added here
    }
}
