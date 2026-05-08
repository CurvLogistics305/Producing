using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.VehicleInfo;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles
{
    public interface IVehicleInfoService
    {
        Task<int> CreateVehicleInfoAsync(CreateVehicleInfoDto vehicleDto);
        Task DeleteVehicleInfoAsync(int vehicleInfoId);
        Task<List<GetVehicleInfoDto>> GetAllVehicleInfosAsync();
        Task<GetVehicleInfoDto> GetVehicleInfoByIdAsync(int vehicleInfoId);
        Task UpdateVehicleInfoAsync(int vehicleInfoId, UpdateVehicleInfoDto vehicleDto);
    }
}
