using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.Authority;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Services.Entities.Interfaces.Carriers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Carriers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Carrier
{
    public class AuthorityService(IAuthorityRepository authorityRepository) : IAuthorityService
    {
        private readonly IAuthorityRepository _authorityRepository = authorityRepository;

        public async Task<GetAuthorityDto> GetAuthorityByIdAsync(int authorityId)
        {
            var authority = await _authorityRepository.GetByIdAsync(authorityId) ??
                throw new Exception("Authority not found");

            return new GetAuthorityDto
            {
                AuthorityId = authority.AuthorityId,
                CommonAuthority = authority.CommonAuthority,
                ContractAuthority = authority.ContractAuthority
            };
        }

        public async Task<List<GetAuthorityDto>> GetAllAuthoritiesAsync()
        {
            var authorities = await _authorityRepository.GetAllAsync();

            return [.. authorities.Select(a => new GetAuthorityDto
            {
                AuthorityId = a.AuthorityId,
                CommonAuthority = a.CommonAuthority,
                ContractAuthority = a.ContractAuthority
            })];
        }

        public async Task<int> CreateAuthorityAsync(CreateAuthorityDto authorityDto)
        {
            var authority = new Authority
            {
                CommonAuthority = authorityDto.CommonAuthority,
                ContractAuthority = authorityDto.ContractAuthority
            };

            await _authorityRepository.AddAsync(authority);

            return authority.AuthorityId;
        }

        public async Task UpdateAuthorityAsync(int authorityId, UpdateAuthorityDto authorityDto)
        {
            var authority = await _authorityRepository.GetByIdAsync(authorityId) ??
                throw new Exception("Authority not found");

            authority.CommonAuthority = authorityDto.CommonAuthority;
            authority.ContractAuthority = authorityDto.ContractAuthority;

            await _authorityRepository.UpdateAsync(authority);
        }

        public async Task DeleteAuthorityAsync(int authorityId)
        {
            await _authorityRepository.DeleteAsync(authorityId);
        }
    }
}
