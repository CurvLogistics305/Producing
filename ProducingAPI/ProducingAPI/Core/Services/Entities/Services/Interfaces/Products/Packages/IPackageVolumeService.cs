using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.PackageVolume;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages
{
    public interface IPackageVolumeService
    {
        Task<int> CreatePackageVolumeAsync(CreatePackageVolumeDto packageVolumeDto);
        Task DeletePackageVolumeAsync(int packageVolumeId);
        Task<List<GetPackageVolumeDto>> GetAllPackageVolumesAsync();
        Task<GetPackageVolumeDto> GetPackageVolumeByIdAsync(int packageVolumeId);
        Task UpdatePackageVolumeAsync(int packageVolumeId, UpdatePackageVolumeDto packageVolumeDto);
    }
}
