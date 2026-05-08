using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.HoldCode;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Inventory;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Inventory
{
    public class HoldCodeService(IHoldCodeRepository holdCodeRepository) : IHoldCodeService
    {
        private readonly IHoldCodeRepository _holdCodeRepository = holdCodeRepository;

        public async Task<GetHoldCodeDto> GetHoldCodeByIdAsync(int holdCodeId)
        {
            var holdCode = await _holdCodeRepository.GetByIdAsync(holdCodeId);

            return holdCode == null
                ? throw new Exception("HoldCode not found")
                : new GetHoldCodeDto
                {
                    HoldCodeId = holdCode.HoldCodeId,
                    Code = holdCode.Code,
                    Description = holdCode.Description
                };
        }

        public async Task<List<GetHoldCodeDto>> GetAllHoldCodesAsync()
        {
            var holdCodes = await _holdCodeRepository.GetAllAsync();

            return holdCodes.Select(hc => new GetHoldCodeDto
            {
                HoldCodeId = hc.HoldCodeId,
                Code = hc.Code,
                Description = hc.Description
            }).ToList();
        }

        public async Task<int> CreateHoldCodeAsync(CreateHoldCodeDto holdCodeDto)
        {
            var holdCode = new HoldCode
            {
                Code = holdCodeDto.Code,
                Description = holdCodeDto.Description
            };

            await _holdCodeRepository.AddAsync(holdCode);

            return holdCode.HoldCodeId;
        }

        public async Task UpdateHoldCodeAsync(int holdCodeId, UpdateHoldCodeDto holdCodeDto)
        {
            var holdCode = await _holdCodeRepository.GetByIdAsync(holdCodeId) ??
                throw new Exception("HoldCode not found");

            holdCode.Code = holdCodeDto.Code;
            holdCode.Description = holdCodeDto.Description;

            await _holdCodeRepository.UpdateAsync(holdCode);
        }

        public async Task DeleteHoldCodeAsync(int holdCodeId)
        {
            await _holdCodeRepository.DeleteAsync(holdCodeId);
        }
    }
}
