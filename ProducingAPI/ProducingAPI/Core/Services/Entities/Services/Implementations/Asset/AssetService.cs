using ProducingAPI.Core.Domain.DTOs.Entities.Asset;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset;
using AssetEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Asset;

namespace ProducingAPI.Core.Services.Entities.Implementations.Asset
{
    public class AssetService(IAssetRepository assetRepository) : IAssetService
    {
        private readonly IAssetRepository _assetRepository = assetRepository;

        public async Task<List<GetAssetDto>> GetAllAssetsAsync()
        {
            var assets = await _assetRepository.GetAllAsync();
            return assets.Select(a => new GetAssetDto
            {
                AssetId = a.AssetId,
                Name = a.Name,
                CustomId = a.CustomId,
                VIN = a.VIN,
                Description = a.Description,
                AssetNumber = a.AssetNumber,
                ShipmentId = a.ShipmentId,
                AssetTypeId = a.AssetTypeId,
                LicenseId = a.LicenseId,
                EquipmentId = a.EquipmentId,
                AccountId = a.AccountId,
                MovementStatusId = a.MovementStatusId,
                VehicleInfoId = a.VehicleInfoId,
                TrackingId = a.TrackingId,
                AvailabilityStatus = a.AvailabilityStatus,
                Ownership = a.Ownership,
                Provider = a.Provider,
                Mode = a.Mode,
                MMSI = a.MMSI,
                IMO = a.IMO,
                VesselName = a.VesselName,
                MBL = a.MBL,
                ContainerNumber = a.ContainerNumber,
                DeviceIds = a.Devices.Select(d => d.DeviceId).ToList()
            }).ToList();
        }

        public async Task<GetAssetDto> GetAssetByIdAsync(int assetId)
        {
            var asset = await _assetRepository.GetByIdAsync(assetId) ??
                        throw new Exception("Asset not found");

            return new GetAssetDto
            {
                AssetId = asset.AssetId,
                Name = asset.Name,
                CustomId = asset.CustomId,
                VIN = asset.VIN,
                Description = asset.Description,
                AssetNumber = asset.AssetNumber,
                ShipmentId = asset.ShipmentId,
                AssetTypeId = asset.AssetTypeId,
                LicenseId = asset.LicenseId,
                EquipmentId = asset.EquipmentId,
                AccountId = asset.AccountId,
                MovementStatusId = asset.MovementStatusId,
                VehicleInfoId = asset.VehicleInfoId,
                TrackingId = asset.TrackingId,
                AvailabilityStatus = asset.AvailabilityStatus,
                Ownership = asset.Ownership,
                Provider = asset.Provider,
                Mode = asset.Mode,
                MMSI = asset.MMSI,
                IMO = asset.IMO,
                VesselName = asset.VesselName,
                MBL = asset.MBL,
                ContainerNumber = asset.ContainerNumber,
                DeviceIds = asset.Devices.Select(d => d.DeviceId).ToList()
            };
        }

        public async Task<int> CreateAssetAsync(CreateAssetDto assetDto)
        {
            var asset = new AssetEntity
            {
                Name = assetDto.Name,
                CustomId = assetDto.CustomId,
                VIN = assetDto.VIN,
                Description = assetDto.Description,
                AssetNumber = assetDto.AssetNumber,
                ShipmentId = assetDto.ShipmentId,
                AssetTypeId = assetDto.AssetTypeId,
                LicenseId = assetDto.LicenseId,
                EquipmentId = assetDto.EquipmentId,
                AccountId = assetDto.AccountId,
                MovementStatusId = assetDto.MovementStatusId,
                VehicleInfoId = assetDto.VehicleInfoId,
                TrackingId = assetDto.TrackingId,
                AvailabilityStatus = assetDto.AvailabilityStatus,
                Ownership = assetDto.Ownership,
                Provider = assetDto.Provider,
                Mode = assetDto.Mode,
                MMSI = assetDto.MMSI,
                IMO = assetDto.IMO,
                VesselName = assetDto.VesselName,
                MBL = assetDto.MBL,
                ContainerNumber = assetDto.ContainerNumber
            };

            await _assetRepository.AddAsync(asset);
            return asset.AssetId;
        }

        public async Task UpdateAssetAsync(int assetId, UpdateAssetDto assetDto)
        {
            var asset = await _assetRepository.GetByIdAsync(assetId) ??
                        throw new Exception("Asset not found");

            asset.Name = assetDto.Name;
            asset.CustomId = assetDto.CustomId;
            asset.VIN = assetDto.VIN;
            asset.Description = assetDto.Description;
            asset.AssetNumber = assetDto.AssetNumber;
            asset.ShipmentId = assetDto.ShipmentId;
            asset.AssetTypeId = assetDto.AssetTypeId;
            asset.LicenseId = assetDto.LicenseId;
            asset.EquipmentId = assetDto.EquipmentId;
            asset.AccountId = assetDto.AccountId;
            asset.MovementStatusId = assetDto.MovementStatusId;
            asset.VehicleInfoId = assetDto.VehicleInfoId;
            asset.TrackingId = assetDto.TrackingId;
            asset.AvailabilityStatus = assetDto.AvailabilityStatus;
            asset.Ownership = assetDto.Ownership;
            asset.Provider = assetDto.Provider;
            asset.Mode = assetDto.Mode;
            asset.MMSI = assetDto.MMSI;
            asset.IMO = assetDto.IMO;
            asset.VesselName = assetDto.VesselName;
            asset.MBL = assetDto.MBL;
            asset.ContainerNumber = assetDto.ContainerNumber;

            await _assetRepository.UpdateAsync(asset);
        }

        public async Task DeleteAssetAsync(int assetId)
        {
            await _assetRepository.DeleteAsync(assetId);
        }
    }
}
