using ProducingAPI.Core.Domain.DTOs.Entities.Orders.Direction;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Implementations.Orders
{
    public class DirectionService(IDirectionRepository directionRepository) : IDirectionService
    {
        private readonly IDirectionRepository _directionRepository = directionRepository;

        public async Task<GetDirectionDto> GetDirectionByIdAsync(int directionId)
        {
            var direction = await _directionRepository.GetByIdAsync(directionId);

            //NOTE: Proper Return Get form handler - Apply it tjeter ka
            return direction == null
                ? throw new Exception("Direction not found")
                : new GetDirectionDto
                {
                    DirectionId = direction.DirectionId,
                    Key = direction.Key,
                    Value = direction.Value
                };
        }

        public async Task<List<GetDirectionDto>> GetAllDirectionsAsync()
        {
            var directions = await _directionRepository.GetAllAsync();

            return [.. directions.Select(d => new GetDirectionDto
            {
                DirectionId = d.DirectionId,
                Key = d.Key,
                Value = d.Value
            })];
        }

        public async Task<int> CreateDirectionAsync(CreateDirectionDto directionDto)
        {
            var direction = new Direction
            {
                Key = directionDto.Key,
                Value = directionDto.Value
            };

            await _directionRepository.AddAsync(direction);

            return direction.DirectionId;
        }

        public async Task UpdateDirectionAsync(int directionId, UpdateDirectionDto directionDto)
        {
            var direction = await _directionRepository.GetByIdAsync(directionId) ??
                throw new Exception("Direction not found");

            direction.Key = directionDto.Key;
            direction.Value = directionDto.Value;

            await _directionRepository.UpdateAsync(direction);
        }

        public async Task DeleteDirectionAsync(int directionId)
        {
            await _directionRepository.DeleteAsync(directionId);
        }
    }
}
