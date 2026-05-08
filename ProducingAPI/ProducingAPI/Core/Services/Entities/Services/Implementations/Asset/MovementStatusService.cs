using ProducingAPI.Core.Domain.DTOs.Entities.Asset.MovementStatus;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset;

namespace ProducingAPI.Core.Services.Entities.Implementations.Asset
{
    public class MovementStatusService(IMovementStatusRepository movementStatusRepository) : IMovementStatusService
    {
        private readonly IMovementStatusRepository _movementStatusRepository = movementStatusRepository;

        public async Task<GetMovementStatusDto> GetMovementStatusByIdAsync(int movementStatusId)
        {
            var movementStatus = await _movementStatusRepository.GetByIdAsync(movementStatusId);

            return movementStatus == null
                ? throw new Exception("MovementStatus not found")
                : new GetMovementStatusDto
                {
                    MovementStatusId = movementStatus.MovementStatusId,
                    StatusUpdatedOn = movementStatus.StatusUpdatedOn,
                    UpdatedOn = movementStatus.StatusUpdatedOn,
                    Value = movementStatus.Value
                };
        }

        public async Task<List<GetMovementStatusDto>> GetAllMovementStatusesAsync()
        {
            var movementStatuses = await _movementStatusRepository.GetAllAsync();

            return movementStatuses.Select(ms => new GetMovementStatusDto
            {
                MovementStatusId = ms.MovementStatusId,
                StatusUpdatedOn = ms.StatusUpdatedOn,
                UpdatedOn = ms.StatusUpdatedOn,
                Value = ms.Value
            }).ToList();
        }

        public async Task<int> CreateMovementStatusAsync(CreateMovementStatusDto movementStatusDto)
        {
            var movementStatus = new MovementStatus
            {
                StatusUpdatedOn = movementStatusDto.StatusUpdatedOn,
                UpdatedOn = DateTime.UtcNow,
                Value = movementStatusDto.Value
            };

            await _movementStatusRepository.AddAsync(movementStatus);

            return movementStatus.MovementStatusId;
        }

        public async Task UpdateMovementStatusAsync(int movementStatusId, UpdateMovementStatusDto movementStatusDto)
        {
            var movementStatus = await _movementStatusRepository.GetByIdAsync(movementStatusId) ??
                throw new Exception("MovementStatus not found");

            movementStatus.StatusUpdatedOn = movementStatusDto.StatusUpdatedOn;
            movementStatus.Value = movementStatusDto.Value;
            movementStatus.UpdatedOn = DateTime.UtcNow;

            await _movementStatusRepository.UpdateAsync(movementStatus);
        }

        public async Task DeleteMovementStatusAsync(int movementStatusId)
        {
            await _movementStatusRepository.DeleteAsync(movementStatusId);
        }
    }
}
