using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.Lane;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Routes
{
    public class LaneService(ILaneRepository laneRepository) : ILaneService
    {
        private readonly ILaneRepository _laneRepository = laneRepository;

        public async Task<GetLaneDto> GetLaneByIdAsync(int laneId)
        {
            var lane = await _laneRepository.GetByIdAsync(laneId);

            return lane == null
                ? throw new Exception("Lane not found")
                : new GetLaneDto
                {
                    LaneId = lane.LaneId,
                    Start = lane.Start,
                    End = lane.End
                };
        }

        public async Task<List<GetLaneDto>> GetAllLanesAsync()
        {
            var lanes = await _laneRepository.GetAllAsync();

            return [.. lanes.Select(l => new GetLaneDto
            {
                LaneId = l.LaneId,
                Start = l.Start,
                End = l.End
            })];
        }

        public async Task<int> CreateLaneAsync(CreateLaneDto laneDto)
        {
            var lane = new Lane
            {
                Start = laneDto.Start,
                End = laneDto.End
            };

            await _laneRepository.AddAsync(lane);

            return lane.LaneId;
        }

        public async Task UpdateLaneAsync(int laneId, UpdateLaneDto laneDto)
        {
            var lane = await _laneRepository.GetByIdAsync(laneId) ??
                throw new Exception("Lane not found");

            lane.Start = laneDto.Start;
            lane.End = laneDto.End;

            await _laneRepository.UpdateAsync(lane);
        }

        public async Task DeleteLaneAsync(int laneId)
        {
            await _laneRepository.DeleteAsync(laneId);
        }
    }
}
