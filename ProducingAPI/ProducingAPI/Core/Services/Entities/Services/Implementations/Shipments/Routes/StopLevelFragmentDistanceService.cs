using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.StopLevelFragmentDistance;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Routes
{
    public class StopLevelFragmentDistanceService(IStopLevelFragmentDistanceRepository stopLevelFragmentDistanceRepository) : IStopLevelFragmentDistanceService
    {
        private readonly IStopLevelFragmentDistanceRepository _stopLevelFragmentDistanceRepository = stopLevelFragmentDistanceRepository;

        public async Task<GetStopLevelFragmentDistanceDto> GetStopLevelFragmentDistanceByIdAsync(int stopLevelFragmentDistanceId)
        {
            var stopLevelFragmentDistance = await _stopLevelFragmentDistanceRepository.GetByIdAsync(stopLevelFragmentDistanceId);

            return stopLevelFragmentDistance == null
                ? throw new Exception("StopLevelFragmentDistance not found")
                : new GetStopLevelFragmentDistanceDto
                {
                    StopLevelFragmentDistanceId = stopLevelFragmentDistance.StopLevelFragmentDistanceId,
                    Value = stopLevelFragmentDistance.Value,
                    Units = stopLevelFragmentDistance.Units
                };
        }

        public async Task<List<GetStopLevelFragmentDistanceDto>> GetAllStopLevelFragmentDistancesAsync()
        {
            var stopLevelFragmentDistances = await _stopLevelFragmentDistanceRepository.GetAllAsync();

            return stopLevelFragmentDistances.Select(sl => new GetStopLevelFragmentDistanceDto
            {
                StopLevelFragmentDistanceId = sl.StopLevelFragmentDistanceId,
                Value = sl.Value,
                Units = sl.Units
            }).ToList();
        }

        public async Task<int> CreateStopLevelFragmentDistanceAsync(CreateStopLevelFragmentDistanceDto stopLevelFragmentDistanceDto)
        {
            var stopLevelFragmentDistance = new StopLevelFragmentDistance
            {
                Value = stopLevelFragmentDistanceDto.Value,
                Units = stopLevelFragmentDistanceDto.Units
            };

            await _stopLevelFragmentDistanceRepository.AddAsync(stopLevelFragmentDistance);

            return stopLevelFragmentDistance.StopLevelFragmentDistanceId;
        }

        public async Task UpdateStopLevelFragmentDistanceAsync(int stopLevelFragmentDistanceId, UpdateStopLevelFragmentDistanceDto stopLevelFragmentDistanceDto)
        {
            var stopLevelFragmentDistance = await _stopLevelFragmentDistanceRepository.GetByIdAsync(stopLevelFragmentDistanceId) ??
                throw new Exception("StopLevelFragmentDistance not found");

            stopLevelFragmentDistance.Value = stopLevelFragmentDistanceDto.Value;
            stopLevelFragmentDistance.Units = stopLevelFragmentDistanceDto.Units;

            await _stopLevelFragmentDistanceRepository.UpdateAsync(stopLevelFragmentDistance);
        }

        public async Task DeleteStopLevelFragmentDistanceAsync(int stopLevelFragmentDistanceId)
        {
            await _stopLevelFragmentDistanceRepository.DeleteAsync(stopLevelFragmentDistanceId);
        }
    }
}
