using ProducingAPI.Core.Domain.DTOs.Entities.Orders.Direction;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Orders
{
    public interface IDirectionService
    {
        Task<int> CreateDirectionAsync(CreateDirectionDto directionDto);
        Task DeleteDirectionAsync(int directionId);
        Task<List<GetDirectionDto>> GetAllDirectionsAsync();
        Task<GetDirectionDto> GetDirectionByIdAsync(int directionId);
        Task UpdateDirectionAsync(int directionId, UpdateDirectionDto directionDto);
    }
}
