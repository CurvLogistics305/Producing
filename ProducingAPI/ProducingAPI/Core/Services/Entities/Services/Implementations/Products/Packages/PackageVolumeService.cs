using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.PackageVolume;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Packages;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Packages
{
    public class PackageVolumeService(IPackageVolumeRepository packageVolumeRepository) : IPackageVolumeService
    {
        private readonly IPackageVolumeRepository _packageVolumeRepository = packageVolumeRepository;

        public async Task<GetPackageVolumeDto> GetPackageVolumeByIdAsync(int packageVolumeId)
        {
            var packageVolume = await _packageVolumeRepository.GetByIdAsync(packageVolumeId) ??
                throw new Exception("PackageVolume not found");

            return new GetPackageVolumeDto
            {
                PackageVolumeId = packageVolume.PackageVolumeId,
                Amount = packageVolume.Amount,
                Unit = packageVolume.Unit
            };
        }

        public async Task<List<GetPackageVolumeDto>> GetAllPackageVolumesAsync()
        {
            var packageVolumes = await _packageVolumeRepository.GetAllAsync();

            return packageVolumes.Select(pv => new GetPackageVolumeDto
            {
                PackageVolumeId = pv.PackageVolumeId,
                Amount = pv.Amount,
                Unit = pv.Unit
            }).ToList();
        }

        public async Task<int> CreatePackageVolumeAsync(CreatePackageVolumeDto packageVolumeDto)
        {
            var packageVolume = new PackageVolume
            {
                Amount = packageVolumeDto.Amount,
                Unit = packageVolumeDto.Unit
            };

            await _packageVolumeRepository.AddAsync(packageVolume);

            return packageVolume.PackageVolumeId;
        }

        public async Task UpdatePackageVolumeAsync(int packageVolumeId, UpdatePackageVolumeDto packageVolumeDto)
        {
            var packageVolume = await _packageVolumeRepository.GetByIdAsync(packageVolumeId) ??
                throw new Exception("PackageVolume not found");

            packageVolume.Amount = packageVolumeDto.Amount;
            packageVolume.Unit = packageVolumeDto.Unit;

            await _packageVolumeRepository.UpdateAsync(packageVolume);
        }

        public async Task DeletePackageVolumeAsync(int packageVolumeId)
        {
            await _packageVolumeRepository.DeleteAsync(packageVolumeId);
        }
    }
}
