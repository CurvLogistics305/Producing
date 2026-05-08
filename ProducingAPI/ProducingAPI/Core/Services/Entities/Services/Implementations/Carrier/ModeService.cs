using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.Mode;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Services.Entities.Interfaces.Carriers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Carriers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Carrier
{
    public class ModeService(IModeRepository modeRepository) : IModeService
    {
        private readonly IModeRepository _modeRepository = modeRepository;

        public async Task<GetModeDto> GetModeByIdAsync(int modeId)
        {
            var mode = await _modeRepository.GetByIdAsync(modeId)
                ?? throw new Exception("Mode not found");

            return new GetModeDto
            {
                ModeId = mode.ModeId,
                ModeCode = mode.ModeCode,
                Deleted = mode.Deleted
            };
        }

        public async Task<List<GetModeDto>> GetAllModesAsync()
        {
            var modes = await _modeRepository.GetAllAsync();

            return modes.Select(m => new GetModeDto
            {
                ModeId = m.ModeId,
                ModeCode = m.ModeCode,
                Deleted = m.Deleted
            }).ToList();
        }

        public async Task<int> CreateModeAsync(CreateModeDto modeDto)
        {
            var mode = new Mode
            {
                ModeCode = modeDto.ModeCode
            };

            await _modeRepository.AddAsync(mode);

            return mode.ModeId;
        }

        public async Task UpdateModeAsync(int modeId, UpdateModeDto modeDto)
        {
            var mode = await _modeRepository.GetByIdAsync(modeId)
                ?? throw new Exception("Mode not found");

            mode.ModeCode = modeDto.ModeCode;
            mode.Deleted = modeDto.Deleted;

            await _modeRepository.UpdateAsync(mode);
        }

        public async Task DeleteModeAsync(int modeId)
        {
            await _modeRepository.DeleteAsync(modeId);
        }
    }
}
