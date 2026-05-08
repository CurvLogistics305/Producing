using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Thresholds;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Thresholds;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Thresholds;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Thresholds;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Thresholds
{
    public class ThresholdService(IThresholdRepository thresholdRepository) : IThresholdService
    {
        private readonly IThresholdRepository _thresholdRepository = thresholdRepository;

        public async Task<GetThresholdDto> GetThresholdByIdAsync(int thresholdId)
        {
            var threshold = await _thresholdRepository.GetByIdAsync(thresholdId);

            return threshold == null
                ? throw new Exception("Threshold not found")
                : new GetThresholdDto
                {
                    ThresholdId = threshold.ThresholdId,
                    IsEnabled = threshold.IsEnabled,
                    Value = threshold.Value
                };
        }

        public async Task<List<GetThresholdDto>> GetAllThresholdsAsync()
        {
            var thresholds = await _thresholdRepository.GetAllAsync();

            return thresholds.Select(t => new GetThresholdDto
            {
                ThresholdId = t.ThresholdId,
                IsEnabled = t.IsEnabled,
                Value = t.Value
            }).ToList();
        }

        public async Task<int> CreateThresholdAsync(CreateThresholdDto thresholdDto)
        {
            var threshold = new Threshold
            {
                IsEnabled = thresholdDto.IsEnabled,
                Value = thresholdDto.Value
            };

            await _thresholdRepository.AddAsync(threshold);

            return threshold.ThresholdId;
        }

        public async Task UpdateThresholdAsync(int thresholdId, UpdateThresholdDto thresholdDto)
        {
            var threshold = await _thresholdRepository.GetByIdAsync(thresholdId) ??
                throw new Exception("Threshold not found");

            threshold.IsEnabled = thresholdDto.IsEnabled;
            threshold.Value = thresholdDto.Value;

            await _thresholdRepository.UpdateAsync(threshold);
        }

        public async Task DeleteThresholdAsync(int thresholdId)
        {
            await _thresholdRepository.DeleteAsync(thresholdId);
        }
    }
}
