using ProducingAPI.Core.Domain.DTOs.Entities.Temperatures;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures;
using ProducingAPI.Core.Services.Entities.Interfaces.Temperatures;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Temperatures;

namespace ProducingAPI.Core.Services.Entities.Implementations.Temperatures
{
    public class TemperatureService(ITemperatureRepository temperatureRepository, ITemperatureStatusService temperatureStatusService) : ITemperatureService
    {
        private readonly ITemperatureRepository _temperatureRepository = temperatureRepository;
        private readonly ITemperatureStatusService _temperatureStatusService = temperatureStatusService;

        public async Task<GetTemperatureDto> GetTemperatureByIdAsync(int temperatureId)
        {
            var temperature = await _temperatureRepository.GetByIdAsync(temperatureId) ??
                throw new Exception("Temperature not found");

            return new GetTemperatureDto
            {
                TemperatureId = temperature.TemperatureId,
                TemperatureName = temperature.TemperatureName,
                Temp = temperature.Temp,
                Unit = temperature.Unit,
                Max = temperature.Max,
                Min = temperature.Min,
                TemperatureStatusId = temperature.TemperatureStatusId
            };
        }

        public async Task<List<GetTemperatureDto>> GetAllTemperaturesAsync()
        {
            var temperatures = await _temperatureRepository.GetAllAsync();

            return [.. temperatures.Select(t => new GetTemperatureDto
            {
                TemperatureId = t.TemperatureId,
                TemperatureName = t.TemperatureName,
                Temp = t.Temp,
                Unit = t.Unit,
                Max = t.Max,
                Min = t.Min,
                TemperatureStatusId = t.TemperatureStatusId
            })];
        }

        public async Task<int> CreateTemperatureAsync(CreateTemperatureDto temperatureDto)
        {
            _ = await _temperatureStatusService.GetTemperatureStatusByIdAsync(temperatureDto.TemperatureStatusId) ??
                throw new Exception("Temperature status not found");

            var temperature = new Temperature
            {
                TemperatureName = temperatureDto.TemperatureName,
                Temp = temperatureDto.Temp,
                Unit = temperatureDto.Unit,
                Max = temperatureDto.Max,
                Min = temperatureDto.Min,
                TemperatureStatusId = temperatureDto.TemperatureStatusId
            };

            await _temperatureRepository.AddAsync(temperature);

            return temperature.TemperatureId;
        }

        public async Task UpdateTemperatureAsync(int temperatureId, UpdateTemperatureDto temperatureDto)
        {
            var temperature = await _temperatureRepository.GetByIdAsync(temperatureId) ??
                throw new Exception("Temperature not found");

            _ = await _temperatureStatusService.GetTemperatureStatusByIdAsync(temperatureDto.TemperatureStatusId) ??
                throw new Exception("Temperature status not found");

            temperature.TemperatureName = temperatureDto.TemperatureName;
            temperature.Temp = temperatureDto.Temp;
            temperature.Unit = temperatureDto.Unit;
            temperature.Max = temperatureDto.Max;
            temperature.Min = temperatureDto.Min;
            temperature.TemperatureStatusId = temperatureDto.TemperatureStatusId;

            await _temperatureRepository.UpdateAsync(temperature);
        }

        public async Task DeleteTemperatureAsync(int temperatureId)
        {
            await _temperatureRepository.DeleteAsync(temperatureId);
        }
    }
}
