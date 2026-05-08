using ProducingAPI.Core.Domain.DTOs.Entities.Carrier;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Insurances;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
//using ContactInfoEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation.ContactInfo;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Carriers
{
    public interface ICarrierRepository : IBaseRepository<Carrier>
    {
        Task<List<Carrier>> SearchAsync(string query, int take = 5);
        Task<PaginatedResult<GetCarrierDto>> GetCarriersPaginatedAsync(CarrierQueryParameters parameters);
        //ContactInfoEntity contactInfo,
        Task<int> AddCarrierWithRelatedEntitiesAsync(
            Carrier carrier,
            IEnumerable<int> contactInfoIds,
            BusinessClaim claim,
            Account parentAccount = null,
            Authority authority = null);

        Task<GetCarrierDto?> GetCarrierDetailsAsync(int carrierId);
        Task UpdateCarrierWithRelationsAsync(
            Carrier carrier,
            IEnumerable<int>? contactInfoIds,
            IEnumerable<int>? addressIds,
            IEnumerable<int>? emailIds,
            IEnumerable<int>? phoneIds
        );

        Task<List<Address>> GetAddressesByCarrierIdAsync(int carrierId);
        Task<List<Email>> GetEmailsByCarrierIdAsync(int carrierId);
        Task<List<Phone>> GetPhonesByCarrierIdAsync(int carrierId);
    }
}
