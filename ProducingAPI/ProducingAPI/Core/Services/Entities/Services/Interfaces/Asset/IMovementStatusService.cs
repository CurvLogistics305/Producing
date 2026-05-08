using ProducingAPI.Core.Domain.DTOs.Entities.Asset.MovementStatus;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Asset
{
    public interface IMovementStatusService
    {
        Task<int> CreateMovementStatusAsync(CreateMovementStatusDto movementStatusDto);
        Task DeleteMovementStatusAsync(int movementStatusId);
        Task<List<GetMovementStatusDto>> GetAllMovementStatusesAsync();
        Task<GetMovementStatusDto> GetMovementStatusByIdAsync(int movementStatusId);
        Task UpdateMovementStatusAsync(int movementStatusId, UpdateMovementStatusDto movementStatusDto);
    }
}
