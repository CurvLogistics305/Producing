using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.MonetaryValue;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles
{
    public interface IMonetaryValueService
    {
        Task<int> CreateMonetaryValueAsync(CreateMonetaryValueDto valueDto);
        Task DeleteMonetaryValueAsync(int monetaryValueId);
        Task<List<GetMonetaryValueDto>> GetAllMonetaryValuesAsync();
        Task<GetMonetaryValueDto> GetMonetaryValueByIdAsync(int monetaryValueId);
        Task UpdateMonetaryValueAsync(int monetaryValueId, UpdateMonetaryValueDto valueDto);
    }
}
