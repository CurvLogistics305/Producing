using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Volume;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics
{
    public interface IVolumeService
    {
        Task<int> CreateVolumeAsync(CreateVolumeDto volumeDto);
        Task DeleteVolumeAsync(int volumeId);
        Task<List<GetVolumeDto>> GetAllVolumesAsync();
        Task<GetVolumeDto> GetVolumeByIdAsync(int volumeId);
        Task UpdateVolumeAsync(int volumeId, UpdateVolumeDto volumeDto);
    }
}
