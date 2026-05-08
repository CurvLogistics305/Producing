using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Times.LayoverTime;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Times;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Times;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Times;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Times
{
    public class LayoverTimeService(ILayoverTimeRepository layoverTimeRepository) : ILayoverTimeService
    {
        private readonly ILayoverTimeRepository _layoverTimeRepository = layoverTimeRepository;

        public async Task<GetLayoverTimeDto> GetLayoverTimeByIdAsync(int layoverTimeId)
        {
            var layoverTime = await _layoverTimeRepository.GetByIdAsync(layoverTimeId);

            return layoverTime == null
                ? throw new Exception("LayoverTime not found")
                : new GetLayoverTimeDto
                {
                    LayoverTimeId = layoverTime.LayoverTimeId,
                    Value = layoverTime.Value,
                    Units = layoverTime.Units
                };
        }

        public async Task<List<GetLayoverTimeDto>> GetAllLayoverTimesAsync()
        {
            var layoverTimes = await _layoverTimeRepository.GetAllAsync();

            return layoverTimes.Select(lt => new GetLayoverTimeDto
            {
                LayoverTimeId = lt.LayoverTimeId,
                Value = lt.Value,
                Units = lt.Units
            }).ToList();
        }

        public async Task<int> CreateLayoverTimeAsync(CreateLayoverTimeDto layoverTimeDto)
        {
            var layoverTime = new LayoverTime
            {
                Value = layoverTimeDto.Value,
                Units = layoverTimeDto.Units
            };

            await _layoverTimeRepository.AddAsync(layoverTime);

            return layoverTime.LayoverTimeId;
        }

        public async Task UpdateLayoverTimeAsync(int layoverTimeId, UpdateLayoverTimeDto layoverTimeDto)
        {
            var layoverTime = await _layoverTimeRepository.GetByIdAsync(layoverTimeId) ??
                throw new Exception("LayoverTime not found");

            layoverTime.Value = layoverTimeDto.Value;
            layoverTime.Units = layoverTimeDto.Units;

            await _layoverTimeRepository.UpdateAsync(layoverTime);
        }

        public async Task DeleteLayoverTimeAsync(int layoverTimeId)
        {
            await _layoverTimeRepository.DeleteAsync(layoverTimeId);
        }
    }
}
