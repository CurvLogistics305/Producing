using ProducingAPI.Core.Domain.DTOs.Entities.Insurances.BusinessClaims;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Insurances;
using ProducingAPI.Core.Services.Entities.Interfaces.Insurances;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Insurances;

namespace ProducingAPI.Core.Services.Entities.Implementations.Insurances
{
    public class BusinessClaimService(IBusinessClaimRepository businessClaimRepository, IContactInfoService contactInfoService) : IBusinessClaimService
    {
        private readonly IBusinessClaimRepository _businessClaimRepository = businessClaimRepository;
        private readonly IContactInfoService _contactInfoService = contactInfoService;

        public async Task<GetBusinessClaimDto> GetBusinessClaimByIdAsync(int claimId)
        {
            var businessClaim = await _businessClaimRepository.GetByIdAsync(claimId) ??
                throw new Exception("BusinessClaim not found");

            return new GetBusinessClaimDto
            {
                ClaimId = businessClaim.ClaimId,
                ClaimName = businessClaim.ClaimName,
                Description = businessClaim.Description,
                FaxNumber = businessClaim.FaxNumber,
                ContactInfoId = businessClaim.ContactInfoId.Value
            };
        }

        public async Task<List<GetBusinessClaimDto>> GetAllBusinessClaimsAsync()
        {
            var businessClaims = await _businessClaimRepository.GetAllAsync();

            return [.. businessClaims.Select(b => new GetBusinessClaimDto
            {
                ClaimId = b.ClaimId,
                ClaimName = b.ClaimName,
                Description = b.Description,
                FaxNumber = b.FaxNumber,
                ContactInfoId = b.ContactInfoId.Value
            })];
        }

        public async Task<int> CreateBusinessClaimAsync(CreateBusinessClaimDto businessClaimDto)
        {
            _ = await _contactInfoService.GetContactInfoByIdAsync(businessClaimDto.ContactInfoId) ??
                throw new Exception("ContactInfo not found");

            var businessClaim = new BusinessClaim
            {
                ClaimName = businessClaimDto.ClaimName,
                Description = businessClaimDto.Description,
                FaxNumber = businessClaimDto.FaxNumber,
                ContactInfoId = businessClaimDto.ContactInfoId
            };

            await _businessClaimRepository.AddAsync(businessClaim);

            return businessClaim.ClaimId;
        }

        public async Task UpdateBusinessClaimAsync(int claimId, UpdateBusinessClaimDto businessClaimDto)
        {
            var businessClaim = await _businessClaimRepository.GetByIdAsync(claimId) ??
                throw new Exception("BusinessClaim not found");

            _ = await _contactInfoService.GetContactInfoByIdAsync(businessClaimDto.ContactInfoId) ??
                throw new Exception("ContactInfo not found");

            businessClaim.ClaimName = businessClaimDto.ClaimName;
            businessClaim.Description = businessClaimDto.Description;
            businessClaim.FaxNumber = businessClaimDto.FaxNumber;
            businessClaim.ContactInfoId = businessClaimDto.ContactInfoId;

            await _businessClaimRepository.UpdateAsync(businessClaim);
        }

        public async Task DeleteBusinessClaimAsync(int claimId)
        {
            await _businessClaimRepository.DeleteAsync(claimId);
        }
    }
}
