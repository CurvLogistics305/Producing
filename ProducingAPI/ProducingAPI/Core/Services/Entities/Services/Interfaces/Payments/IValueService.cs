using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Value;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Payments
{
    public interface IValueService
    {
        Task<List<GetValueDto>> GetAllValuesAsync();
        Task<GetValueDto> GetValueByIdAsync(int valueId);
        Task UpdateValueAsync(int valueId, UpdateValueDto valueDto);
        Task<int> CreateValueAsync(CreateValueDto valueDto);
        Task DeleteValueAsync(int valueId);
    }
}
