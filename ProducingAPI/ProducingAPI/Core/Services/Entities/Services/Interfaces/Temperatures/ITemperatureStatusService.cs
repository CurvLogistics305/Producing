using ProducingAPI.Core.Domain.DTOs.Entities.Temperatures.TemperatureStatus;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Temperatures
{
    public interface ITemperatureStatusService
    {
        Task<List<GetTemperatureStatusDto>> GetAllTemperatureStatusesAsync();
        Task<GetTemperatureStatusDto> GetTemperatureStatusByIdAsync(int temperatureStatusId);
        Task<int> CreateTemperatureStatusAsync(CreateTemperatureStatusDto temperatureStatusDto);
        Task UpdateTemperatureStatusAsync(int temperatureStatusId, UpdateTemperatureStatusDto temperatureStatusDto);
        Task DeleteTemperatureStatusAsync(int temperatureStatusId);
    }
}
