using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Drivers;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Drivers
{
    public interface IDriverService
    {
        Task CreateDriverAsync(CreateDriverDto driverDto);
        Task DeleteDriverAsync(int driverId);
        Task<List<GetDriverDto>> GetAllDriversAsync();
        Task<GetDriverDto> GetDriverByIdAsync(int driverId);
        Task UpdateDriverAsync(int driverId, UpdateDriverDto driverDto);
    }
}
