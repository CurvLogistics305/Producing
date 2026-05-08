using ProducingAPI.Core.Domain.DTOs.Entities.Temperatures.TemperatureStatus;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures;
using ProducingAPI.Core.Services.Entities.Interfaces.Temperatures;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Temperatures;

namespace ProducingAPI.Core.Services.Entities.Implementations.Temperatures
{
    public class TemperatureStatusService(ITemperatureStatusRepository temperatureStatusRepository) : ITemperatureStatusService
    {
        private readonly ITemperatureStatusRepository _temperatureStatusRepository = temperatureStatusRepository;

        public async Task<GetTemperatureStatusDto> GetTemperatureStatusByIdAsync(int temperatureStatusId)
        {
            var temperatureStatus = await _temperatureStatusRepository.GetByIdAsync(temperatureStatusId) ??
                throw new Exception("TemperatureStatus not found");

            return new GetTemperatureStatusDto
            {
                TemperatureStatusId = temperatureStatus.TemperatureStatusId,
                Status = temperatureStatus.Status
            };
        }

        public async Task<List<GetTemperatureStatusDto>> GetAllTemperatureStatusesAsync()
        {
            var temperatureStatuses = await _temperatureStatusRepository.GetAllAsync();

            return [.. temperatureStatuses.Select(ts => new GetTemperatureStatusDto
            {
                TemperatureStatusId = ts.TemperatureStatusId,
                Status = ts.Status
            })];
        }

        public async Task<int> CreateTemperatureStatusAsync(CreateTemperatureStatusDto temperatureStatusDto)
        {
            var temperatureStatus = new TemperatureStatus
            {
                Status = temperatureStatusDto.Status
            };

            await _temperatureStatusRepository.AddAsync(temperatureStatus);

            return temperatureStatus.TemperatureStatusId;
        }

        public async Task UpdateTemperatureStatusAsync(int temperatureStatusId, UpdateTemperatureStatusDto temperatureStatusDto)
        {
            var temperatureStatus = await _temperatureStatusRepository.GetByIdAsync(temperatureStatusId) ??
                throw new Exception("TemperatureStatus not found");

            temperatureStatus.Status = temperatureStatusDto.Status;

            await _temperatureStatusRepository.UpdateAsync(temperatureStatus);
        }

        public async Task DeleteTemperatureStatusAsync(int temperatureStatusId)
        {
            await _temperatureStatusRepository.DeleteAsync(temperatureStatusId);
        }
    }
}
