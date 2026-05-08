using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Device;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Asset
{
    public interface IDeviceService
    {
        Task<Guid> CreateDeviceAsync(CreateDeviceDto deviceDto);
        Task DeletePackageAsync(Guid deviceId);
        Task<List<GetDeviceDto>> GetAllDevicesAsync();
        Task<GetDeviceDto> GetDeviceByIdAsync(Guid deviceId);
        Task UpdateDeviceAsync(Guid deviceId, UpdateDeviceDto deviceDto);
    }
}
