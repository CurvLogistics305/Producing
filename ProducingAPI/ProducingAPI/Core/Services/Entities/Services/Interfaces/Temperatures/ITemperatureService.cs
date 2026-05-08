using ProducingAPI.Core.Domain.DTOs.Entities.Temperatures;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Temperatures
{
    public interface ITemperatureService
    {
        Task<List<GetTemperatureDto>> GetAllTemperaturesAsync();
        Task<GetTemperatureDto> GetTemperatureByIdAsync(int temperatureId);
        Task<int> CreateTemperatureAsync(CreateTemperatureDto temperatureDto);
        Task UpdateTemperatureAsync(int temperatureId, UpdateTemperatureDto temperatureDto);
        Task DeleteTemperatureAsync(int temperatureId);
    }
}
