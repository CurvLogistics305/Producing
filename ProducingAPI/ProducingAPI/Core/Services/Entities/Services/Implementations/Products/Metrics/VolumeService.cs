using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Volume;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Metrics;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Metrics
{
    public class VolumeService(IVolumeRepository volumeRepository, IUnitService unitService) : IVolumeService
    {
        private readonly IVolumeRepository _volumeRepository = volumeRepository;
        private readonly IUnitService _unitService = unitService;

        public async Task<GetVolumeDto> GetVolumeByIdAsync(int volumeId)
        {
            var volume = await _volumeRepository.GetByIdAsync(volumeId);

            return volume == null
                ? throw new Exception("Volume not found")
                : new GetVolumeDto
                {
                    VolumeId = volume.VolumeId,
                    Value = volume.Value,
                    UnitId = volume.UnitId
                };
        }

        public async Task<List<GetVolumeDto>> GetAllVolumesAsync()
        {
            var volumes = await _volumeRepository.GetAllAsync();

            return [.. volumes.Select(v => new GetVolumeDto
            {
                VolumeId = v.VolumeId,
                Value = v.Value,
                UnitId = v.UnitId
            })];
        }

        public async Task<int> CreateVolumeAsync(CreateVolumeDto volumeDto)
        {
            _ = await _unitService.GetUnitByIdAsync(volumeDto.UnitId) ??
                throw new Exception("Unit not found");

            var volume = new Volume
            {
                Value = volumeDto.Value,
                UnitId = volumeDto.UnitId
            };

            await _volumeRepository.AddAsync(volume);

            return volume.VolumeId;
        }

        public async Task UpdateVolumeAsync(int volumeId, UpdateVolumeDto volumeDto)
        {
            var volume = await _volumeRepository.GetByIdAsync(volumeId) ??
                throw new Exception("Volume not found");

            _ = await _unitService.GetUnitByIdAsync(volumeDto.UnitId) ??
                throw new Exception("Unit not found");

            volume.Value = volumeDto.Value;
            volume.UnitId = volumeDto.UnitId;

            await _volumeRepository.UpdateAsync(volume);
        }

        public async Task DeleteVolumeAsync(int volumeId)
        {
            await _volumeRepository.DeleteAsync(volumeId);
        }
    }
}