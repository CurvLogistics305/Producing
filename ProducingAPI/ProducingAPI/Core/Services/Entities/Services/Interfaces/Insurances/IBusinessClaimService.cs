using ProducingAPI.Core.Domain.DTOs.Entities.Insurances.BusinessClaims;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Insurances
{
    public interface IBusinessClaimService
    {
        Task<int> CreateBusinessClaimAsync(CreateBusinessClaimDto businessClaimDto);
        Task DeleteBusinessClaimAsync(int claimId);
        Task<List<GetBusinessClaimDto>> GetAllBusinessClaimsAsync();
        Task<GetBusinessClaimDto> GetBusinessClaimByIdAsync(int claimId);
        Task UpdateBusinessClaimAsync(int claimId, UpdateBusinessClaimDto businessClaimDto);
    }
}
