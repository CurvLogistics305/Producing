using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.TotalSegmentValue;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class TotalSegmentValueService(ITotalSegmentValueRepository totalSegmentValueRepository) : ITotalSegmentValueService
    {
        private readonly ITotalSegmentValueRepository _totalSegmentValueRepository = totalSegmentValueRepository;

        public async Task<GetTotalSegmentValueDto> GetTotalSegmentValueByIdAsync(int totalSegmentValueId)
        {
            var totalSegmentValue = await _totalSegmentValueRepository.GetByIdAsync(totalSegmentValueId);

            return totalSegmentValue == null
                ? throw new Exception("TotalSegmentValue not found")
                : new GetTotalSegmentValueDto
                {
                    TotalSegmentValueId = totalSegmentValue.TotalSegmentValueId,
                    Sync = totalSegmentValue.Sync,
                    Currency = totalSegmentValue.Currency,
                    Value = totalSegmentValue.Value
                };
        }

        public async Task<List<GetTotalSegmentValueDto>> GetAllTotalSegmentValuesAsync()
        {
            var totalSegmentValues = await _totalSegmentValueRepository.GetAllAsync();

            return totalSegmentValues.Select(tsv => new GetTotalSegmentValueDto
            {
                TotalSegmentValueId = tsv.TotalSegmentValueId,
                Sync = tsv.Sync,
                Currency = tsv.Currency,
                Value = tsv.Value
            }).ToList();
        }

        public async Task<int> CreateTotalSegmentValueAsync(CreateTotalSegmentValueDto totalSegmentValueDto)
        {
            var totalSegmentValue = new TotalSegmentValue
            {
                Sync = totalSegmentValueDto.Sync,
                Currency = totalSegmentValueDto.Currency,
                Value = totalSegmentValueDto.Value
            };

            await _totalSegmentValueRepository.AddAsync(totalSegmentValue);

            return totalSegmentValue.TotalSegmentValueId;
        }

        public async Task UpdateTotalSegmentValueAsync(int totalSegmentValueId, UpdateTotalSegmentValueDto totalSegmentValueDto)
        {
            var totalSegmentValue = await _totalSegmentValueRepository.GetByIdAsync(totalSegmentValueId) ??
                throw new Exception("TotalSegmentValue not found");

            totalSegmentValue.Sync = totalSegmentValueDto.Sync;
            totalSegmentValue.Currency = totalSegmentValueDto.Currency;
            totalSegmentValue.Value = totalSegmentValueDto.Value;

            await _totalSegmentValueRepository.UpdateAsync(totalSegmentValue);
        }

        public async Task DeleteTotalSegmentValueAsync(int totalSegmentValueId)
        {
            await _totalSegmentValueRepository.DeleteAsync(totalSegmentValueId);
        }
    }
}
