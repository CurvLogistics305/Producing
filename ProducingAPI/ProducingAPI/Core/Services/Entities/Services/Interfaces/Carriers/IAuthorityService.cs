using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.Authority;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Carriers
{
    public interface IAuthorityService
    {
        Task<int> CreateAuthorityAsync(CreateAuthorityDto authorityDto);
        Task DeleteAuthorityAsync(int authorityId);
        Task<List<GetAuthorityDto>> GetAllAuthoritiesAsync();
        Task<GetAuthorityDto> GetAuthorityByIdAsync(int authorityId);
        Task UpdateAuthorityAsync(int authorityId, UpdateAuthorityDto authorityDto);
    }
}
