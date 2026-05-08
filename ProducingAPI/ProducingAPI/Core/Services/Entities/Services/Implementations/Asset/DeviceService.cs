using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Device;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset;

namespace ProducingAPI.Core.Services.Entities.Implementations.Asset
{
    public class DeviceService(IDeviceRepository deviceRepository) : IDeviceService
    {
        private readonly IDeviceRepository _deviceRepository = deviceRepository;

        public async Task<List<GetDeviceDto>> GetAllDevicesAsync()
        {
            var devices = await _deviceRepository.GetAllAsync();

            return devices.Select(device => new GetDeviceDto
            {
                DeviceId = device.DeviceId,
                CustomId = device.CustomId,
                CreatedOn = device.CreatedOn,
                LastUpdatedOn = device.LastUpdatedOn,
                Deleted = device.Deleted
            }).ToList();
        }

        public async Task<GetDeviceDto> GetDeviceByIdAsync(Guid deviceId)
        {
            var device = await _deviceRepository.GetByIdAsync(deviceId) ??
                throw new Exception("Device not found");

            return new GetDeviceDto
            {
                DeviceId = device.DeviceId,
                CustomId = device.CustomId,
                CreatedOn = device.CreatedOn,
                LastUpdatedOn = device.LastUpdatedOn,
                Deleted = device.Deleted
            };
        }

        public async Task<Guid> CreateDeviceAsync(CreateDeviceDto deviceDto)
        {
            var device = new Device
            {
                DeviceId = Guid.NewGuid(),
                CustomId = deviceDto.CustomId,
                CreatedOn = DateTime.UtcNow,
                LastUpdatedOn = DateTime.UtcNow,
                Deleted = false
            };

            await _deviceRepository.AddAsync(device);

            return device.DeviceId;
        }

        public async Task UpdateDeviceAsync(Guid deviceId, UpdateDeviceDto deviceDto)
        {
            var device = await _deviceRepository.GetByIdAsync(deviceId) ??
                throw new Exception("Device not found");

            device.CustomId = deviceDto.CustomId;
            device.LastUpdatedOn = DateTime.UtcNow;

            await _deviceRepository.UpdateAsync(device);
        }

        public async Task DeletePackageAsync(Guid deviceId)
        {
            var device = await _deviceRepository.GetByIdAsync(deviceId) ??
                throw new Exception("Device not found");

            // Soft-delete logic or direct deletion if applicable
            device.Deleted = true;
            await _deviceRepository.UpdateAsync(device);

            //NOTE: ndaq munesh me bo _deviceRepository.Delete(package) nese don me fshi tamon
        }
    }
}
