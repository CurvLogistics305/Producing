using ProducingAPI.Core.Domain.DTOs.Entities.Products.Package;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;
using ProducingAPI.Core.Services.Entities.Interfaces.Temperatures;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Packages
{
    public class PackageService(
            IPackageRepository packageRepository,
            IPackageValueService packageValueService,
            ITemperatureService temperatureService,
            IPackageVolumeService packageVolumeService) : IPackageService
    {
        private readonly IPackageRepository _packageRepository = packageRepository;
        private readonly IPackageValueService _packageValueService = packageValueService;
        private readonly ITemperatureService _temperatureService = temperatureService;
        private readonly IPackageVolumeService _packageVolumeService = packageVolumeService;

        public async Task<List<GetPackageDto>> GetAllPackagesAsync()
        {
            var packages = await _packageRepository.GetAllAsync();

            return packages.Select(package => new GetPackageDto
            {
                PackageId = package.PackageId,
                Deleted = package.Deleted,
                Height = package.Height,
                Width = package.Width,
                Length = package.Length,
                Unit = package.Unit,
                PackageUnit = package.PackageUnit,
                Qty = package.Qty,
                Ti = package.Ti,
                High = package.High,
                IsBaseUnit = package.IsBaseUnit,
                IsStackable = package.IsStackable,
                MaxStackCount = package.MaxStackCount,
                Nmfc = package.Nmfc,
                NmfcSub = package.NmfcSub,
                FreightClass = package.FreightClass,
                PackageValueId = package.PackageValueId,
                TemperatureId = package.TemperatureId,
                PackageVolumeId = package.PackageVolumeId
            }).ToList();
        }

        public async Task<GetPackageDto> GetPackageByIdAsync(int packageId)
        {
            var package = await _packageRepository.GetByIdAsync(packageId) ??
                throw new Exception("Package not found");

            return new GetPackageDto
            {
                PackageId = package.PackageId,
                Deleted = package.Deleted,
                Height = package.Height,
                Width = package.Width,
                Length = package.Length,
                Unit = package.Unit,
                PackageUnit = package.PackageUnit,
                Qty = package.Qty,
                Ti = package.Ti,
                High = package.High,
                IsBaseUnit = package.IsBaseUnit,
                IsStackable = package.IsStackable,
                MaxStackCount = package.MaxStackCount,
                Nmfc = package.Nmfc,
                NmfcSub = package.NmfcSub,
                FreightClass = package.FreightClass,
                PackageValueId = package.PackageValueId,
                TemperatureId = package.TemperatureId,
                PackageVolumeId = package.PackageVolumeId
            };
        }

        public async Task<int> CreatePackageAsync(CreatePackageDto packageDto)
        {
            // Validate related entities using services if necessary
            _ = await _packageValueService.GetPackageValueByIdAsync(packageDto.PackageValueId)
                ?? throw new Exception("Package value not found");

            _ = await _temperatureService.GetTemperatureByIdAsync(packageDto.TemperatureId)
                ?? throw new Exception("Temperature instructions not found");

            _ = await _packageVolumeService.GetPackageVolumeByIdAsync(packageDto.PackageVolumeId)
                ?? throw new Exception("Package volume not found");

            var package = new Package
            {
                Height = packageDto.Height,
                Width = packageDto.Width,
                Length = packageDto.Length,
                Unit = packageDto.Unit,
                PackageUnit = packageDto.PackageUnit,
                Qty = packageDto.Qty,
                Ti = packageDto.Ti,
                High = packageDto.High,
                IsBaseUnit = packageDto.IsBaseUnit,
                IsStackable = packageDto.IsStackable,
                MaxStackCount = packageDto.MaxStackCount,
                Nmfc = packageDto.Nmfc,
                NmfcSub = packageDto.NmfcSub,
                FreightClass = packageDto.FreightClass,
                PackageValueId = packageDto.PackageValueId,
                TemperatureId = packageDto.TemperatureId,
                PackageVolumeId = packageDto.PackageVolumeId,
                Deleted = false // Default value for new package creation
            };

            await _packageRepository.AddAsync(package);
            return package.PackageId;
        }

        public async Task UpdatePackageAsync(int packageId, UpdatePackageDto packageDto)
        {
            var package = await _packageRepository.GetByIdAsync(packageId) ??
                throw new Exception("Package not found");

            // Update properties
            package.Height = packageDto.Height;
            package.Width = packageDto.Width;
            package.Length = packageDto.Length;
            package.Unit = packageDto.Unit;
            package.PackageUnit = packageDto.PackageUnit;
            package.Qty = packageDto.Qty;
            package.Ti = packageDto.Ti;
            package.High = packageDto.High;
            package.IsBaseUnit = packageDto.IsBaseUnit;
            package.IsStackable = packageDto.IsStackable;
            package.MaxStackCount = packageDto.MaxStackCount;
            package.Nmfc = packageDto.Nmfc;
            package.NmfcSub = packageDto.NmfcSub;
            package.FreightClass = packageDto.FreightClass;
            package.PackageValueId = packageDto.PackageValueId;
            package.TemperatureId = packageDto.TemperatureId;
            package.PackageVolumeId = packageDto.PackageVolumeId;

            await _packageRepository.UpdateAsync(package);
        }

        public async Task DeletePackageAsync(int packageId)
        {
            var package = await _packageRepository.GetByIdAsync(packageId) ??
                throw new Exception("Package not found");

            // Soft-delete logic or direct deletion if applicable
            package.Deleted = true;
            await _packageRepository.UpdateAsync(package);

            //NOTE: ndaq munesh me bo _packageRepository.Delete(package) nese don me fshi tamon
        }
    }
}
