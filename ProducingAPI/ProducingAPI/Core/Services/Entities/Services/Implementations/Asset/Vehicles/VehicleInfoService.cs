using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.VehicleInfo;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset.Vehicles;

namespace ProducingAPI.Core.Services.Entities.Implementations.Asset.Vehicles
{
    public class VehicleInfoService(IVehicleInfoRepository vehicleInfoRepository, IVINService vinService) : IVehicleInfoService
    {
        private readonly IVehicleInfoRepository _vehicleInfoRepository = vehicleInfoRepository;
        private readonly IVINService _vinService = vinService;

        public async Task<List<GetVehicleInfoDto>> GetAllVehicleInfosAsync()
        {
            var vehicles = await _vehicleInfoRepository.GetAllAsync();

            return vehicles.Select(v => new GetVehicleInfoDto
            {
                VehicleInfoId = v.VehicleInfoId,
                Make = v.Make,
                Model = v.Model,
                Size = v.Size,
                Class = v.Class,
                Color = v.Color,
                Weight = v.Weight,
                VINId = v.VINId
            }).ToList();
        }

        public async Task<GetVehicleInfoDto> GetVehicleInfoByIdAsync(int vehicleInfoId)
        {
            var vehicle = await _vehicleInfoRepository.GetByIdAsync(vehicleInfoId) ??
                          throw new Exception("VehicleInfo not found");

            return new GetVehicleInfoDto
            {
                VehicleInfoId = vehicle.VehicleInfoId,
                Make = vehicle.Make,
                Model = vehicle.Model,
                Size = vehicle.Size,
                Class = vehicle.Class,
                Color = vehicle.Color,
                Weight = vehicle.Weight,
                VINId = vehicle.VINId
            };
        }

        public async Task<int> CreateVehicleInfoAsync(CreateVehicleInfoDto vehicleDto)
        {
            var vin = await _vinService.GetVinByIdAsync(vehicleDto.VINId) ?? throw new Exception("VIN not found");

            var vehicle = new VehicleInfo
            {
                Make = vehicleDto.Make,
                Model = vehicleDto.Model,
                Size = vehicleDto.Size,
                Class = vehicleDto.Class,
                Color = vehicleDto.Color,
                Weight = vehicleDto.Weight,
                VINId = vehicleDto.VINId
            };

            await _vehicleInfoRepository.AddAsync(vehicle);

            return vehicle.VehicleInfoId;
        }

        public async Task UpdateVehicleInfoAsync(int vehicleInfoId, UpdateVehicleInfoDto vehicleDto)
        {
            var vehicle = await _vehicleInfoRepository.GetByIdAsync(vehicleInfoId) ??
                          throw new Exception("VehicleInfo not found");

            vehicle.Make = vehicleDto.Make;
            vehicle.Model = vehicleDto.Model;
            vehicle.Size = vehicleDto.Size;
            vehicle.Class = vehicleDto.Class;
            vehicle.Color = vehicleDto.Color;
            vehicle.Weight = vehicleDto.Weight;
            vehicle.VINId = vehicleDto.VINId;

            await _vehicleInfoRepository.UpdateAsync(vehicle);
        }

        public async Task DeleteVehicleInfoAsync(int vehicleInfoId)
        {
            await _vehicleInfoRepository.DeleteAsync(vehicleInfoId);
        }
    }
}
